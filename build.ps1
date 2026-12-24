param(
    [switch]$CreateShortcut
)

$ErrorActionPreference = 'Stop'

$outputFolder = Join-Path $PSScriptRoot 'app'
$executable = Join-Path $outputFolder 'AuraDock.exe'
$project = Join-Path $PSScriptRoot 'src\AuraDock.Desktop\AuraDock.Desktop.csproj'

function Stop-Dock {
    $running = Get-Process -Name 'AuraDock' -ErrorAction SilentlyContinue
    if (-not $running -or -not (Test-Path $executable)) { return }
    # Quitting through the app restores the Windows taskbar.
    Start-Process $executable -ArgumentList '--quit' -Wait
    $running | Wait-Process -Timeout 10
}

function New-DesktopShortcut {
    $path = Join-Path ([Environment]::GetFolderPath('Desktop')) 'Aura Dock.lnk'
    $shortcut = (New-Object -ComObject WScript.Shell).CreateShortcut($path)
    $shortcut.TargetPath = $executable
    $shortcut.WorkingDirectory = $outputFolder
    $shortcut.Save()
    Write-Host "Shortcut created: $path"
}

Stop-Dock
dotnet publish $project --configuration Release --output $outputFolder --nologo
if ($LASTEXITCODE -ne 0) { throw 'The build failed. See the errors above.' }

if ($CreateShortcut) { New-DesktopShortcut }
# Explorer opens it without the rights of an administrator, even when this script has them.
Start-Process (Join-Path $env:WINDIR 'explorer.exe') -ArgumentList "`"$executable`""
Write-Host 'Aura Dock is open.'
