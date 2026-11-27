[CmdletBinding()]
param(
    [string]$CliPath = '',
    [string]$AppiumUrl = 'http://localhost:4723',
    [string]$Platform = 'Android',
    [string]$Device = 'emulator-5554',
    [string]$AppPath = 'src/WebEngine.Test/TestData/ApiDemos-debug.apk',
    [string]$AccessibilityId = 'Accessibility',
    [string]$ScreenshotPath = ''
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot

if (-not $CliPath) {
    $CliPath = Join-Path $repoRoot 'src/AxaFrance.WebEngine.Cli/bin/Debug/net10.0/AxaFrance.WebEngine.Cli.exe'
}
if (-not (Test-Path -LiteralPath $CliPath -PathType Leaf)) {
    throw "CLI executable not found: $CliPath"
}

$app = Join-Path $repoRoot ($AppPath -replace '/', '\')
if (-not (Test-Path -LiteralPath $app -PathType Leaf)) {
    throw "Demo APK not found: $app"
}

if (-not $ScreenshotPath) {
    $ScreenshotPath = Join-Path $env:TEMP 'webengine-cli-mobile-smoke.png'
}

function Invoke-Cli {
    param([string]$Command)

    $raw = & $CliPath -c $Command --json 2>$null
    if ($LASTEXITCODE -ne 0) {
        throw "CLI command failed: $Command`n$raw"
    }

    $response = $raw | ConvertFrom-Json
    if (-not $response.ok) {
        throw "CLI error for '$Command': $($response.error.code) - $($response.error.message)"
    }

    return $response.result
}

$adb = Join-Path $env:LOCALAPPDATA 'Android\Sdk\platform-tools\adb.exe'
if (Test-Path -LiteralPath $adb -PathType Leaf) {
    $devices = & $adb devices 2>$null
    if (-not ($devices -match ("{0}\s+device" -f [regex]::Escape($Device)))) {
        throw "Device '$Device' is not online in adb. Start the emulator and approve USB debugging."
    }
    Write-Output "ADB: $Device online"
}

try {
    $status = Invoke-RestMethod -Uri "$AppiumUrl/status" -TimeoutSec 10
    if (-not $status.value.ready) { throw 'Appium is not ready.' }
    Write-Output "Appium: ready at $AppiumUrl"
}
catch {
    throw "Appium is not reachable at $AppiumUrl. Start Appium with the $Platform driver first."
}

$sessionId = $null
try {
    $opened = Invoke-Cli "mobile session open --platform $Platform --device $Device --app $app"
    $sessionId = $opened.sessionId
    Write-Output "Opened session: $sessionId"

    $sessions = Invoke-Cli 'mobile session list'
    if (-not ($sessions | Where-Object { $_.sessionId -eq $sessionId })) {
        throw 'Session was not returned by mobile session list.'
    }
    Write-Output 'List: OK'

    $inspect = Invoke-Cli "mobile inspect --session $sessionId"
    if ($inspect.characters -le 0) { throw 'Inspection returned no page source.' }
    Write-Output "Inspect: OK ($($inspect.characters) chars)"

    $text = Invoke-Cli "mobile text --session $sessionId --accessibility-id $AccessibilityId"
    Write-Output "Text: OK ('$($text.text)')"

    $tap = Invoke-Cli "mobile tap --session $sessionId --accessibility-id $AccessibilityId"
    if (-not $tap.tapped) { throw 'Tap did not report success.' }
    Write-Output 'Tap: OK'

    $back = Invoke-Cli "mobile back --session $sessionId"
    if (-not $back.back) { throw 'Back did not report success.' }
    Write-Output 'Back: OK'

    $screenshot = Invoke-Cli "mobile screenshot --session $sessionId --output $ScreenshotPath"
    if (-not (Test-Path -LiteralPath $screenshot.output -PathType Leaf)) {
        throw 'Screenshot file was not created.'
    }
    Write-Output "Screenshot: OK ($($screenshot.bytes) bytes, scale=$($screenshot.scale))"

    $orientation = Invoke-Cli "mobile orientation --session $sessionId"
    if (-not $orientation.orientation) { throw 'Orientation query failed.' }
    $rotated = Invoke-Cli "mobile rotate --session $sessionId --orientation Landscape"
    if ($rotated.orientation -ne 'Landscape') { throw 'Rotate to Landscape failed.' }
    $restored = Invoke-Cli "mobile rotate --session $sessionId --orientation Portrait"
    if ($restored.orientation -ne 'Portrait') { throw 'Rotate to Portrait failed.' }
    Write-Output "Orientation: OK ($($orientation.orientation) -> Landscape -> Portrait)"

    $locked = Invoke-Cli "mobile lock --session $sessionId"
    if (-not $locked.locked) { throw 'Lock did not report success.' }
    Write-Output 'Lock: OK'

    $closed = Invoke-Cli "mobile session close --session $sessionId"
    if (-not $closed) { throw 'Session close did not report success.' }
    $sessionId = $null
    Write-Output 'Close: OK'

    Write-Output ''
    Write-Output 'SMOKE TEST PASSED'
}
catch {
    if ($sessionId) {
        try { Invoke-Cli "mobile session close --session $sessionId" | Out-Null } catch { }
    }

    Write-Error "SMOKE TEST FAILED: $($_.Exception.Message)"
    exit 1
}
