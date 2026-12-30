param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root "src\NotchPixel\NotchPixel.csproj"
$publishDir = Join-Path $root "dist\TopNotch"
$zipPath = Join-Path $root "dist\TopNotch-Portable-win-x64.zip"

Write-Host "Publishing TopNotch ($Configuration / $Runtime)..."
dotnet publish $project `
    -c $Configuration `
    -r $Runtime `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    -p:DebugType=None `
    -o $publishDir

$isccCandidates = @(
    (Join-Path ${env:ProgramFiles(x86)} "Inno Setup 6\ISCC.exe"),
    (Join-Path ${env:ProgramFiles(x86)} "Inno Setup 7\ISCC.exe"),
    (Join-Path $env:ProgramFiles "Inno Setup 6\ISCC.exe"),
    (Join-Path $env:ProgramFiles "Inno Setup 7\ISCC.exe"),
    (Join-Path $env:LOCALAPPDATA "Programs\Inno Setup 6\ISCC.exe"),
    (Join-Path $env:LOCALAPPDATA "Programs\Inno Setup 7\ISCC.exe")
)

$iscc = $isccCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) {
    $cmd = Get-Command iscc.exe -ErrorAction SilentlyContinue
    if ($cmd) { $iscc = $cmd.Source }
}
if (-not $iscc) {
    throw "Inno Setup 6 or 7 was not found. Install it from https://jrsoftware.org/isdl.php, then run this script again."
}

Write-Host "Compiling setup wizard..."
& $iscc (Join-Path $PSScriptRoot "TopNotch.iss")

Write-Host "Creating portable ZIP..."
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
Compress-Archive -Path (Join-Path $publishDir "TopNotch.exe"), (Join-Path $publishDir "Assets") -DestinationPath $zipPath

Write-Host ""
Write-Host "Artifacts:"
Get-ChildItem (Join-Path $root "dist\installer") -Filter "*.exe" | ForEach-Object { "  $($_.FullName) ($($_.Length) bytes)" }
"  $zipPath ($((Get-Item $zipPath).Length) bytes)"
