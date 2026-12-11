# Architecture / ADR 001 — Independent Skeuo pack

Status: implemented, 2026-12-11.

Visuwhale is an ecosystem of potentially independent packs. The first pack is not the base
architecture or visual language of later packs. There is no speculative runtime Core project.

`src/Visuwhale.Skeuo.Avalonia` owns contracts, ControlThemes, runtime materials and drawing.
`apps/Visuwhale.Gallery` is a desktop host and interaction catalogue. `tests/` tests the actual
controls using Avalonia 12 headless input and Skia. `samples/PackageConsumer` is outside the
solution and proves the nupkg can supply its own theme and resources without a project link.

Controls inherit Avalonia behavior (Button, RangeBase, TemplatedControl). Templates instantiate
InstrumentSurface, an implementation drawing element public only for compiled XAML. Materials
are drawn with DrawingContext: lathed rings, 96 radial knurls, engraved index, brushed face,
layered cast shadow and radial lens illumination. No direct SkiaSharp, GPU lifetime objects,
external image assets, network access, or Gallery-owned control templates are required.

LeverSwitch inherits ToggleButton; FaderSlider inherits Slider and retains its real Track/Thumb.
Their themes live in Mechanical.axaml and drawings in independent LeverSurface/FaderChannel/
FaderCap classes, with ObservedSurface handling owner subscriptions and invalidation. The original
three-control renderer is unchanged. No Gallery classes/resources enter the library.

The surface subscribes to its owner while attached and unsubscribes on detach. Invalidations
track state/value changes. Theme changes redraw through inherited ActualThemeVariant. Theme
resource dictionaries supply content ink. Disabled button/knob use opaque matte materials; the indicator uses reduced opacity. Indicator
status remains independent of enabled state. No unconditional animations or render timers.

Pointer design changed after owner feedback: circular incremental angle tracking replaces
vertical dragging. Shortest-angle unwrapping avoids jumps at atan2's +/-180 seam; travel is
clamped rather than wrapping Value. Eight logical pixels around the spindle form a dead zone.

Tradeoffs: procedural materials are resolution independent but not photorealistic textures.
Baseline PNG comparison is exact and pinned to Windows/Skia versions. UIA roles/providers are
tested in process; an external assistive-technology session remains a separate check.
