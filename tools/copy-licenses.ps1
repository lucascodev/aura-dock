# Copies the licenses of the .NET that goes inside the package, in the same version, as they ask.
param(
    [Parameter(Mandatory)][string]$PackageFolder
)

$ErrorActionPreference = 'Stop'

$destination = Join-Path $PackageFolder 'licenses'
$packages = (dotnet nuget locals global-packages --list) -replace '^.*?global-packages:\s*', ''
$configuration = Get-Content (Join-Path $PackageFolder 'AuraDock.runtimeconfig.json') -Raw | ConvertFrom-Json
$frameworks = $configuration.runtimeOptions.includedFrameworks
if (-not $frameworks) { throw 'This package does not have .NET inside.' }

New-Item $destination -ItemType Directory -Force | Out-Null
foreach ($framework in $frameworks) {
    $source = Join-Path $packages "$($framework.name.ToLowerInvariant()).runtime.win-x64\$($framework.version)"
    $texts = @(Get-ChildItem $source -File | Where-Object Name -Match '^(LICENSE|THIRD-PARTY-NOTICES)')
    if (-not $texts) { throw "The license of $($framework.name) $($framework.version) was not found in $source." }
    foreach ($text in $texts) { Copy-Item $text.FullName (Join-Path $destination "$($framework.name)-$($text.BaseName).txt") }
}
