#requires -Version 7
param(
    [Parameter(Mandatory)][string]$MakeNsis,
    [string]$Output = "./artifacts/Archi-Calc-Setup-x64.exe",
    [string]$Version = "1.0.0-beta.1"
)
$ErrorActionPreference = "Stop"
$repo = Split-Path $PSScriptRoot -Parent
$project = Join-Path $repo "src/ArchiCalc/ArchiCalc.csproj"
$scratch = Join-Path $repo "artifacts/build"
$publish = Join-Path $scratch "publish"
if (Test-Path $scratch) { Remove-Item $scratch -Recurse -Force }
New-Item $publish -ItemType Directory -Force | Out-Null

dotnet publish $project -c Release -r win-x64 --self-contained true --artifacts-path (Join-Path $scratch "obj") -o $publish "-p:Version=$Version"
if ($LASTEXITCODE -ne 0) { throw "Publish failed." }
foreach ($file in "ArchiCalc.pri", "App.xbf") {
    if (!(Test-Path (Join-Path $publish $file))) { throw "Publish is missing $file." }
}
foreach ($notice in "LICENSE", "NOTICE") { Copy-Item (Join-Path $repo $notice) $publish }

$setup = [IO.Path]::GetFullPath($Output)
New-Item (Split-Path $setup -Parent) -ItemType Directory -Force | Out-Null
$uninstall = Join-Path $scratch "uninstall-files.nsh"
$commands = foreach ($file in Get-ChildItem $publish -File -Recurse) {
    $relative = [IO.Path]::GetRelativePath($publish, $file.FullName)
    if ($relative -match '["$\r\n]') { throw "Unsupported installer path $relative." }
    '  Delete "$INSTDIR\' + $relative + '"'
}
$commands += foreach ($folder in Get-ChildItem $publish -Directory -Recurse | Sort-Object { $_.FullName.Length } -Descending) {
    '  RMDir "$INSTDIR\' + [IO.Path]::GetRelativePath($publish, $folder.FullName) + '"'
}
Set-Content $uninstall $commands -Encoding utf8
$fileVersion = ($Version -split "-", 2)[0] + ".0"
& $MakeNsis "/DPAYLOAD=$publish" "/DSETUP=$setup" "/DFILES=$uninstall" "/DAPPVERSION=$Version" "/DFILEVERSION=$fileVersion" (Join-Path $PSScriptRoot "ArchiCalc.nsi")
if ($LASTEXITCODE -ne 0) { throw "NSIS compilation failed." }
$hash = (Get-FileHash $setup -Algorithm SHA256).Hash.ToLowerInvariant()
Set-Content "$setup.sha256" "$hash  $([IO.Path]::GetFileName($setup))" -Encoding ascii
Write-Output $setup
