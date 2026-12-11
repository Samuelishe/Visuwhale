Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
Import-Module (Join-Path $PSScriptRoot 'Visuwhale.Knowledge.psm1') -Force
$root=Split-Path $PSScriptRoot -Parent
$evals=Read-VwJson $root 'eng/context-evals.json'
foreach($case in $evals.cases) {
    $plan=Get-VwPlan $root $case.task $case.paths 30000
    $paths=@($plan.Files.Path)
    foreach($p in $case.mustInclude) { if($paths -notcontains $p) { throw "$($case.name): missing $p" } }
    foreach($p in $case.mustExclude) { if($paths -contains $p) { throw "$($case.name): unexpected $p" } }
    Write-Output "PASS route: $($case.name) ($($plan.SelectedChars) chars)"
}
$index=@(Get-VwIndex $root)
foreach($query in $evals.queries) {
    $hits=@(Find-VwContext $index $query.query 10)
    if($hits.Path -notcontains $query.mustFind) { throw "Retrieval missed $($query.mustFind): $($query.query)" }
    Write-Output "PASS retrieval: $($query.query)"
}
if(@($index | Where-Object { $_.Path -match '(^|/)(artifacts|obj|bin|private|sensitive)(/|$)|^docs/archive/' }).Count) { throw 'Excluded content leaked into index' }
Write-Output 'PASS: default retrieval excludes archive, private and generated content.'
