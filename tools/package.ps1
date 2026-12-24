# Creates the zip and the installer that go to a release, with everything the app needs to run.
param(
    [string]$Version = '',
    # Smaller, but whoever downloads it needs the .NET Desktop Runtime.
    [switch]$FrameworkDependent,
    # For whoever does not have Inno Setup and only wants the zip.
    [switch]$SkipInstaller
)

$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot
if (-not $Version) { $Version = ([xml](Get-Content (Join-Path $root 'Directory.Build.props') -Raw)).SelectSingleNode('//Version').InnerText }
if ($Version -notmatch '^\d+\.\d+\.\d+(-[0-9A-Za-z.]+)?$') { throw "Invalid version: $Version" }

$name = "AuraDock-$Version-win-x64"
$distribution = Join-Path $root 'dist'
$folder = Join-Path $distribution $name
$archive = Join-Path $distribution "$name.zip"
$installer = Join-Path $distribution "$name-setup.exe"

function Write-Hash([string]$file) {
    $hash = (Get-FileHash $file -Algorithm SHA256).Hash.ToLowerInvariant()
    # sha256sum does not find the file when the line ends the way Windows does.
    Set-Content "$file.sha256" "$hash  $(Split-Path $file -Leaf)`n" -Encoding ascii -NoNewline
    Write-Host "Created: $file"
    Write-Host "SHA-256: $hash"
}

foreach ($old in $folder, $archive, "$archive.sha256", $installer, "$installer.sha256") {
    if (Test-Path $old) { Remove-Item $old -Recurse -Force }
}

$selfContained = if ($FrameworkDependent) { 'false' } else { 'true' }
$project = Join-Path $root 'src\AuraDock.Desktop\AuraDock.Desktop.csproj'
dotnet publish $project --configuration Release --runtime win-x64 --self-contained $selfContained --output $folder --nologo "-p:Version=$Version"
if ($LASTEXITCODE -ne 0) { throw 'The build failed. See the errors above.' }

$wallpapers = Join-Path $folder 'wallpapers'
New-Item $wallpapers -ItemType Directory -Force | Out-Null
# Only the pictures of the project. The ones each person added stay in a folder inside this one.
Get-ChildItem (Join-Path $root 'wallpapers') -File | Copy-Item -Destination $wallpapers
Copy-Item (Join-Path $root 'LICENSE'), (Join-Path $root 'NOTICE.md'), (Join-Path $root 'NOTICE.pt-BR.md'), (Join-Path $root 'README.md'), (Join-Path $root 'README.pt-BR.md') $folder
if (-not $FrameworkDependent) { & (Join-Path $PSScriptRoot 'copy-licenses.ps1') -PackageFolder $folder }

Compress-Archive -Path $folder -DestinationPath $archive
Write-Hash $archive

if ($SkipInstaller) { return }
& (Join-Path $PSScriptRoot 'build-installer.ps1') -Version $Version -SourceFolder $folder -OutputFolder $distribution
Write-Hash $installer
