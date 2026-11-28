[CmdletBinding()]
param(
    [string]$AvdName = 'Medium_Phone_API_35',
    [string]$SystemImage = 'system-images;android-35;google_apis_playstore;x86_64',
    [string]$DeviceProfile = 'medium_phone',
    [switch]$Headless,
    [switch]$ColdBoot,
    [switch]$NoWait,
    [int]$BootTimeoutSeconds = 300
)

$ErrorActionPreference = 'Stop'

function Get-AndroidSdkPath {
    $candidates = @(
        $env:ANDROID_HOME
        $env:ANDROID_SDK_ROOT
        (Join-Path $env:LOCALAPPDATA 'Android\Sdk')
    ) | Where-Object { $_ }

    foreach ($candidate in $candidates) {
        if (Test-Path -LiteralPath (Join-Path $candidate 'platform-tools\adb.exe')) {
            return (Resolve-Path -LiteralPath $candidate).Path
        }
    }

    throw 'Android SDK not found. Set ANDROID_HOME or install the Android command-line tools.'
}

function Get-AdbEmulatorSerials {
    param([string]$Adb)

    & $Adb devices 2>$null |
        Select-Object -Skip 1 |
        Where-Object { $_ -match '^(emulator-\d+)\s+(device|offline|unauthorized)$' } |
        ForEach-Object { ($_ -split '\s+')[0] }
}

function Wait-ForNewEmulatorSerial {
    param(
        [string]$Adb,
        [string[]]$Before,
        [int]$TimeoutSeconds
    )

    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Get-Date) -lt $deadline) {
        $after = @(Get-AdbEmulatorSerials -Adb $Adb)
        $new = @($after | Where-Object { $Before -notcontains $_ })
        if ($new.Count -gt 0) {
            return $new
        }

        Start-Sleep -Seconds 2
    }

    throw 'Timed out waiting for the Android emulator to appear in adb.'
}

function Wait-ForEmulatorOnline {
    param(
        [string]$Adb,
        [string[]]$Serials,
        [int]$TimeoutSeconds
    )

    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Get-Date) -lt $deadline) {
        $devices = & $Adb devices 2>$null
        foreach ($serial in $Serials) {
            if ($devices -match ('^{0}\s+device$' -f [regex]::Escape($serial))) {
                return $serial
            }
        }

        Start-Sleep -Seconds 2
    }

    throw 'Timed out waiting for the Android emulator to become online in adb.'
}

function Wait-ForBoot {
    param(
        [string]$Adb,
        [string]$Serial,
        [int]$TimeoutSeconds
    )

    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Get-Date) -lt $deadline) {
        $boot = (& $Adb -s $Serial shell getprop sys.boot_completed 2>$null | Out-String).Trim()
        if ($boot -eq '1') {
            return $true
        }

        Start-Sleep -Seconds 3
    }

    return $false
}

function Start-EmulatorDetached {
    param(
        [string]$Emulator,
        [string[]]$Arguments,
        [string]$Sdk,
        [string]$LogDirectory,
        [string]$StdoutLog,
        [string]$StderrLog
    )

    $launcher = Join-Path $LogDirectory 'launch-emulator.ps1'
    $inner = '& "{0}" {1}' -f $Emulator, ($Arguments -join ' ')
    $scriptText = @(
        '$env:ANDROID_HOME = ''{0}''' -f $Sdk
        '$env:ANDROID_SDK_ROOT = ''{0}''' -f $Sdk
        '{0} > "{1}" 2> "{2}"' -f $inner, $StdoutLog, $StderrLog
    ) -join "`r`n"
    [IO.File]::WriteAllText($launcher, $scriptText, (New-Object Text.UTF8Encoding($false)))

    # WMI creates the process outside the caller's job, so it survives the shell exit.
    # -WindowStyle Hidden avoids leaving a visible console window on the desktop.
    $windowsPowerShell = Join-Path $env:WINDIR 'System32\WindowsPowerShell\v1.0\powershell.exe'
    $commandLine = '"{0}" -NoProfile -WindowStyle Hidden -ExecutionPolicy Bypass -File "{1}"' -f $windowsPowerShell, $launcher
    $result = Invoke-CimMethod -ClassName Win32_Process -MethodName Create `
        -Arguments @{ CommandLine = $commandLine }
    if ($result.ReturnValue -ne 0) {
        throw "Failed to start the Android emulator (WMI error $($result.ReturnValue))."
    }

    return $result.ProcessId
}

$sdk = Get-AndroidSdkPath
$env:ANDROID_HOME = $sdk
$env:ANDROID_SDK_ROOT = $sdk
$adb = Join-Path $sdk 'platform-tools\adb.exe'
$emulator = Join-Path $sdk 'emulator\emulator.exe'

if (-not (Test-Path -LiteralPath $emulator -PathType Leaf)) {
    throw "Android emulator is not installed in '$sdk'. Install the 'emulator' SDK package."
}

$avdList = @(
    & $emulator -list-avds 2>$null |
        Where-Object { $_ -and $_ -notmatch '^(INFO|WARNING|ERROR)' }
)

$avdDirectory = Join-Path $env:USERPROFILE (".android\avd\{0}.avd" -f $AvdName)
if ($avdList -notcontains $AvdName) {
    $avdManager = Join-Path $sdk 'cmdline-tools\latest\bin\avdmanager.bat'
    if (-not (Test-Path -LiteralPath $avdManager -PathType Leaf)) {
        $avdManager = Join-Path $sdk 'tools\bin\avdmanager.bat'
    }
    if (-not (Test-Path -LiteralPath $avdManager -PathType Leaf)) {
        throw "avdmanager not found. Install the 'cmdline-tools;latest' SDK package."
    }

    $imageDirectory = Join-Path $sdk ($SystemImage -replace ';', '\')
    if (-not (Test-Path -LiteralPath $imageDirectory -PathType Container)) {
        throw "System image '$SystemImage' is not installed. Install it with sdkmanager."
    }

    Write-Output "Creating AVD '$AvdName' from '$SystemImage'..."
    'no' | & $avdManager create avd -n $AvdName -k $SystemImage -d $DeviceProfile --force | Out-Host
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to create AVD '$AvdName'."
    }
}

$logDirectory = Join-Path $env:TEMP 'webengine-android-emulator'
New-Item -ItemType Directory -Path $logDirectory -Force | Out-Null
$runId = Get-Date -Format 'yyyyMMdd-HHmmss'
$stdoutLog = Join-Path $logDirectory "$AvdName-$runId.out.log"
$stderrLog = Join-Path $logDirectory "$AvdName-$runId.err.log"

# hardware-qemu.ini.lock exists only while this AVD is running.
$avdRunning = Test-Path -LiteralPath (Join-Path $avdDirectory 'hardware-qemu.ini.lock')
$before = @(Get-AdbEmulatorSerials -Adb $adb)

if ($avdRunning) {
    Write-Output "AVD '$AvdName' is already running."
    if ($before.Count -eq 0) {
        $before = @(Wait-ForNewEmulatorSerial -Adb $adb -TimeoutSeconds 60)
    }

    $candidates = $before
}
else {
    $arguments = @('-avd', $AvdName, '-no-boot-anim', '-skip-adb-auth')
    if ($ColdBoot) {
        $arguments += '-no-snapshot-load'
    }
    if ($Headless) {
        $arguments += @('-no-window', '-gpu', 'swiftshader_indirect')
    }
    else {
        $arguments += @('-gpu', 'auto')
    }

    $launcherProcessId = Start-EmulatorDetached `
        -Emulator $emulator `
        -Arguments $arguments `
        -Sdk $sdk `
        -LogDirectory $logDirectory `
        -StdoutLog $stdoutLog `
        -StderrLog $stderrLog

    Write-Output "Started Android emulator '$AvdName' (launcher PID $launcherProcessId)."
    Write-Output "Logs: $stdoutLog"
    Write-Output "      $stderrLog"

    if ($NoWait) {
        return
    }

    $candidates = @(Wait-ForNewEmulatorSerial -Adb $adb -Before $before -TimeoutSeconds 120)
}

$targetSerial = Wait-ForEmulatorOnline -Adb $adb -Serials $candidates -TimeoutSeconds $BootTimeoutSeconds

if (-not (Wait-ForBoot -Adb $adb -Serial $targetSerial -TimeoutSeconds $BootTimeoutSeconds)) {
    if (Test-Path -LiteralPath $stderrLog -PathType Leaf) {
        Write-Output '--- emulator stderr (tail) ---'
        Get-Content -LiteralPath $stderrLog -Tail 30 | Out-Host
    }

    throw "Android emulator '$AvdName' did not finish booting within $BootTimeoutSeconds seconds."
}

$release = (& $adb -s $targetSerial shell getprop ro.build.version.release 2>$null | Out-String).Trim()
$apiLevel = (& $adb -s $targetSerial shell getprop ro.build.version.sdk 2>$null | Out-String).Trim()

Write-Output ''
Write-Output 'Android emulator ready.'
Write-Output "  AVD:    $AvdName"
Write-Output "  Serial: $targetSerial"
Write-Output "  Android: $release (API $apiLevel)"
Write-Output "  ADB:    $adb -s $targetSerial"
Write-Output '  Appium: http://localhost:4723'
