param([Parameter(Mandatory)][string]$Query,[ValidateRange(1,30)][int]$Top=6,[switch]$IncludeArchive,[switch]$Json)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
Import-Module (Join-Path $root 'eng/Visuwhale.Knowledge.psm1') -Force
$index=@(Get-VwIndex $root -IncludeArchive:$IncludeArchive)
$hits=@(Find-VwContext $index $Query $Top)
if($Json) { ConvertTo-Json -InputObject $hits -Depth 6 } else {
    foreach($hit in $hits) { "--- $($hit.Path):$($hit.Line) score=$($hit.Score) sha256=$($hit.Sha256) history=$($hit.History) ---"; $hit.Text }
}
