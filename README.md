# Visuwhale

An independent skeuomorphic control pack for Avalonia 12: **MechanicalButton**, **RotaryKnob**,
**LensIndicator**, **LeverSwitch**, **RockerSwitch**, **FaderSlider**, and **LevelMeter**, with a Windows desktop Gallery. No mandatory labels, network
assets, or Gallery dependency in the package. Original procedural metal, enamel and glass.

Development checkpoint; owner visual acceptance is pending. Original Visuwhale content is licensed under 0BSD; third-party components retain their own licenses.

## Build and explore

Windows 11, .NET SDK **10.0.405**, PowerShell 7. Versions are pinned in global.json and
Directory.Packages.props; main-project lock files pin transitive packages. Initial restore
requires nuget.org. Avalonia packages consistently use **12.2.1** and tests use **xUnit v3**.

```powershell
dotnet restore Visuwhale.slnx --locked-mode
dotnet build Visuwhale.slnx
dotnet run --project apps/Visuwhale.Gallery
dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests
dotnet pack src/Visuwhale.Skeuo.Avalonia -c Release -o artifacts/packages
pwsh ./scripts/test-package.ps1
# Optional native consumer; close its window to finish the script:
pwsh ./scripts/test-package.ps1 -Interactive
```

Gallery: category navigation, command counter, circular knob gesture, linked sliders and meter,
live meter signal, separate lens power switch, Light/Dark, sample size, view scale, disabled/read-only variants.
Close Gallery before rebuilding its loaded assemblies on Windows.

## Consume the package

`scripts/test-package.ps1` packs the version from Version.props (`0.0.0-dev.4`) into `artifacts/packages`, creates an
isolated consumer cache (seeds only third-party dependencies), maps Visuwhale.* exclusively to
that local feed, restores/builds the independent PackageReference consumer, checks nupkg contents,
and runs its headless verification. It saves `artifacts/screenshots/package-consumer.png`.
The consumer has no ProjectReference and is deliberately absent from Visuwhale.slnx.

Install Visuwhale.Skeuo.Avalonia and add this to your App.axaml (alongside your host theme):

```xml
<Application.Resources>
  <ResourceDictionary>
    <ResourceDictionary.MergedDictionaries>
      <ResourceInclude Source="avares://Visuwhale.Skeuo.Avalonia/Themes/Skeuo.axaml" />
    </ResourceDictionary.MergedDictionaries>
  </ResourceDictionary>
</Application.Resources>
```

```xml
<!-- xmlns:s="using:Visuwhale.Skeuo.Avalonia" -->
<s:MechanicalButton Command="{Binding FireCommand}" AutomationProperties.Name="Fire" />
<s:RotaryKnob Minimum="0" Maximum="100" Value="{Binding Level}" Step="1"
              SmallChange="1" LargeChange="10" AutomationProperties.Name="Output level" />
<s:LensIndicator IsOn="{Binding SignalPresent}" LensColor="#4be3b1"
                 AutomationProperties.Name="Signal present" />
```

AXAML resources are compiled and resolved by ResourceInclude; checking their URI with raw
AssetLoader.Exists is not a valid test. The consumer checks resolved templates/materials and
draws all three controls from the installed assembly.

## Verification and project context

Headless tests exercise real input, bindings, range limits, circular seam, capture loss,
read-only/disabled behavior, automation roles/providers, theme changes and repeated attachment.
Eighteen fixed Skia PNGs detect rendering regressions. Baselines are review inputs, not proof of
visual quality. To intentionally regenerate them on the pinned Windows environment:

```powershell
$env:VISUWHALE_UPDATE_BASELINES='1'
dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests --filter FullyQualifiedName~SnapshotTests
Remove-Item Env:VISUWHALE_UPDATE_BASELINES
dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests
```

Read [contracts](docs/controls.md), [architecture](docs/architecture.md),
[actual verification and gaps](docs/verification.md), [environment](docs/environment.md),
and [resource provenance](design/skeuo/provenance.md).
The development version policy is [versioning](docs/versioning.md); coding standards are in
[coding](docs/coding.md), pack-specific visual rules in [design](docs/design/README.md).
[AGENTS.md](AGENTS.md) contains contributor instructions; [RAG.md](RAG.md) maps project knowledge.
Retrieve relevant source context locally:

```powershell
pwsh ./scripts/project-context.ps1 -Query 'RotaryKnob pointer capture seam'
pwsh ./eng/context-plan.ps1 -Task Code -Path src/Visuwhale.Skeuo.Avalonia/Controls.cs
pwsh ./eng/test-tooling.ps1
```

Known limits: external UIA/screen-reader behavior, OS DPI changes and other operating systems
remain unverified. Snapshots use exact PNG comparison on the pinned Windows/Skia stack. Materials
are procedural and still require owner visual review. Future packs have no placeholder projects.
The repository [Samuelishe/Visuwhale](https://github.com/Samuelishe/Visuwhale) is intentionally public.
Windows CI performs restore/build/test/pack/consumer checks with read-only permissions; hosted
results are recorded in [GitHub Actions](https://github.com/Samuelishe/Visuwhale/actions).
This workflow does not publish NuGet packages. See [LICENSE](LICENSE) for the exact 0BSD text;
third-party dependencies and external reference images retain their respective licenses.

