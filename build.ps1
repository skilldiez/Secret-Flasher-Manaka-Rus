# Builds the plugin and packs a release archive for GitHub Releases.
#
# Usage:
#   .\build.ps1 -GameDir "D:\Games\Secret Flasher Manaka (V1.07)"
#   .\build.ps1 -GameDir "..." -Deploy      # also copy into the game folder (optional)
#   .\build.ps1 -GameDir "..." -NoZip
#
# The game folder can also be supplied through the SFM_GAME_DIR environment variable.

[CmdletBinding()]
param(
    [string]$GameDir = $env:SFM_GAME_DIR,
    [string]$Configuration = "Release",
    [switch]$Deploy,
    [switch]$NoZip
)

$ErrorActionPreference = 'Stop'

$root = $PSScriptRoot
$proj = Join-Path $root 'src\SkilldiezRus.csproj'
$res  = Join-Path $root 'res\ru.json'
$name = 'SkilldiezRus'

if (-not $GameDir) {
    throw "GameDir is not set. Pass -GameDir ""C:\Path\To\Secret Flasher Manaka"" or set SFM_GAME_DIR."
}
if (-not (Test-Path $GameDir)) {
    throw "Game directory not found: $GameDir"
}

# Read the version straight from the csproj.
$version = (Select-String -Path $proj -Pattern '<Version>([^<]+)</Version>').Matches[0].Groups[1].Value
Write-Host "$name $version" -ForegroundColor Cyan

Write-Host "Building ($Configuration)..." -ForegroundColor Cyan
& dotnet build $proj -c $Configuration --nologo -p:GameDir="$GameDir"
if ($LASTEXITCODE -ne 0) { throw "dotnet build failed with exit code $LASTEXITCODE" }

$dll = Join-Path $root "src\bin\$Configuration\net6.0\$name.dll"
if (-not (Test-Path $dll)) { throw "Build output not found: $dll" }

# Lay out the release exactly as it must sit inside the game folder.
$distRoot = Join-Path $root 'dist'
$pluginDir = Join-Path $distRoot "BepInEx\plugins\$name"
Remove-Item $distRoot -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force $pluginDir | Out-Null

Copy-Item $dll $pluginDir
Copy-Item $res $pluginDir
Copy-Item (Join-Path $root 'README.md') $distRoot

Write-Host "Staged: $pluginDir" -ForegroundColor Green

if (-not $NoZip) {
    $zip = Join-Path $distRoot "$name-$version.zip"
    Compress-Archive -Path (Join-Path $distRoot 'BepInEx'), (Join-Path $distRoot 'README.md') -DestinationPath $zip -Force
    Write-Host "Release archive: $zip" -ForegroundColor Green
}

if ($Deploy) {
    $target = Join-Path $GameDir "BepInEx\plugins\$name"
    New-Item -ItemType Directory -Force $target | Out-Null
    try {
        Copy-Item (Join-Path $pluginDir "$name.dll") $target -Force
        Copy-Item (Join-Path $pluginDir 'ru.json') $target -Force
        Write-Host "Deployed to: $target" -ForegroundColor Green
    }
    catch {
        Write-Warning "Could not deploy (is the game running?): $($_.Exception.Message)"
        Write-Warning "Close the game and run this script again with -Deploy."
    }
}

Write-Host "Done." -ForegroundColor Cyan
