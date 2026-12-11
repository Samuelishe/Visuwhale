param([switch]$IncludeArchive)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
Import-Module (Join-Path $PSScriptRoot 'Visuwhale.Knowledge.psm1') -Force
$root=Split-Path $PSScriptRoot -Parent
$dir=Join-Path $root 'artifacts/rag'
New-Item -ItemType Directory -Force $dir | Out-Null
@{schemaVersion=1;chunks=@(Get-VwIndex $root -IncludeArchive:$IncludeArchive | Select-Object Path,Line,EndLine,Sha256,Chars,History,Text)} | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $dir 'index.json')
Write-Output 'Created ignored artifacts/rag/index.json; source files remain authoritative.'
