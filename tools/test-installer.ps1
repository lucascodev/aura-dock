# Installs and removes Aura Dock for real, so it only runs on the machine of the CI unless -Force is given.
param(
    [switch]$Force
)

$ErrorActionPreference = 'Stop'

if (-not $env:CI -and -not $Force) { throw 'This installs and removes Aura Dock on this computer. Use -Force to confirm.' }

$root = Split-Path $PSScriptRoot
$installFolder = Join-Path $env:LOCALAPPDATA 'Programs\Aura Dock'
$executable = Join-Path $installFolder 'AuraDock.exe'
$uninstaller = Join-Path $installFolder 'unins000.exe'
$shortcut = Join-Path ([Environment]::GetFolderPath('Programs')) 'Aura Dock.lnk'
$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
$silent = '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART'

function Assert-True([bool]$condition, [string]$message) {
    if (-not $condition) { throw $message }
    Write-Host "ok: $message"
}

function Invoke-Silently([string]$program, [string[]]$more = @()) {
    $process = Start-Process $program -ArgumentList ($silent + $more) -PassThru
    if (-not $process.WaitForExit(120000)) { $process.Kill(); throw "$program did not finish, so it is waiting for someone." }
    # The uninstaller continues in a copy of itself.
    Get-Process -Name '_unins*', '_iu*' -ErrorAction SilentlyContinue | Wait-Process -Timeout 60
    return $process.ExitCode
}

# Holds the names the dock holds while it is open, and lets them go when asked to quit.
function Start-FakeDock {
    $job = Start-Job {
        $mutex = New-Object Threading.Mutex($true, 'Local\AuraDock.Instance')
        $signal = New-Object Threading.EventWaitHandle($false, 'AutoReset', 'Local\AuraDock.Quit')
        'open'
        $wasAsked = $signal.WaitOne(90000)
        $mutex.ReleaseMutex()
        $mutex.Dispose()
        $wasAsked
    }
    while (-not (Receive-Job $job -Keep)) { Start-Sleep -Milliseconds 200 }
    return $job
}

function Get-InstalledDock { Get-Process AuraDock -ErrorAction SilentlyContinue | Where-Object Path -eq $executable }

function Test-IsOpen([int]$seconds) {
    for ($waited = 0; $waited -lt $seconds; $waited++) {
        if (Get-InstalledDock) { return $true }
        Start-Sleep 1
    }
    return $false
}

function Test-WasAskedToQuit($job) { return (Receive-Job $job -Wait -AutoRemoveJob | Select-Object -Last 1) -eq $true }

if (Test-Path $installFolder) { throw "Aura Dock is already installed in $installFolder." }
$setup = @(Get-ChildItem (Join-Path $root 'dist') -Filter 'AuraDock-*-setup.exe')
if ($setup.Count -ne 1) { throw "One installer was expected in dist, and there are $($setup.Count)." }

Assert-True ((Invoke-Silently $setup[0].FullName) -eq 0) 'installs without asking anything'
Assert-True (Test-Path $executable) 'the program is in the folder of the account'
Assert-True (Test-Path (Join-Path $installFolder 'wallpapers\*.jpg')) 'the wallpapers are included'
Assert-True (Test-Path (Join-Path $installFolder 'licenses\*NOTICES*')) 'the licenses of .NET are included'
Assert-True (Test-Path $shortcut) 'the shortcut is in the Start menu'

$dock = Start-FakeDock
Assert-True ((Invoke-Silently $setup[0].FullName) -eq 0) 'installs over an existing version'
Assert-True (Test-WasAskedToQuit $dock) 'asks the open dock to quit before updating'
Assert-True (-not (Test-IsOpen 3)) 'does not open by itself after a silent installation'

Assert-True ((Invoke-Silently $setup[0].FullName '/REOPEN=1') -eq 0) 'installs when the dock itself asks'
Assert-True (Test-IsOpen 15) 'opens again when the dock asked for the update'
$opened = Get-InstalledDock
$opened | Stop-Process -Force
$opened | Wait-Process -Timeout 15 -ErrorAction SilentlyContinue

$dock = Start-FakeDock
# A new account does not have this key yet.
if (-not (Test-Path $runKey)) { New-Item $runKey | Out-Null }
Set-ItemProperty $runKey -Name 'AuraDock' -Value "`"$executable`""
Assert-True ((Invoke-Silently $uninstaller) -eq 0) 'uninstalls without asking anything'
Assert-True (Test-WasAskedToQuit $dock) 'asks the open dock to quit before removing'
Assert-True (-not (Test-Path $executable)) 'the program is gone'
Assert-True (-not (Test-Path $shortcut)) 'the shortcut is gone'
Assert-True (-not (Get-ItemProperty $runKey -Name 'AuraDock' -ErrorAction SilentlyContinue)) 'it no longer opens with Windows'
