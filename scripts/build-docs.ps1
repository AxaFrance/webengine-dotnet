[CmdletBinding()]
param(
    [string]$DocFxVersion = '2.81.0',
    [string]$ConfigurationPath = 'src/AxaFrance.WebEngine.Doc/docfx.json',
    [string]$FrenchConfigurationPath = 'src/AxaFrance.WebEngine.Doc/docfx.fr.json',
    [switch]$EnglishOnly
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot

$configurations = @($ConfigurationPath)
if (-not $EnglishOnly) {
    $configurations += $FrenchConfigurationPath
}

foreach ($config in $configurations) {
    $configuration = Join-Path $repoRoot ($config.Replace('/', [System.IO.Path]::DirectorySeparatorChar))
    if (-not (Test-Path -LiteralPath $configuration -PathType Leaf)) {
        throw "DocFX configuration was not found: $configuration"
    }
}

$toolPath = Join-Path ([System.IO.Path]::GetTempPath()) ("webengine-docfx-" + [Guid]::NewGuid().ToString('N'))

try {
    & dotnet tool install docfx --tool-path $toolPath --version $DocFxVersion --verbosity minimal
    if ($LASTEXITCODE -ne 0) {
        throw "DocFX installation failed with exit code $LASTEXITCODE."
    }

    $docfx = Join-Path $toolPath 'docfx.exe'
    foreach ($config in $configurations) {
        $configuration = Join-Path $repoRoot ($config.Replace('/', [System.IO.Path]::DirectorySeparatorChar))
        Write-Host "Building documentation from $config"
        & $docfx $configuration
        if ($LASTEXITCODE -ne 0) {
            throw "DocFX build failed for $config with exit code $LASTEXITCODE."
        }
    }

    if (-not $EnglishOnly) {
        # DocFX templates reference both minified and non-minified assets. A fresh
        # French output only contains the minified ones, so reuse the complete
        # asset set generated for the English site.
        foreach ($assetFolder in @('styles', 'fonts')) {
            $englishAssets = Join-Path $repoRoot (Join-Path 'docs' $assetFolder)
            $frenchAssets = Join-Path $repoRoot (Join-Path 'docs/fr' $assetFolder)
            if (Test-Path -LiteralPath $englishAssets -PathType Container) {
                New-Item -ItemType Directory -Path $frenchAssets -Force | Out-Null
                Copy-Item -Path (Join-Path $englishAssets '*') -Destination $frenchAssets -Recurse -Force
            }
        }
    }
}
finally {
    if (Test-Path -LiteralPath $toolPath -PathType Container) {
        Remove-Item -LiteralPath $toolPath -Recurse -Force
    }
}
