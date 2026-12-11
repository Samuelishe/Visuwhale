param([switch]$Apply,[string]$RepositoryRoot=(Split-Path $PSScriptRoot -Parent),[int]$IncomingChars=0,[int]$IncomingEntries=0)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
Import-Module (Join-Path $PSScriptRoot 'Visuwhale.Knowledge.psm1') -Force
$root=[IO.Path]::GetFullPath($RepositoryRoot)
$manifest=Read-VwJson $root 'eng/document-budgets.json'
$policy=@($manifest.documents | Where-Object path -eq 'docs/work-log.md')[0]
$source=Resolve-VwPath $root $policy.path
$text=Get-VwText $source
$count=[regex]::Matches($text,'(?m)^## ').Count
$needed=($text.Length+$IncomingChars -gt $policy.hardLimit) -or ($count+$IncomingEntries -ge $policy.maxEntries)
if(!$needed) { return }
if(!$Apply) { Write-Output 'Work log rotation required; use -Apply or eng/work-log.ps1 before appending.'; return }
$indexPath=Resolve-VwPath $root 'docs/archive/index.json'
$index=Read-VwJson $root 'docs/archive/index.json'
$sha=(Get-FileHash -LiteralPath $source).Hash.ToLowerInvariant()
$number=@($index.entries).Count+1
$relative="docs/archive/work-log/work-log-$('{0:D4}' -f $number)-$($sha.Substring(0,12)).md"
$destination=Resolve-VwPath $root $relative
if(Test-Path -LiteralPath $destination) { throw "Archive already exists; will not overwrite: $relative" }
New-Item -ItemType Directory -Force (Split-Path $destination -Parent) | Out-Null
# Copy before replacing; no delete or move, and preserve the exact original bytes.
Copy-Item -LiteralPath $source -Destination $destination
if((Get-FileHash -LiteralPath $destination).Hash.ToLowerInvariant() -ne $sha) { throw 'Archive byte verification failed' }
$ids=@([regex]::Matches($text,'(?m)^## .* — ([A-Z0-9-]+)$') | ForEach-Object { $_.Groups[1].Value })
$entry=@{path=$relative;sha256=$sha;entries=$count;ids=$ids;reason='work-log-budget';archivedUtc=[DateTime]::UtcNow.ToString('o')}
$index.entries=@($index.entries)+@($entry)
$index | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $indexPath
$readme=Resolve-VwPath $root 'docs/archive/README.md'
$lines=@('# Архив знаний','','История, не текущие контракты. Индекс: [index.json](index.json).','')
foreach($item in $index.entries) { $link=$item.path.Substring('docs/archive/'.Length); $lines+="- [$($item.path)]($link) — $($item.entries) записей, SHA-256 $($item.sha256)" }
$lines | Set-Content -LiteralPath $readme
@('# Журнал работ Visuwhale','','Факты текущего окна работ; [архив](archive/README.md), [правила](governance.md).','') | Set-Content -LiteralPath $source
Write-Output "Archived complete work log: $relative"
