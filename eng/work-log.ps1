param([Parameter(Mandatory)][ValidatePattern('^[A-Z0-9-]+$')][string]$Id,
      [Parameter(Mandatory)][ValidateLength(1,700)][string]$Summary,
      [Parameter(Mandatory)][ValidateLength(1,500)][string]$Validation,
      [string]$RepositoryRoot=(Split-Path $PSScriptRoot -Parent))
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
Import-Module (Join-Path $PSScriptRoot 'Visuwhale.Knowledge.psm1') -Force
$entry="`n## $([DateTime]::UtcNow.ToString('yyyy-MM-dd')) — $Id`n`n$Summary`n`nПроверка: $Validation`n"
if($entry.Length -gt 1500) { throw 'Work log entry exceeds 1500 characters' }
$file=Resolve-VwPath $RepositoryRoot 'docs/work-log.md'
if((Get-VwText $file) -match "(?m)^## .* — $([regex]::Escape($Id))$") { throw "Duplicate active work-log entry: $Id" }
$archive=Read-VwJson $RepositoryRoot 'docs/archive/index.json'
foreach($item in $archive.entries) {
    if($item.ContainsKey('ids') -and $item.ids -contains $Id) { throw "Duplicate archived work-log entry: $Id" }
}
& (Join-Path $PSScriptRoot 'rotate-work-log.ps1') -Apply -RepositoryRoot $RepositoryRoot -IncomingChars $entry.Length -IncomingEntries 1
[IO.File]::AppendAllText($file,$entry,[Text.UTF8Encoding]::new($false))
Write-Output "Appended work-log entry $Id"
