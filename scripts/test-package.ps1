param([switch]$Interactive)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
Push-Location $root
try {
    $feed=Join-Path $root 'artifacts/packages'
    $cache=Join-Path $root ('artifacts/consumer-cache/'+[guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Force $feed, (Join-Path $root 'artifacts/screenshots') | Out-Null
    dotnet restore apps/Visuwhale.Gallery
    if($LASTEXITCODE) { throw 'Dependency restore failed' }
    dotnet restore tests/Visuwhale.Skeuo.Avalonia.Tests
    if($LASTEXITCODE) { throw 'Headless dependency restore failed' }
    # Reuse only third-party dependencies already restored by the solution. Never seed Visuwhale.
    # This avoids downloading every desktop native backend again for each isolated verification.
    foreach($assetFile in @('apps/Visuwhale.Gallery/obj/project.assets.json','tests/Visuwhale.Skeuo.Avalonia.Tests/obj/project.assets.json')) {
    $assets=Get-Content $assetFile -Raw | ConvertFrom-Json -AsHashtable
    foreach($library in $assets.libraries.Values | Where-Object { $_.type -eq 'package' }) {
        if($library.path -like 'visuwhale.*') { continue }
        foreach($folder in $assets.packageFolders.Keys) {
            $source=Join-Path $folder $library.path
            if(Test-Path -LiteralPath $source) {
                $target=Join-Path $cache $library.path
                New-Item -ItemType Directory -Force (Split-Path $target -Parent) | Out-Null
                if(!(Test-Path -LiteralPath $target)) { Copy-Item -LiteralPath $source -Destination $target -Recurse }
                break
            }
        }
    }
    }
    dotnet pack src/Visuwhale.Skeuo.Avalonia -c Release -o $feed
    if($LASTEXITCODE) { throw 'Pack failed' }
    # A fresh, repository-local cache proves this package came from this feed.
    $config=Join-Path $root 'artifacts/consumer.nuget.config'
    @"
<configuration><packageSources><clear/><add key="local" value="$feed"/><add key="nuget.org" value="https://api.nuget.org/v3/index.json"/></packageSources><packageSourceMapping><packageSource key="local"><package pattern="Visuwhale.*"/></packageSource><packageSource key="nuget.org"><package pattern="*"/></packageSource></packageSourceMapping></configuration>
"@ | Set-Content -LiteralPath $config
    $project='samples/PackageConsumer/PackageConsumer.csproj'
    if(Select-String -Path $project -Pattern 'ProjectReference' -Quiet) { throw 'Consumer must not use ProjectReference' }
    dotnet restore $project --configfile $config --packages $cache --force
    if($LASTEXITCODE) { throw 'Consumer restore failed' }
    dotnet build $project -c Release --no-restore
    if($LASTEXITCODE) { throw 'Consumer build failed' }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $packageVersion=dotnet msbuild src/Visuwhale.Skeuo.Avalonia -getProperty:PackageVersion
    if($LASTEXITCODE) { throw 'Cannot resolve package version' }
    $archive=[System.IO.Compression.ZipFile]::OpenRead((Join-Path $feed "Visuwhale.Skeuo.Avalonia.$($packageVersion.Trim()).nupkg"))
    try {
        $entries=$archive.Entries.FullName
        $entries | Set-Content artifacts/package-contents.txt
        if($entries -notcontains 'lib/net10.0/Visuwhale.Skeuo.Avalonia.dll') { throw 'Missing package assembly' }
        $nuspec=$archive.Entries | Where-Object { $_.FullName -like '*.nuspec' }
        $reader=[IO.StreamReader]::new($nuspec.Open())
        try { [xml]$metadata=$reader.ReadToEnd() } finally { $reader.Dispose() }
        $license=$metadata.SelectSingleNode("//*[local-name()='license']")
        if($null -eq $license -or $license.GetAttribute('type') -ne 'expression' -or $license.InnerText -ne '0BSD') { throw 'Expected SPDX PackageLicenseExpression=0BSD' }
        $description=$metadata.SelectSingleNode("//*[local-name()='description']").InnerText
        foreach($control in @('MechanicalButton','RotaryKnob','LensIndicator','LeverSwitch','RockerSwitch','FaderSlider','LevelMeter','IlluminatedButton','InstrumentNumericUpDown')) {
            if(!$description.Contains($control,[StringComparison]::Ordinal)) { throw "Package description omits $control" }
        }
        [xml]$projectMetadata=Get-Content src/Visuwhale.Skeuo.Avalonia/Visuwhale.Skeuo.Avalonia.csproj -Raw
        if($projectMetadata.SelectSingleNode('//PackageLicenseFile|//PackageLicenseUrl')) { throw 'Do not combine license expression with file/URL properties' }
        @{version=$packageVersion.Trim();description=$description;license=$license.InnerText;licenseType=$license.GetAttribute('type');consumerReference='PackageReference'} | ConvertTo-Json | Set-Content artifacts/package-metadata.json
        if($entries | Where-Object { $_ -match 'Gallery|design/|\.cs$' }) { throw 'Unexpected runtime package content' }
    } finally { $archive.Dispose() }
    dotnet run --project $project -c Release --no-build -- --verify --output (Join-Path $root 'artifacts/screenshots/package-consumer.png')
    if($LASTEXITCODE) { throw 'Consumer verification failed' }
    if($Interactive) {
        dotnet run --project $project -c Release --no-build
        if($LASTEXITCODE) { throw 'Consumer desktop failed' }
    }
} finally { Pop-Location }
