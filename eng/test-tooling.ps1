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
& (Join-Path $PSScriptRoot 'doc-check.ps1')
& (Join-Path $PSScriptRoot 'context-eval.ps1')
