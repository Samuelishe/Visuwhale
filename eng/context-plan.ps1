param([Parameter(Mandatory)][string]$Task,[string[]]$Path=@(),[ValidateRange(1,1000000)][int]$BudgetChars=30000,[switch]$Json)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
Import-Module (Join-Path $PSScriptRoot 'Visuwhale.Knowledge.psm1') -Force
$root=Split-Path $PSScriptRoot -Parent
$plan=Get-VwPlan $root $Task $Path $BudgetChars
if($Json) { $plan | ConvertTo-Json -Depth 8 } else { $plan.Files | Format-Table Path,Chars,Evidence; "Selected $($plan.SelectedChars) / $BudgetChars characters" }
