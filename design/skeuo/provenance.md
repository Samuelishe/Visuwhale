# Resource provenance

Created 2026-12-11 in this project by the coding assistant under owner direction; original Visuwhale content is licensed under 0BSD. All runtime graphics are original procedural drawing, no copied image fragments.

| Resource | Origin / purpose | Runtime |
| --- | --- | --- |
| Drawing/InstrumentSurface.cs | Original geometry/material algorithm; metallic button, knurled knob, glass lens | Compiled library |
| Drawing/LeverSurface.cs | Original switch socket, pivot, shaft and grip geometry | Compiled library |
| Drawing/FaderSurfaces.cs | Original recessed channel, guide, engraved scale and moving cap | Compiled library |
| Drawing/RockerSurface.cs | Original scaled rocker key, mounting socket, pivot and exposed side geometry | Compiled library |
| Drawing/LevelMeterSurface.cs | Original segmented glass display, three light zones and peak marker | Compiled library |
| Assets/Materials.axaml | Original Light/Dark ink palette | AvaloniaResource |
| Themes/Skeuo.axaml | Original control templates | Embedded Avalonia XAML |
| sources/material-study.svg | Original diagram documenting palette and radial construction | No |
| generators/parameters.json | Dimensions, light direction, counts; deterministic, no randomness | No |
| tests/.../Baselines/*.png | Rendered by this project's Skia headless tests | No |

LeverSurface was redrawn in this repository from original DrawingContext primitives: stationary
cast housing and recessed rim, moving ball/stem/grip, foreground aperture lip, and depth-driven
contact shadow and glints. HousingColor/MetalColor shade geometry directly. No bitmap, copied
fragment, external 3D mesh or runtime asset was introduced for this pass.

Two owner-provided WebP images in Desktop/screens were inspected read-only. They informed
quality goals (recesses, machining, directional highlights); neither was copied into the
repository, traced or redistributed. Their original authorship/license is unknown. No claim
of exact matching or owner visual acceptance is made.

Rocker and meter use DrawingContext geometry only. Fader material variants derive the lit and
shaded faces from each instance's colors. No external image, 3D mesh or generated bitmap is a
runtime dependency of these controls.

0BSD covers original Visuwhale content only. Avalonia and other dependencies keep their original
licenses; the external reference images are not relicensed. Root LICENSE follows the exact
[SPDX 0BSD text](https://spdx.org/licenses/0BSD.html), copyright 2026 Samuelishe.

