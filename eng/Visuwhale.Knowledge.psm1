Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Resolve-VwPath {
    param([string]$Root, [string]$Path)
    if ([string]::IsNullOrWhiteSpace($Path) -or [IO.Path]::IsPathRooted($Path) -or
        $Path -match '(^|[\\/])\.\.([\\/]|$)|[\x00-\x1f:]') { throw "Unsafe repository path: $Path" }
    $base = [IO.Path]::GetFullPath($Root).TrimEnd([char[]]@('\','/'))
    $full = [IO.Path]::GetFullPath((Join-Path $base $Path))
    if (!$full.StartsWith($base + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw "Path outside repository: $Path" }
    $part = $full
    while ($part -and $part -ne $base) {
        if (Test-Path -LiteralPath $part) {
            if ((Get-Item -LiteralPath $part -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Linked path is not indexed: $Path" }
        }
        $part = Split-Path $part -Parent
    }
    return $full
}
function Read-VwJson {
    param([string]$Root, [string]$Path)
    $value = Get-Content -LiteralPath (Resolve-VwPath $Root $Path) -Raw | ConvertFrom-Json -AsHashtable
    if ($value.schemaVersion -ne 1) { throw "Unsupported manifest schema: $Path" }
    return $value
}
function Get-VwText {
    param([string]$Path)
    return [IO.File]::ReadAllText($Path).Replace("`r`n","`n").Replace("`r","`n")
}
function Get-VwFiles {
    param([string]$Root, [switch]$IncludeArchive)
    $paths = git -c core.quotepath=false -C $Root ls-files --cached --others --exclude-standard
    if ($LASTEXITCODE) { throw 'Cannot enumerate Git working tree' }
    foreach ($p in $paths | Sort-Object -Unique) {
        $p = $p.Replace('\','/')
        if ($p -match '(^|/)(bin|obj|artifacts|\.git|\.idea|private|sensitive|node_modules)(/|$)' -or
            $p -match '(^|/)\.(env|secrets)|\.(pem|key|pfx|p12)$') { continue }
        if (!$IncludeArchive -and $p.StartsWith('docs/archive/')) { continue }
        if ($p -notmatch '\.(md|cs|axaml|csproj|props|ps1|psm1|json|config|yml)$' -and $p -notin @('.gitignore','.editorconfig','.gitattributes','LICENSE')) { continue }
        $full = Resolve-VwPath $Root $p
        if (Test-Path -LiteralPath $full -PathType Leaf) { $p }
    }
}
function Get-VwTokens {
    param([string]$Text)
    $split = [regex]::Replace($Text,'(?<=[a-z])(?=[A-Z])',' ')
    return @([regex]::Matches($split.ToLowerInvariant(),'[\p{L}\p{N}_]+') | ForEach-Object { $_.Value })
}
function Get-VwIndex {
    param([string]$Root, [switch]$IncludeArchive)
    foreach ($p in Get-VwFiles $Root -IncludeArchive:$IncludeArchive) {
        $full = Resolve-VwPath $Root $p
        $text = Get-VwText $full
        $hash = (Get-FileHash -LiteralPath $full -Algorithm SHA256).Hash.ToLowerInvariant()
        $lines = $text.Split("`n")
        for ($start=0; $start -lt $lines.Count; $start+=24) {
            $end = [Math]::Min($start+35,$lines.Count-1)
            $body = $lines[$start..$end] -join "`n"
            $tokens = @(Get-VwTokens $body)
            [pscustomobject]@{ Path=$p; Line=$start+1; EndLine=$end+1; Sha256=$hash; Chars=$body.Length; Text=$body; Tokens=$tokens; History=$p.StartsWith('docs/archive/') }
        }
    }
}
function Find-VwContext {
    param([object[]]$Index, [string]$Query, [int]$Top=6)
    $terms = @(Get-VwTokens $Query | Sort-Object -Unique)
    if (!$terms.Count) { throw 'Empty retrieval query' }
    $df = @{}
    foreach ($term in $terms) { $df[$term] = @($Index | Where-Object { $_.Tokens -contains $term }).Count }
    $ranked = foreach ($chunk in $Index) {
        $score=0.0
        foreach ($term in $terms) {
            $tf = @($chunk.Tokens | Where-Object { $_ -eq $term }).Count
            if ($tf) { $score += (1+[Math]::Log($tf)) * [Math]::Log(1+($Index.Count+1)/($df[$term]+1)) / [Math]::Sqrt([Math]::Max(1,$chunk.Tokens.Count/100.0)) }
        }
        if ($score -gt 0) { [pscustomobject]@{ Path=$chunk.Path; Line=$chunk.Line; EndLine=$chunk.EndLine; Sha256=$chunk.Sha256; Score=[Math]::Round($score,6); Text=$chunk.Text; History=$chunk.History } }
    }
    @($ranked | Sort-Object @{Expression='Score';Descending=$true},Path,Line | Select-Object -First $Top)
}
function Get-VwPlan {
    param([string]$Root, [string]$Task, [string[]]$Paths=@(), [int]$BudgetChars=30000)
    $knowledge = Read-VwJson $Root 'eng/knowledge.json'
    $routes = Read-VwJson $Root 'eng/context-routes.json'
    if (!$routes.tasks.ContainsKey($Task)) { throw "Unknown task: $Task" }
    $required = @($knowledge.startup) + @($routes.tasks[$Task])
    foreach ($p in $Paths) {
        $p = $p.Replace('\','/')
        $null = Resolve-VwPath $Root $p
        if ($p -match '(^|/)(private|sensitive|artifacts|bin|obj|\.git|\.idea|node_modules|\.codex-cache)(/|$)|(^|/)\.(env|secrets)|\.(pem|key|pfx|p12)$') { throw "Excluded context path: $p" }
        $required += $p.Replace('\','/')
        foreach ($rule in $routes.pathRules) { if ($p.Replace('\','/') -like $rule.pattern) { $required += @($rule.documents) } }
    }
    $seen = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    $files = @(
        foreach ($p in $required) {
            if (!$seen.Add($p)) { continue }
            $full = Resolve-VwPath $Root $p
            if (!(Test-Path -LiteralPath $full -PathType Leaf)) { throw "Mandatory context missing: $p" }
            [pscustomobject]@{ Path=$p; Chars=(Get-VwText $full).Length; Sha256=(Get-FileHash -LiteralPath $full).Hash.ToLowerInvariant(); Evidence='explicit-route' }
        }
    )
    $minimum = ($files | Measure-Object Chars -Sum).Sum
    if ($minimum -gt $BudgetChars) { throw "Mandatory context needs $minimum characters; budget=$BudgetChars. No required owner was dropped." }
    [pscustomobject]@{ SchemaVersion=1; Task=$Task; BudgetChars=$BudgetChars; SelectedChars=$minimum; Files=$files }
}
Export-ModuleMember -Function Resolve-VwPath,Read-VwJson,Get-VwText,Get-VwFiles,Get-VwIndex,Find-VwContext,Get-VwPlan
