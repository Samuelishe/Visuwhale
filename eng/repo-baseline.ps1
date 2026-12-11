Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
git -C $root status --short
git -C $root branch --show-current
git -C $root remote -v
dotnet --version
dotnet msbuild (Join-Path $root 'src/Visuwhale.Skeuo.Avalonia') -getProperty:PackageVersion
if($LASTEXITCODE) { throw 'Version evaluation failed' }
Get-Process Visuwhale.Gallery,PackageConsumer -ErrorAction SilentlyContinue | Select-Object Id,ProcessName,MainWindowTitle
