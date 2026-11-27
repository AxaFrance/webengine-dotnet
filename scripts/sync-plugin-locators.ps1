[CmdletBinding()]
param(
    [switch]$Check
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$sourceRelativePath = 'plugins/_shared/locator-best-practices.md'
$sourcePath = Join-Path $repoRoot ($sourceRelativePath.Replace('/', [IO.Path]::DirectorySeparatorChar))
$targetRelativePaths = @(
    'plugins/webengine-cli/skills/webengine-cli/references/locators.md',
    'plugins/webengine-web/skills/webengine-web/references/locators.md',
    'plugins/webengine-mobile/skills/webengine-mobile/references/locators.md'
)

if (-not (Test-Path -LiteralPath $sourcePath -PathType Leaf)) {
    throw "Canonical locator guide is missing: $sourceRelativePath"
}

$source = [IO.File]::ReadAllText($sourcePath)
$utf8NoBom = New-Object System.Text.UTF8Encoding($false)

foreach ($targetRelativePath in $targetRelativePaths) {
    $targetPath = Join-Path $repoRoot ($targetRelativePath.Replace('/', [IO.Path]::DirectorySeparatorChar))

    if ($Check) {
        if (-not (Test-Path -LiteralPath $targetPath -PathType Leaf)) {
            throw "Locator reference is missing: $targetRelativePath. Run scripts/sync-plugin-locators.ps1."
        }

        $target = [IO.File]::ReadAllText($targetPath)
        if ($target -ne $source) {
            throw "Locator reference is out of date: $targetRelativePath. Run scripts/sync-plugin-locators.ps1."
        }
    }
    else {
        $targetDirectory = Split-Path -Parent $targetPath
        if (-not (Test-Path -LiteralPath $targetDirectory -PathType Container)) {
            New-Item -ItemType Directory -Path $targetDirectory -Force | Out-Null
        }

        [IO.File]::WriteAllText($targetPath, $source, $utf8NoBom)
        Write-Output "Updated $targetRelativePath"
    }
}

if ($Check) {
    Write-Output 'Skill locator references are in sync.'
}
