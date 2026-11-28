[CmdletBinding()]
param(
    [string]$McpPath = '',
    [string]$AppPath = 'src/WebEngine.Test/TestData/ApiDemos-debug.apk',
    [string]$Device = 'emulator-5554',
    [string]$AccessibilityId = 'Accessibility'
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot

if (-not $McpPath) {
    $McpPath = Join-Path $repoRoot 'src/AxaFrance.WebEngine.Mcp/bin/Debug/net10.0/AxaFrance.WebEngine.Mcp.exe'
}
if (-not (Test-Path -LiteralPath $McpPath -PathType Leaf)) {
    throw "MCP server executable not found: $McpPath"
}
$app = Join-Path $repoRoot ($AppPath -replace '/', '\')
if (-not (Test-Path -LiteralPath $app -PathType Leaf)) {
    throw "Demo APK not found: $app"
}

$adb = Join-Path $env:LOCALAPPDATA 'Android\Sdk\platform-tools\adb.exe'
if (Test-Path -LiteralPath $adb -PathType Leaf) {
    & $adb -s $Device shell input keyevent 82 2>$null | Out-Null
    & $adb -s $Device shell input keyevent 4 2>$null | Out-Null
}

$startInfo = [System.Diagnostics.ProcessStartInfo]::new()
$startInfo.FileName = (Resolve-Path -LiteralPath $McpPath).Path
$startInfo.Arguments = '--profile mobile --transport stdio'
$startInfo.UseShellExecute = $false
$startInfo.RedirectStandardInput = $true
$startInfo.RedirectStandardOutput = $true
$startInfo.RedirectStandardError = $true

$process = [System.Diagnostics.Process]::Start($startInfo)
$script:nextId = 1

function Send-McpNotification {
    param([string]$Method, [hashtable]$Params = @{})
    $message = @{ jsonrpc = '2.0'; method = $Method; params = $Params }
    $process.StandardInput.WriteLine(($message | ConvertTo-Json -Depth 12 -Compress))
    $process.StandardInput.Flush()
}

function Invoke-Mcp {
    param([string]$Method, [hashtable]$Params = @{})

    $id = $script:nextId++
    $message = @{ jsonrpc = '2.0'; id = $id; method = $Method; params = $Params }
    $process.StandardInput.WriteLine(($message | ConvertTo-Json -Depth 12 -Compress))
    $process.StandardInput.Flush()

    $deadline = (Get-Date).AddSeconds(60)
    while ((Get-Date) -lt $deadline) {
        $line = $process.StandardOutput.ReadLine()
        if ($null -eq $line) { throw 'MCP server closed stdout.' }
        if ([string]::IsNullOrWhiteSpace($line)) { continue }

        try { $response = $line | ConvertFrom-Json } catch { continue }
        if ($null -eq $response.id -or $response.id -ne $id) { continue }

        if ($response.error) {
            throw "MCP error for '$Method': $($response.error.code) - $($response.error.message)"
        }

        return $response.result
    }

    throw "Timed out waiting for MCP response to '$Method'."
}

function Get-TextResult {
    param($Result)
    $textBlock = @($Result.content | Where-Object { $_.type -eq 'text' })[0]
    if ($null -eq $textBlock) { return $null }
    return $textBlock.text
}

function Get-JsonResult {
    param($Result)
    $text = Get-TextResult -Result $Result
    if (-not $text) { return $null }
    try { return $text | ConvertFrom-Json } catch { return $null }
}

function Resolve-ToolName {
    param([string[]]$Candidates, [string[]]$Available)
    foreach ($candidate in $Candidates) {
        $match = $Available | Where-Object { $_ -eq $candidate } | Select-Object -First 1
        if ($match) { return $match }
    }
    throw "None of these tools are registered: $($Candidates -join ', ')"
}

$sessionId = $null
try {
    $initialize = Invoke-Mcp -Method 'initialize' -Params @{
        protocolVersion = '2025-06-18'
        capabilities = @{}
        clientInfo = @{ name = 'webengine-mobile-smoke'; version = '1.0' }
    }
    Write-Output "Initialize: OK ($($initialize.protocolVersion))"
    Send-McpNotification -Method 'notifications/initialized'

    $toolsResult = Invoke-Mcp -Method 'tools/list'
    $available = @($toolsResult.tools | ForEach-Object { [string]$_.name })
    Write-Output "Tools: $($available.Count) registered"

    $startTool = Resolve-ToolName -Candidates @('start_session', 'StartSession') -Available $available
    $snapshotTool = Resolve-ToolName -Candidates @('get_accessibility_snapshot', 'GetAccessibilitySnapshot') -Available $available
    $sourceChunkTool = Resolve-ToolName -Candidates @('get_page_source_chunk', 'GetPageSourceChunk') -Available $available
    $screenshotTool = Resolve-ToolName -Candidates @('take_screenshot', 'TakeScreenshot') -Available $available
    $tapTool = Resolve-ToolName -Candidates @('tap_element', 'TapElement') -Available $available
    $swipeTool = Resolve-ToolName -Candidates @('swipe_screen', 'SwipeScreen') -Available $available
    $contextsTool = Resolve-ToolName -Candidates @('get_contexts', 'GetContexts') -Available $available
    $lockTool = Resolve-ToolName -Candidates @('lock_device', 'LockDevice') -Available $available
    $lockedTool = Resolve-ToolName -Candidates @('is_device_locked', 'IsDeviceLocked') -Available $available
    $orientationTool = Resolve-ToolName -Candidates @('get_orientation', 'GetOrientation') -Available $available
    $closeTool = Resolve-ToolName -Candidates @('close_session', 'CloseSession') -Available $available

    $started = Invoke-Mcp -Method 'tools/call' -Params @{
        name = $startTool
        arguments = @{ platform = 'Android'; appPath = $app; deviceName = $Device }
    }
    $sessionInfo = Get-JsonResult -Result $started
    if (-not $sessionInfo -or -not $sessionInfo.sessionId) {
        throw "StartSession did not return a session id: $(Get-TextResult -Result $started)"
    }
    $sessionId = $sessionInfo.sessionId
    Write-Output "StartSession: OK ($sessionId)"

    $snapshot = Invoke-Mcp -Method 'tools/call' -Params @{
        name = $snapshotTool; arguments = @{ sessionId = $sessionId }
    }
    if (-not (Get-TextResult -Result $snapshot)) { throw 'Accessibility snapshot was empty.' }
    Write-Output 'GetAccessibilitySnapshot: OK'

    $chunk = Invoke-Mcp -Method 'tools/call' -Params @{
        name = $sourceChunkTool; arguments = @{ sessionId = $sessionId; chunkIndex = 0 }
    }
    if (-not (Get-TextResult -Result $chunk)) { throw 'Page source chunk was empty.' }
    Write-Output 'GetPageSourceChunk: OK'

    $screenshot = Invoke-Mcp -Method 'tools/call' -Params @{
        name = $screenshotTool; arguments = @{ sessionId = $sessionId }
    }
    $imageBlock = @($screenshot.content | Where-Object { $_.type -eq 'image' })[0]
    if ($null -eq $imageBlock -or -not $imageBlock.data) { throw 'Screenshot did not return an image block.' }
    Write-Output 'TakeScreenshot: OK (image block)'

    $contexts = Invoke-Mcp -Method 'tools/call' -Params @{
        name = $contextsTool; arguments = @{ sessionId = $sessionId }
    }
    if (-not (Get-TextResult -Result $contexts)) { throw 'GetContexts returned no text.' }
    Write-Output 'GetContexts: OK'

    $tap = Invoke-Mcp -Method 'tools/call' -Params @{
        name = $tapTool
        arguments = @{ sessionId = $sessionId; element = @{ AccessibilityId = $AccessibilityId } }
    }
    if (-not (Get-TextResult -Result $tap)) { throw 'TapElement returned no result.' }
    Write-Output 'TapElement: OK'

    $swipe = Invoke-Mcp -Method 'tools/call' -Params @{
        name = $swipeTool; arguments = @{ sessionId = $sessionId; direction = 'Down' }
    }
    if (-not (Get-TextResult -Result $swipe)) { throw 'SwipeScreen returned no result.' }
    Write-Output 'SwipeScreen: OK'

    $orientation = Invoke-Mcp -Method 'tools/call' -Params @{
        name = $orientationTool; arguments = @{ sessionId = $sessionId }
    }
    if (-not (Get-TextResult -Result $orientation)) { throw 'GetOrientation returned no result.' }
    Write-Output 'GetOrientation: OK'

    $locked = Invoke-Mcp -Method 'tools/call' -Params @{
        name = $lockedTool; arguments = @{ sessionId = $sessionId }
    }
    if (-not (Get-TextResult -Result $locked)) { throw 'IsDeviceLocked returned no result.' }
    Write-Output 'IsDeviceLocked: OK'

    $lock = Invoke-Mcp -Method 'tools/call' -Params @{
        name = $lockTool; arguments = @{ sessionId = $sessionId }
    }
    if (-not (Get-TextResult -Result $lock)) { throw 'LockDevice returned no result.' }
    Write-Output 'LockDevice: OK'

    Invoke-Mcp -Method 'tools/call' -Params @{
        name = $closeTool; arguments = @{ sessionId = $sessionId }
    } | Out-Null
    $sessionId = $null
    Write-Output 'CloseSession: OK'

    Write-Output ''
    Write-Output 'MCP STDIO SMOKE TEST PASSED'
}
catch {
    if ($sessionId) {
        try {
            $closeTool = Resolve-ToolName -Candidates @('close_session', 'CloseSession') -Available $available
            Invoke-Mcp -Method 'tools/call' -Params @{ name = $closeTool; arguments = @{ sessionId = $sessionId } } | Out-Null
        }
        catch { }
    }

    Write-Error "MCP STDIO SMOKE TEST FAILED: $($_.Exception.Message)"
    exit 1
}
finally {
    if ($process -and -not $process.HasExited) { $process.Kill() }
    if ($process) { $process.Dispose() }
}
