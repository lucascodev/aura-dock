# Creates the installer from a folder that is ready to run. Needs Inno Setup 6.
param(
    [Parameter(Mandatory)][string]$Version,
    [Parameter(Mandatory)][string]$SourceFolder,
    [Parameter(Mandatory)][string]$OutputFolder,
    # Only when Inno Setup is not in the usual folders.
    [string]$Compiler = ''
)

$ErrorActionPreference = 'Stop'

function Find-Compiler {
    $folders = ${env:ProgramFiles(x86)}, $env:ProgramFiles, (Join-Path $env:LOCALAPPDATA 'Programs')
    $folders | ForEach-Object { Join-Path $_ 'Inno Setup 6\ISCC.exe' } | Where-Object { Test-Path $_ } | Select-Object -First 1
}

if (-not $Compiler) { $Compiler = Find-Compiler }
if (-not $Compiler) { throw 'Inno Setup 6 was not found. Install it with: winget install JRSoftware.InnoSetup' }

# Windows only accepts numbers in the version of a file, so 1.0.0-beta becomes 1.0.0.
$numericVersion = $Version.Split('-')[0]
$script = Join-Path (Split-Path $PSScriptRoot) 'installer\AuraDock.iss'
& $Compiler /Qp "/DAppVersion=$Version" "/DNumericVersion=$numericVersion" "/DSourceFolder=$SourceFolder" "/DOutputFolder=$OutputFolder" $script
if ($LASTEXITCODE -ne 0) { throw 'The installer was not created. See the errors above.' }
