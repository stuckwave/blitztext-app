param([switch]$Run, [switch]$Publish)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root 'SpeakITWindows\SpeakITWindows.csproj'
if ($Publish) {
    dotnet publish $project -c Release -r win-x64 --self-contained true `
        -p:PublishSingleFile=false
} else {
    dotnet build $project -c Debug
}
if ($Run) { dotnet run --project $project }
