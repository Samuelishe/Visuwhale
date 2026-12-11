Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
Import-Module (Join-Path $PSScriptRoot 'Visuwhale.Knowledge.psm1') -Force
$root=Split-Path $PSScriptRoot -Parent
function Assert-Throws([scriptblock]$Action,[string]$Name) {
    $failed=$false
    try { & $Action | Out-Null } catch { $failed=$true }
    if(!$failed) { throw "Expected failure: $Name" }
    Write-Output "PASS rejection: $Name"
}
Assert-Throws { Resolve-VwPath $root '../outside.md' } 'path traversal'
Assert-Throws { Resolve-VwPath $root 'C:/outside.md' } 'absolute path'
Assert-Throws { Get-VwPlan $root 'Versioning' @('Version.props') 1 } 'mandatory budget overflow'
Assert-Throws { Get-VwPlan $root 'Code' @('docs/private/secret.md') 30000 } 'private path'
Assert-Throws { Get-VwPlan $root 'Code' @('docs\private\secret.md') 30000 } 'private Windows path'
Assert-Throws { Get-VwPlan $root 'Code' @('.git/config') 30000 } 'Git internals'
Assert-Throws { Resolve-VwPath $root 'docs/controls.md:stream' } 'alternate data stream'
$a=Get-VwPlan $root 'Versioning' @('Version.props') 30000 | ConvertTo-Json -Depth 8
$b=Get-VwPlan $root 'Versioning' @('Version.props') 30000 | ConvertTo-Json -Depth 8
if($a -ne $b) { throw 'Context plan is nondeterministic' }
Write-Output 'PASS: deterministic context plan'
$fixture=Join-Path $root ('artifacts/tooling-fixtures/'+[guid]::NewGuid().ToString('N')+'/path with spaces')
New-Item -ItemType Directory -Force (Join-Path $fixture 'docs/archive'),(Join-Path $fixture 'eng') | Out-Null
Copy-Item -LiteralPath (Join-Path $root 'eng/document-budgets.json') -Destination (Join-Path $fixture 'eng/document-budgets.json')
'{"schemaVersion":1,"entries":[]}' | Set-Content -LiteralPath (Join-Path $fixture 'docs/archive/index.json')
$file=Join-Path $fixture 'docs/work-log.md'
$original="# Fixture`r`n`r`n## preserved`r`n"+('old evidence '+[char]0x03A9+"`r`n")*600
[IO.File]::WriteAllText($file,$original,[Text.UTF8Encoding]::new($false))
$oldHash=(Get-FileHash -LiteralPath $file).Hash
& (Join-Path $PSScriptRoot 'rotate-work-log.ps1') -RepositoryRoot $fixture | Out-Null
if((Get-FileHash -LiteralPath $file).Hash -ne $oldHash) { throw 'Dry run changed log' }
& (Join-Path $PSScriptRoot 'work-log.ps1') -RepositoryRoot $fixture -Id 'FIXTURE-001' -Summary 'Новая запись' -Validation 'isolated fixture'
$index=Read-VwJson $fixture 'docs/archive/index.json'
if(@($index.entries).Count -ne 1) { throw 'Expected exactly one archived log' }
$archived=Resolve-VwPath $fixture $index.entries[0].path
if((Get-FileHash -LiteralPath $archived).Hash -ne $oldHash) { throw 'Archived log was not preserved byte-for-byte' }
if((Get-VwText $file) -notmatch 'FIXTURE-001') { throw 'New log entry lost' }
Assert-Throws { & (Join-Path $PSScriptRoot 'work-log.ps1') -RepositoryRoot $fixture -Id 'FIXTURE-001' -Summary 'duplicate' -Validation 'fixture' } 'duplicate log entry'
& (Join-Path $PSScriptRoot 'rotate-work-log.ps1') -Apply -RepositoryRoot $fixture -IncomingChars 6000 | Out-Null
Assert-Throws { & (Join-Path $PSScriptRoot 'work-log.ps1') -RepositoryRoot $fixture -Id 'FIXTURE-001' -Summary 'duplicate' -Validation 'fixture' } 'archived duplicate log entry'
if((Get-VwText $archived).Contains("`r")) { throw 'Normalized text accounting still has CR' }
Write-Output 'PASS: dry run, automatic threshold rotation, exact-byte preservation, Unicode/LF, archive index and paths with spaces'
$linkFixture=Join-Path $root ('tests/.knowledge-fixture-'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Force (Join-Path $linkFixture 'docs/archive'),(Join-Path $linkFixture 'eng') | Out-Null
try {
    '{"schemaVersion":1,"warningRatio":0.85,"defaultHardLimit":12000,"documents":[{"path":"docs/work-log.md","hardLimit":6000,"maxEntries":40}]}' | Set-Content (Join-Path $linkFixture 'eng/document-budgets.json')
    '{"schemaVersion":1,"startup":[],"owners":[]}' | Set-Content (Join-Path $linkFixture 'eng/knowledge.json')
    '{"schemaVersion":1,"tasks":{},"pathRules":[]}' | Set-Content (Join-Path $linkFixture 'eng/context-routes.json')
    '{"schemaVersion":1,"entries":[]}' | Set-Content (Join-Path $linkFixture 'docs/archive/index.json')
    '# Guide' | Set-Content (Join-Path $linkFixture 'docs/guide.md')
    '# Governance' | Set-Content (Join-Path $linkFixture 'docs/governance.md')
    '# Archive' | Set-Content (Join-Path $linkFixture 'docs/archive/README.md')
    $log=Join-Path $linkFixture 'docs/work-log.md'
    "# Work log`n`n## 2026-12-11 — LINK-001`n`n[guide](guide.md)`n" | Set-Content $log
    $bytes=[IO.File]::ReadAllBytes($log)
    & (Join-Path $PSScriptRoot 'doc-check.ps1') -RepositoryRoot $linkFixture
    & (Join-Path $PSScriptRoot 'rotate-work-log.ps1') -Apply -RepositoryRoot $linkFixture -IncomingChars 6000 | Out-Null
    $history=Read-VwJson $linkFixture 'docs/archive/index.json'
    $archiveFile=Resolve-VwPath $linkFixture $history.entries[0].path
    if(![Linq.Enumerable]::SequenceEqual([byte[]]$bytes,[byte[]][IO.File]::ReadAllBytes($archiveFile))) { throw 'Relative-link log bytes changed during rotation' }
    & (Join-Path $PSScriptRoot 'doc-check.ps1') -RepositoryRoot $linkFixture
    $current=[IO.File]::ReadAllText($log)
    Add-Content $log '[broken](missing.md)'
    Assert-Throws { & (Join-Path $PSScriptRoot 'doc-check.ps1') -RepositoryRoot $linkFixture } 'broken current link'
    [IO.File]::WriteAllText($log,$current)
    Add-Content $archiveFile 'tampered'
    Assert-Throws { & (Join-Path $PSScriptRoot 'doc-check.ps1') -RepositoryRoot $linkFixture } 'tampered archive hash'
    [IO.File]::WriteAllBytes($archiveFile,$bytes)
    '{"schemaVersion":1,"entries":[]}' | Set-Content (Join-Path $linkFixture 'docs/archive/index.json')
    Assert-Throws { & (Join-Path $PSScriptRoot 'doc-check.ps1') -RepositoryRoot $linkFixture } 'unindexed immutable archive'
    Write-Output 'PASS: archived relative links retained byte-for-byte; current links, hashes and index stay enforced'
} finally {
    $resolved=[IO.Path]::GetFullPath($linkFixture)
    $prefix=[IO.Path]::GetFullPath((Join-Path $root 'tests'))+[IO.Path]::DirectorySeparatorChar+'.knowledge-fixture-'
    if(!$resolved.StartsWith($prefix,[StringComparison]::OrdinalIgnoreCase)) { throw 'Unsafe fixture cleanup path' }
    Remove-Item -LiteralPath $resolved -Recurse -Force
}
& (Join-Path $PSScriptRoot 'doc-check.ps1')
& (Join-Path $PSScriptRoot 'context-eval.ps1')
