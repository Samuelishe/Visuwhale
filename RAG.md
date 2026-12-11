# Project retrieval map

This is the entry point for repository knowledge. Exact task/path routes select mandatory
owners; additional lexical retrieval supplies path/line/SHA citations. No service or embeddings.
It scales through independent area/pack owners, bounded current docs and opt-in archives.

| Question | Authoritative source |
| --- | --- |
| How do I build, run, install the theme? | [README](README.md) |
| Current checkpoint and open owner review? | [Current state](docs/project-state.md) |
| What must an agent preserve and verify? | [AGENTS](AGENTS.md) |
| Why independent pack / DrawingContext? | [Architecture](docs/architecture.md) |
| Knob circular drag, step, wheel, accessibility? | [Contracts](docs/controls.md), [implementation](src/Visuwhale.Skeuo.Avalonia/Controls.cs) |
| Lever states, linear fader, Track/Thumb and both orientations? | [Mechanical contracts](docs/mechanical-controls.md), LeverSwitch.cs, FaderSlider.cs |
| Rocker switch gesture and passive meter range/automation? | [Rocker and meter contracts](docs/rocker-meter-controls.md), RockerSwitch.cs, LevelMeter.cs |
| Illuminated button light state and instrument numeric editing? | [Instrument input contracts](docs/instrument-inputs.md), [material design](docs/design/skeuo-inputs.md) |
| Repository visibility and license? | Public [Samuelishe/Visuwhale](https://github.com/Samuelishe/Visuwhale), [0BSD](LICENSE); dependencies/references keep their licenses |
| Where are Skeuo templates? | [Skeuo theme](src/Visuwhale.Skeuo.Avalonia/Themes/Skeuo.axaml) |
| Materials and original drawing source? | [Drawing](src/Visuwhale.Skeuo.Avalonia/Drawing/InstrumentSurface.cs), [provenance](design/skeuo/provenance.md) |
| What was actually tested? | [Current verification](docs/verification.md), [earlier evidence](docs/archive/verification-0004.md), tests/ |
| Package independence / local restore? | [Package script](scripts/test-package.ps1), samples/PackageConsumer/ |
| Versions / environment / Git hygiene? | global.json, Directory.Packages.props, NuGet.Config, .gitignore, [Environment](docs/environment.md) |
| Why this documentation structure? | [Research notes](docs/research.md) |
| Coding standards / implementation quality? | [Coding](docs/coding.md) |
| Design guidelines for each actual pack? | [Pack design registry](docs/design/README.md), [Skeuo](docs/design/skeuo.md) |
| Gallery copy, quiet service UI and individual sample sizes? | [Gallery design](docs/design/gallery.md) |
| Slow product versioning / display vs NuGet? | [Version policy](docs/versioning.md), [source values](Version.props) |
| Ownership, budgets, log rotation and archive? | [Governance](docs/governance.md), [work log](docs/work-log.md), [archive](docs/archive/README.md) |
| MeasPilot / Fovium findings and differences? | [Comparative research](docs/rag-research.md) |
| Context plans, checks, evaluations, maintenance? | [Tools](eng/README.md), eng/knowledge.json, eng/context-routes.json |

Examples:

```powershell
pwsh ./scripts/project-context.ps1 -Query 'RotaryKnob capture seam'
pwsh ./scripts/project-context.ps1 -Query 'package theme resources' -Top 8
pwsh ./eng/context-plan.ps1 -Task UI -Path src/Visuwhale.Skeuo.Avalonia/Drawing/InstrumentSurface.cs
pwsh ./eng/test-tooling.ps1
rg -n 'ValueProperty|PointerAngle' src tests
```

Retrieval is rebuilt from current files every invocation; no stale generated index is committed.
Maintain docs with the relevant code change. Code/tests establish behavior; verification records
evidence from one run. Historical statements and web research are not new execution evidence.
Mandatory context is never discarded to fit a budget: an insufficient plan fails with its minimum.
Default retrieval excludes archives, private/sensitive docs, generated files and credentials.
