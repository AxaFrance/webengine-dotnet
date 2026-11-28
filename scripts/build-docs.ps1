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
}
finally {
    if (Test-Path -LiteralPath $toolPath -PathType Container) {
        Remove-Item -LiteralPath $toolPath -Recurse -Force
    }
}
