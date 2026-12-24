# Every document exists in both languages, and no link leads to a file that does not exist.
$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot
$problems = @()

function Get-Names([string]$folder) {
    Get-ChildItem $folder -Recurse -File -Filter '*.md' | ForEach-Object { $_.FullName.Substring($folder.Length + 1).Replace('\', '/') }
}

$english = @(Get-Names (Join-Path $root (Join-Path 'docs' 'en')))
$portuguese = @(Get-Names (Join-Path $root (Join-Path 'docs' 'pt-BR')))
$problems += $english | Where-Object { $_ -notin $portuguese } | ForEach-Object { "docs/pt-BR/$_ is missing" }
$problems += $portuguese | Where-Object { $_ -notin $english } | ForEach-Object { "docs/en/$_ is missing" }

$rootFiles = @(Get-ChildItem $root -File -Filter '*.md')
foreach ($file in $rootFiles | Where-Object Name -NotLike '*.pt-BR.md') {
    $pair = "$($file.BaseName).pt-BR.md"
    if ($pair -notin $rootFiles.Name) { $problems += "$pair is missing" }
}

$documents = $rootFiles + @(Get-ChildItem (Join-Path $root 'docs') -Recurse -File -Filter '*.md')
foreach ($file in $documents) {
    foreach ($match in [regex]::Matches([IO.File]::ReadAllText($file.FullName), '\]\((?!https?:|mailto:|#)([^)#\s]+)')) {
        $target = Join-Path $file.DirectoryName ([Uri]::UnescapeDataString($match.Groups[1].Value))
        if (-not (Test-Path $target)) { $problems += "$($file.Name) links to $($match.Groups[1].Value), which does not exist" }
    }
}

if ($problems) { throw ($problems -join [Environment]::NewLine) }
Write-Host "$($documents.Count) documents checked."
