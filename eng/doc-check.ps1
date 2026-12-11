param([string]$RepositoryRoot=(Split-Path $PSScriptRoot -Parent))
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
Import-Module (Join-Path $PSScriptRoot 'Visuwhale.Knowledge.psm1') -Force
$root=[IO.Path]::GetFullPath($RepositoryRoot)
$errors=[Collections.Generic.List[string]]::new()
$budget=Read-VwJson $root 'eng/document-budgets.json'
$knowledge=Read-VwJson $root 'eng/knowledge.json'
$routes=Read-VwJson $root 'eng/context-routes.json'
if($budget.warningRatio -le 0 -or $budget.warningRatio -ge 1 -or $budget.defaultHardLimit -le 0) { throw 'Invalid budget thresholds' }
$budgetPaths=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach($item in $budget.documents) {
    if(!$budgetPaths.Add($item.path) -or $item.hardLimit -le 0) { throw "Invalid/duplicate budget entry: $($item.path)" }
    if(!(Test-Path -LiteralPath (Resolve-VwPath $root $item.path))) { $errors.Add("Budget target missing: $($item.path)") }
}
$owners=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach($owner in $knowledge.owners) {
    if(!$owners.Add($owner.id)) { $errors.Add("Duplicate owner id: $($owner.id)") }
    if(!(Test-Path -LiteralPath (Resolve-VwPath $root $owner.path))) { $errors.Add("Missing owner: $($owner.path)") }
}
$required=@($knowledge.startup)
foreach($task in $routes.tasks.Values) { $required+=@($task) }
foreach($rule in $routes.pathRules) { $required+=@($rule.documents) }
foreach($p in $required | Sort-Object -Unique) { if(!(Test-Path -LiteralPath (Resolve-VwPath $root $p))) { $errors.Add("Missing route document: $p") } }
$checked=0
foreach($p in Get-VwFiles $root -IncludeArchive | Where-Object { $_.EndsWith('.md') }) {
    $full=Resolve-VwPath $root $p
    $text=Get-VwText $full
    if(!$p.StartsWith('docs/archive/')) {
        $limit=$budget.defaultHardLimit
        $override=@($budget.documents | Where-Object path -eq $p)
        if($override.Count) { $limit=$override[0].hardLimit }
        if($text.Length -gt $limit) { $errors.Add("Budget exceeded: $p $($text.Length)/$limit") }
        elseif($text.Length -gt $limit*$budget.warningRatio) { Write-Warning "Budget near limit: $p $($text.Length)/$limit" }
        if($p -eq 'docs/work-log.md') {
            $policy=@($budget.documents | Where-Object path -eq $p)[0]
            if([regex]::Matches($text,'(?m)^## ').Count -ge $policy.maxEntries) { $errors.Add('Work log entry threshold reached; rotate before appending') }
        }
    }
    # Immutable work-log copies retain paths relative to their original docs/ location.
    # Their integrity and index completeness are verified below, without rewriting history.
    if($p.StartsWith('docs/archive/work-log/')) { continue }
    # Ignore fenced examples. Check local target paths, including anchors' target documents.
    $withoutCode=[regex]::Replace($text,'(?ms)^```.*?^```[^\n]*','')
    foreach($match in [regex]::Matches($withoutCode,'\[[^\]]+\]\(([^\s)]+)\)')) {
        $target=$match.Groups[1].Value.Trim('<','>')
        if($target -match '^[a-zA-Z][a-zA-Z0-9+.-]*:' -or $target.StartsWith('#')) { continue }
        $target=[Uri]::UnescapeDataString(($target -split '#')[0])
        if(!$target) { continue }
        $resolved=[IO.Path]::GetFullPath((Join-Path (Split-Path $full -Parent) $target))
        $relative=[IO.Path]::GetRelativePath($root,$resolved)
        try { $null=Resolve-VwPath $root $relative } catch { $errors.Add("Unsafe link: $p -> $target"); continue }
        if(!(Test-Path -LiteralPath $resolved)) { $errors.Add("Broken link: $p -> $target") }
        $checked++
    }
}
$archive=Read-VwJson $root 'docs/archive/index.json'
$seen=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach($item in $archive.entries) {
    if(!$seen.Add($item.path)) { $errors.Add("Duplicate archive: $($item.path)") }
    $file=Resolve-VwPath $root $item.path
    if(!(Test-Path -LiteralPath $file)) { $errors.Add("Missing archive: $($item.path)"); continue }
    if((Get-FileHash -LiteralPath $file).Hash.ToLowerInvariant() -ne $item.sha256) { $errors.Add("Archive hash mismatch: $($item.path)") }
}
foreach($p in Get-VwFiles $root -IncludeArchive | Where-Object { $_ -like 'docs/archive/work-log/*.md' }) { if(!$seen.Contains($p)) { $errors.Add("Unindexed archive: $p") } }
if($errors.Count) { throw ($errors -join "`n") }
Write-Output "PASS: documentation owners, routes, budgets, $checked local links, archive hashes. Fragment IDs/external URLs are not checked."
