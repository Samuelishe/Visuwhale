# Visuwhale contributor instructions

Work inside this repository. Preserve existing user changes; inspect `git status --short` first.
Do not create a solution, initialize Git, rewrite history, commit, publish packages/repositories,
or change the selected 0BSD license without an explicit owner request. Reference images outside the repository
are read-only and must not become runtime assets.

Read [RAG.md](RAG.md) and [current state](docs/project-state.md) for the knowledge map. Retrieve relevant context with
`pwsh ./scripts/project-context.ps1 -Query 'knob pointer capture'`. It returns source paths and
line numbers, not an authoritative copy of code. Read the original before editing.

Use `pwsh ./eng/context-plan.ps1 -Task Code -Path <affected-path>` for exact owners.
Code: [coding rules](docs/coding.md); visuals: [pack design routing](docs/design/README.md) and
[Skeuo](docs/design/skeuo.md); versions: [versioning](docs/versioning.md), never bump per compile.
Docs/tools: [governance](docs/governance.md), [tool commands](eng/README.md). Do not read all history.

- Stack: SDK pinned in global.json, net10.0, Avalonia 12.2.1 consistently via Directory.Packages.props.
- Keep packs independent. No speculative Core project; Gallery cannot own library resources.
- Samuelishe/Visuwhale is intentionally PUBLIC. Never change visibility or publish/commit/push.
  Original Visuwhale content uses standard 0BSD; dependencies/references keep their own licenses.
- LeverSwitch retains ToggleButton state/commands/automation, including a visible neutral null.
  FaderSlider retains Slider/Track/Thumb behavior in both orientations; read [new contracts](docs/mechanical-controls.md).
- Consumer stays outside Visuwhale.slnx, uses PackageReference, never ProjectReference.
- Button inherits standard commands/input. Knob uses circular dragging (owner requirement),
  finite bounded Value, TwoWay binding, capture cancellation and keyboard input.
- Lens is a passive state indicator, never a toggle/button. Give consumer instances meaningful
  AutomationProperties.Name. Update contract docs with public behavior changes.
- Draw original materials with Avalonia DrawingContext. Keep sources/provenance under design/.
- Run `dotnet build Visuwhale.slnx`, `dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests`,
  `pwsh ./scripts/test-package.ps1`. Inspect any changed snapshots before accepting baselines.
- Update baselines only with explicit `VISUWHALE_UPDATE_BASELINES=1`, never in CI.
- Keep generated output in ignored artifacts/. Never index bin, obj, caches, IDE state or secrets.
- Update docs/verification.md with actual results, remaining gaps and commands. Prepared CI is
  not a completed GitHub run; headless rendering is not native Windows UI verification.
- Visual acceptance belongs to the owner. Do not claim it from passing tests or generated PNGs.
- UI copy must be functional and brief: component names, actual values, states and test controls.
  No promotional/AI-generated filler, quality claims or permanent instructions for obvious actions.
  Non-obvious gestures may have a short tooltip or on-demand help. Read [Gallery design](docs/design/gallery.md).
- Every displayed Gallery sample owns its size; shared view scale must not overwrite sample sizes.
- Skeuo samples must not gain a colored/visible focus outline from pointer clicks. Preserve the
  thin black keyboard-only focus cue via :focus-visible, including correct reset after a mouse click.
- End every final work report with a suggested ordinary commit message in English, one or two
  concise sentences describing the actual changes. Do not run git commit or git push; the owner
  decides when to commit and performs publication. A suggested message is never authorization.
- Preserve the lens's upper highlight, glow and shape. The owner requested removal of the lower
  horizontal decorative stroke; do not reintroduce it. Circular knob input is required.
- Record meaningful work via eng/work-log.ps1; it rotates complete logs by manifest budget into
  indexed archives. Do not delete old entries to reduce context. Run eng/test-tooling.ps1 after
  knowledge-tool changes; eng/doc-check.ps1 for document links/budgets/owners.

Keep this file short. Put architecture in docs/architecture.md, API in docs/controls.md,
and current findings in docs/verification.md. Update RAG.md when moving those files.
