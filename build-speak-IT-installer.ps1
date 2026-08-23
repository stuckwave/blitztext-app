$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot

& (Join-Path $root 'build-speak-IT.ps1') -Publish
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$candidates = @(
    (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
    (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe')
)
$compiler = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
if (-not $compiler) {
    throw "Inno Setup 6 wurde nicht gefunden. Installation: winget install --id JRSoftware.InnoSetup -e"
}

& $compiler (Join-Path $root 'installer\speak-IT.iss')
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$version = ([xml](Get-Content (Join-Path $root 'SpeakITWindows\SpeakITWindows.csproj'))).Project.PropertyGroup.Version | Select-Object -First 1
$installer = Join-Path $root "artifacts\speak-IT-Setup-$version.exe"
$checksumPath = "$installer.sha256"
$checksum = (Get-FileHash -LiteralPath $installer -Algorithm SHA256).Hash.ToLowerInvariant()
Set-Content -LiteralPath $checksumPath -Value "$checksum  $(Split-Path -Leaf $installer)" -Encoding ascii
Write-Host "Installer erstellt: $installer" -ForegroundColor Green
Write-Host "Prüfsumme erstellt: $checksumPath" -ForegroundColor Green
