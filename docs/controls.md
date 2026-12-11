# Public contracts

Connect `avares://Visuwhale.Skeuo.Avalonia/Themes/Skeuo.axaml` in Application.Resources.
Namespace: `Visuwhale.Skeuo.Avalonia`. All controls permit Width/Height and respond to Light/Dark.
Instances have no mandatory text. Consumer must set AutomationProperties.Name meaningfully.

LeverSwitch and FaderSlider contracts (three-state toggle, both slider orientations, gesture
cancellation and automation) are owned by [mechanical-controls.md](mechanical-controls.md).

## MechanicalButton : Button

Inherits Content, Click, Command, CommandParameter, IsPressed and standard Button keyboard and
pointer semantics. Hover adds no outline; pressed, keyboard focused and disabled retain their states.
Pressed lowers the face. A thin black outline marks keyboard focus (:focus-visible); pointer
interaction adds no focus outline and clears it even on an already focused control.
Optional content is hosted by ContentPresenter.
Automation is inherited Button Invoke semantics, not a second custom command system.
`MaterialColor` (`Color?`, default null) changes this instance's enamel face and side material.
Null preserves the original Light/Dark palette. The bound color updates the drawing at runtime.

## RotaryKnob : RangeBase

Inherits Minimum/Maximum/Value, SmallChange/LargeChange and ValueChanged. Value defaults to
TwoWay binding. RangeBase validates/coerces nonfinite and out-of-range assignments; invalid
nonfinite values do not enter the effective range (headless tests confirm finite values).

`Step` (double, finite >=0, default 0) snaps user/automation changes relative to Minimum;
0 is continuous. Programmatic/bound values are clamped by RangeBase but not snapped. `IsReadOnly`
(bool, default false) blocks pointer, wheel, keyboard and automation changes, not model updates.

Left-drag **around the centre**. Clockwise increases Value; 270 degrees covers the entire range.
Pressing does not jump to the pointer position. The shortest angular delta unwraps the +/-180
seam; values stop at limits. Movement within 8 DIPs of centre pauses angular tracking; exiting
resumes without a jump. Pointer capture ends on release, loss, read-only, disable or detach.
As with any sampled angular input, a single event cannot distinguish motions greater than 180°.

Arrows change by SmallChange, Page Up/Down by LargeChange, Home/End go to limits. Wheel uses
Delta.Y × SmallChange only when focused, and consumes the event; otherwise the host may scroll.
Step may make keyboard increments smaller than Step ineffective: configure SmallChange >= Step.

Automation peer reports Slider and IRangeValueProvider (range, increments, read-only, current
value and SetValue). It is not exposed as a text edit or button.
Keyboard focus uses a thin black outline; pointer capture focuses with NavigationMethod.Pointer
and clears :focus-visible. Actual focus still supports keyboard/wheel input after a click.
`MaterialColor` (`Color?`, default null) changes this instance's machined face, rim and flutes.
Null preserves the original Light/Dark palette. The bound color updates the drawing at runtime.

## LensIndicator : TemplatedControl

`IsOn` (bool, default false), `LensColor` (Avalonia.Media.Color, default #4be3b1) are styled,
bindable properties. Off has dark tinted glass, On adds radial emission and halo. Disabled
reduces opacity; it does not change IsOn. Not focusable, clickable or togglable. Gallery uses
a separate ToggleSwitch. Automation reports Text with supplied name plus On/Off, no Invoke or
Toggle provider. External screen-reader announcements have not been verified.
