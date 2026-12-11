Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
[xml]$source=Get-Content -LiteralPath (Join-Path $root 'Version.props') -Raw
$values=$source.Project.PropertyGroup
$base=[string]$values.VisuwhaleVersionBase
$checkpoint=[int]$values.VisuwhaleCheckpoint
$channel=[string]$values.VisuwhaleChannel
if($base -notmatch '^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)$' -or $checkpoint -lt 0 -or $checkpoint -gt 65535 -or $channel -notin @('dev','alpha','beta','rc')) { throw 'Invalid development version source' }
$expectedPackage="$base-$channel.$checkpoint"
$expectedDisplay="$base.$('{0:D4}' -f $checkpoint)-$channel"
$actual=dotnet msbuild (Join-Path $root 'src/Visuwhale.Skeuo.Avalonia') -getProperty:PackageVersion
if($LASTEXITCODE -or $actual.Trim() -ne $expectedPackage) { throw "Package version mismatch: $actual" }
$actual=dotnet msbuild (Join-Path $root 'apps/Visuwhale.Gallery') -getProperty:InformationalVersion
if($LASTEXITCODE -or $actual.Trim() -ne $expectedDisplay) { throw "Display version mismatch: $actual" }
Write-Output "PASS: single version source; package=$expectedPackage display=$expectedDisplay"
