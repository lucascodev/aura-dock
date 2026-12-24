param(
    # Runs only the tests with this text in the name.
    [string]$Filter = ''
)

$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot
$projects = 'AuraDock.Tests', 'AuraDock.Infrastructure.Tests'
$failed = @()

foreach ($name in $projects) {
    $arguments = @('run', '--project', (Join-Path $root "tests\$name"), '--configuration', 'Release')
    if ($Filter) { $arguments += '--', $Filter }
    dotnet @arguments
    if ($LASTEXITCODE -ne 0) { $failed += $name }
}

# With a filter, it is normal for one of the projects to have nothing to run.
if ($failed.Count -eq $projects.Count -or ($failed -and -not $Filter)) { throw "Failed: $($failed -join ', ')" }
