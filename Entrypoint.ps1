$ErrorActionPreference = "Stop"

$project = "src/Amiasea.Blazor.Host.Ui/Amiasea.Blazor.Host.Ui.csproj"
$nugetConfig = "/run/config/NuGet.Config"
$artifactsPath = "/tmp/artifacts"
$configuration = if ([string]::IsNullOrWhiteSpace($env:Configuration)) { "Debug" } else { $env:Configuration }

Write-Host "=== Amiasea Blazor Host UI Entrypoint Starting ==="
Write-Host "Configuration: $configuration"
Write-Host "Mounted NuGet Config Exists ($nugetConfig): $(Test-Path $nugetConfig)"

$restoreArgs = @()
if (Test-Path $nugetConfig) {
    $restoreArgs += @("--configfile", $nugetConfig)
}

$msbuildProps = @(
    "-p:Configuration=$configuration",
    "-p:UseArtifactsOutput=true",
    "-p:ArtifactsPath=$artifactsPath"
)

if ($configuration -eq "Debug") {
    if ([string]::IsNullOrWhiteSpace($env:CapabilityProjects)) {
        throw "CapabilityProjects must be supplied when Configuration is Debug."
    }
    Write-Host "CapabilityProjects: '$env:CapabilityProjects'"
    $escapedCapabilityProjects = $env:CapabilityProjects -replace ';', '%3B'
    $msbuildProps += "-p:CapabilityProjects=$escapedCapabilityProjects"
}
elseif ($configuration -eq "Release") {
    if ([string]::IsNullOrWhiteSpace($env:CapabilityPackages)) {
        throw "CapabilityPackages must be supplied when Configuration is Release."
    }
    Write-Host "CapabilityPackages: '$env:CapabilityPackages'"
    $escapedCapabilityPackages = $env:CapabilityPackages -replace ';', '%3B'
    $msbuildProps += "-p:CapabilityPackages=$escapedCapabilityPackages"
}

Write-Host "=== Step 1: dotnet restore ==="
dotnet restore $project @restoreArgs @msbuildProps
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "=== Step 2: dotnet build ==="
dotnet build $project --no-restore @msbuildProps
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "=== Step 3: dotnet run ==="
dotnet run --project $project --no-build --no-launch-profile --no-restore @msbuildProps -- @args
exit $LASTEXITCODE