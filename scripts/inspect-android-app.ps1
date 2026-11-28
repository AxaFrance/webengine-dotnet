[CmdletBinding()]
param(
    [string]$AppiumBaseUrl = 'http://localhost:4723',
    [string]$DeviceName = 'emulator-5554',
    [string]$AppPackage = 'io.appium.android.apis',
    [string]$AppActivity = '.ApiDemos',
    [string]$AppPath = 'src/WebEngine.Test/TestData/ApiDemos-debug.apk',
    [string]$OutputDirectory = '',
    [string]$FindBy = '',
    [string]$FindValue = '',
    [switch]$NoApp
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot

if (-not $OutputDirectory) {
    $OutputDirectory = Join-Path $env:TEMP 'webengine-appium-inspect'
}
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null

$capabilities = [ordered]@{
    platformName = 'Android'
    'appium:automationName' = 'UiAutomator2'
    'appium:deviceName' = $DeviceName
    'appium:noReset' = $true
    'appium:newCommandTimeout' = 300
}
if (-not $NoApp) {
    $appFullPath = Join-Path $repoRoot ($AppPath -replace '/', '\')
    if (-not (Test-Path -LiteralPath $appFullPath -PathType Leaf)) {
        throw "APK not found: $appFullPath"
    }
    $capabilities['appium:app'] = $appFullPath
    $capabilities['appium:appPackage'] = $AppPackage
    $capabilities['appium:appActivity'] = $AppActivity
}

$sessionBody = @{ capabilities = @{ alwaysMatch = $capabilities } } | ConvertTo-Json -Depth 12

function Invoke-Appium {
    param(
        [string]$Method,
        [string]$Path,
        [object]$Body
    )

    $uri = '{0}{1}' -f $AppiumBaseUrl.TrimEnd('/'), $Path
    $parameters = @{
        Method = $Method
        Uri = $uri
        TimeoutSec = 120
    }
    if ($Body) {
        if ($Body -is [string]) {
            $parameters['Body'] = $Body
        }
        else {
            $parameters['Body'] = ($Body | ConvertTo-Json -Depth 12)
        }
        $parameters['ContentType'] = 'application/json; charset=utf-8'
    }

    return Invoke-RestMethod @parameters
}

$sessionId = $null
try {
    Write-Output "Creating UiAutomator2 session on $DeviceName..."
    $sessionResponse = Invoke-Appium -Method Post -Path '/session' -Body $sessionBody
    $sessionId = $sessionResponse.value.sessionId
    if (-not $sessionId) {
        throw "Appium did not return a session id. Response: $($sessionResponse | ConvertTo-Json -Depth 6)"
    }
    Write-Output "Session: $sessionId"

    Write-Output 'Waiting for the application to be ready...'
    Start-Sleep -Seconds 3

    $source = (Invoke-Appium -Method Get -Path "/session/$sessionId/source").value
    $sourcePath = Join-Path $OutputDirectory 'page-source.xml'
    [IO.File]::WriteAllText($sourcePath, $source, (New-Object Text.UTF8Encoding($false)))
    Write-Output "Page source: $sourcePath"

    [xml]$sourceXml = $source
    $nodes = @($sourceXml.SelectNodes('//*'))
    Write-Output "Elements in hierarchy: $($nodes.Count)"
    Write-Output ''
    Write-Output 'First elements (resource-id / text / content-desc / class / bounds):'
    $nodes | Select-Object -First 20 | ForEach-Object {
        $id = $_.GetAttribute('resource-id')
        $text = $_.GetAttribute('text')
        $desc = $_.GetAttribute('content-desc')
        $class = $_.GetAttribute('class')
        $bounds = $_.GetAttribute('bounds')
        Write-Output ('  [{0}] id={1} text="{2}" desc="{3}" class={4} bounds={5}' -f $_.GetAttribute('index'), $id, $text, $desc, $class, $bounds)
    }

    $strategyMap = @{
        'accessibility id' = 'accessibility id'
        'id' = 'id'
        'xpath' = 'xpath'
        'class name' = 'class name'
        'text' = 'text'
        'uiautomator' = '-android uiautomator'
    }
    if ($FindBy -and $FindValue) {
        $strategy = $strategyMap[$FindBy.ToLowerInvariant()]
        if (-not $strategy) {
            throw "Unsupported -FindBy '$FindBy'. Use: $($strategyMap.Keys -join ', ')."
        }

        Write-Output ''
        Write-Output "Finding element by '$strategy' = '$FindValue'..."
        $elementResponse = Invoke-Appium -Method Post -Path "/session/$sessionId/element" -Body @{
            using = $strategy
            value = $FindValue
        }
        $elementId = $elementResponse.value.ELEMENT
        if (-not $elementId) {
            $elementId = $elementResponse.value.'element-6066-11e4-a52e-4f735466cecf'
        }
        if (-not $elementId) {
            throw "Element not found. Response: $($elementResponse | ConvertTo-Json -Depth 6)"
        }

        $text = (Invoke-Appium -Method Get -Path "/session/$sessionId/element/$elementId/text").value
        $displayed = (Invoke-Appium -Method Get -Path "/session/$sessionId/element/$elementId/displayed").value
        $rect = (Invoke-Appium -Method Get -Path "/session/$sessionId/element/$elementId/rect").value
        Write-Output "Element id:   $elementId"
        Write-Output "Text:         $text"
        Write-Output "Displayed:    $displayed"
        Write-Output "Rect:         $($rect | ConvertTo-Json -Compress)"
    }

    Write-Output ''
    Write-Output 'Taking screenshot...'
    $screenshot = (Invoke-Appium -Method Get -Path "/session/$sessionId/screenshot").value
    $screenshotPath = Join-Path $OutputDirectory 'screenshot.png'
    [IO.File]::WriteAllBytes($screenshotPath, [Convert]::FromBase64String($screenshot))
    Write-Output "Screenshot: $screenshotPath"
}
finally {
    if ($sessionId) {
        try {
            Invoke-Appium -Method Delete -Path "/session/$sessionId" | Out-Null
            Write-Output "Session $sessionId deleted."
        }
        catch {
            Write-Warning "Failed to delete Appium session: $($_.Exception.Message)"
        }
    }
}
