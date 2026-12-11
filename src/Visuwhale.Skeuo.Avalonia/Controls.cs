using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Visuwhale.Skeuo.Avalonia;

public class MechanicalButton : Button
{
    public static readonly StyledProperty<Color?> MaterialColorProperty =
        AvaloniaProperty.Register<MechanicalButton, Color?>(nameof(MaterialColor));
    /// <summary>Optional enamel color. Null keeps the original Light/Dark finish.</summary>
    public Color? MaterialColor
    {
        get => GetValue(MaterialColorProperty);
        set => SetValue(MaterialColorProperty, value);
    }
    // Button owns Click, Command, focus, pointer and keyboard semantics.
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        // Avalonia retains :focus-visible when the focused element is clicked again.
        PseudoClasses.Set(":focus-visible", false);
    }
}

public class RotaryKnob : RangeBase
{
    public static readonly StyledProperty<Color?> MaterialColorProperty =
        AvaloniaProperty.Register<RotaryKnob, Color?>(nameof(MaterialColor));
    /// <summary>Optional machined face color. Null keeps the original Light/Dark finish.</summary>
    public Color? MaterialColor
    {
        get => GetValue(MaterialColorProperty);
        set => SetValue(MaterialColorProperty, value);
    }
    public static readonly StyledProperty<double> StepProperty = AvaloniaProperty.Register<RotaryKnob, double>(nameof(Step), 0,
        validate: v => double.IsFinite(v) && v >= 0);
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<RotaryKnob, bool>(nameof(IsReadOnly));
    private IPointer? _pointer;
    private double? _lastAngle;
    private double _dragValue;

    static RotaryKnob()
    {
        FocusableProperty.OverrideDefaultValue<RotaryKnob>(true);
        ValueProperty.OverrideMetadata<RotaryKnob>(new StyledPropertyMetadata<double>(defaultBindingMode: BindingMode.TwoWay));
    }
    public double Step
    {
        get => GetValue(StepProperty); set => SetValue(StepProperty, value);
    }
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value);
    }

    internal void ChangeValue(double v)
    {
        if (!double.IsFinite(v) || !IsEffectivelyEnabled || IsReadOnly)
            return;
        v = Math.Clamp(v, Minimum, Maximum);
        if (Step > 0 && v > Minimum && v < Maximum)
            v = Minimum + Math.Round((v - Minimum) / Step, MidpointRounding.AwayFromZero) * Step;
        SetCurrentValue(ValueProperty, Math.Clamp(v, Minimum, Maximum));
    }
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsEffectivelyEnabled || IsReadOnly || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;
        Focus(NavigationMethod.Pointer);
        PseudoClasses.Set(":focus-visible", false);
        _lastAngle = PointerAngle(e.GetPosition(this));
        _dragValue = Value;
        _pointer = e.Pointer;
        e.Pointer.Capture(this);
        e.Handled = true;
    }
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_pointer == e.Pointer)
        {
            var angle = PointerAngle(e.GetPosition(this));
            if (angle is { } current && _lastAngle is { } previous)
            {
                // Shortest signed delta unwraps atan2's seam. Never jump to an absolute angle.
                var delta = (current - previous + 540) % 360 - 180;
                _dragValue = Math.Clamp(_dragValue + delta / 270 * (Maximum - Minimum), Minimum, Maximum);
                ChangeValue(_dragValue);
            }
            _lastAngle = angle;
            e.Handled = true;
        }
    }
    private double? PointerAngle(Point p)
    {
        var x = p.X - Bounds.Width / 2;
        var y = p.Y - Bounds.Height / 2;
        // Direction is undefined near the spindle; resume without a jump after leaving it.
        return x * x + y * y < 64 ? null : Math.Atan2(y, x) * 180 / Math.PI;
    }
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (_pointer == e.Pointer)
        {
            _pointer = null;
            e.Pointer.Capture(null);
            e.Handled = true;
        }
    }
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        _pointer = null;
        base.OnPointerCaptureLost(e);
    }
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelDrag();
        base.OnDetachedFromVisualTree(e);
    }
    private void CancelDrag()
    {
        var p = _pointer;
        _pointer = null;
        p?.Capture(null);
    }
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (_pointer != null && (IsReadOnly || !IsEffectivelyEnabled))
            CancelDrag();
        if (change.Property == ValueProperty)
            ControlAutomationPeer.FromElement(this)?.RaisePropertyChangedEvent(RangeValuePatternIdentifiers.ValueProperty, change.OldValue, change.NewValue);
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!IsEffectivelyEnabled || IsReadOnly)
            return;
        double? next = e.Key switch
        {
            Key.Up or Key.Right => Value + SmallChange,
            Key.Down or Key.Left => Value - SmallChange,
            Key.PageUp => Value + LargeChange,
            Key.PageDown => Value - LargeChange,
            Key.Home => Minimum,
            Key.End => Maximum,
            _ => null
        };
        if (next is { } v)
        {
            ChangeValue(v);
            e.Handled = true;
        }
    }
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (!IsFocused || IsReadOnly || !IsEffectivelyEnabled)
            return;
        ChangeValue(Value + e.Delta.Y * SmallChange);
        e.Handled = true;
    }
    protected override AutomationPeer OnCreateAutomationPeer() => new KnobPeer(this);
    private sealed class KnobPeer(RotaryKnob owner) : ControlAutomationPeer(owner), IRangeValueProvider
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Slider;
        protected override string GetClassNameCore() => nameof(RotaryKnob);
        public bool IsReadOnly => owner.IsReadOnly || !owner.IsEffectivelyEnabled;
        public double LargeChange => owner.LargeChange;
        public double SmallChange => owner.SmallChange;
        public double Maximum => owner.Maximum;
        public double Minimum => owner.Minimum;
        public double Value => owner.Value;
        public void SetValue(double value) => owner.ChangeValue(value);
    }
}

public class LensIndicator : TemplatedControl
{
    public static readonly StyledProperty<bool> IsOnProperty = AvaloniaProperty.Register<LensIndicator, bool>(nameof(IsOn));
    public static readonly StyledProperty<Color> LensColorProperty = AvaloniaProperty.Register<LensIndicator, Color>(nameof(LensColor), Color.Parse("#4be3b1"));
    public bool IsOn
    {
        get => GetValue(IsOnProperty); set => SetValue(IsOnProperty, value);
    }
    public Color LensColor
    {
        get => GetValue(LensColorProperty); set => SetValue(LensColorProperty, value);
    }
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsOnProperty)
        {
            var name = AutomationProperties.GetName(this);
            ControlAutomationPeer.FromElement(this)?.RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty,
                $"{name} — {((bool)change.OldValue! ? "On" : "Off")}", $"{name} — {(IsOn ? "On" : "Off")}");
        }
    }
    protected override AutomationPeer OnCreateAutomationPeer() => new LensPeer(this);
    private sealed class LensPeer(LensIndicator owner) : ControlAutomationPeer(owner)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Text;
        protected override string GetClassNameCore() => nameof(LensIndicator);
        protected override string GetNameCore() => $"{base.GetNameCore()} — {(owner.IsOn ? "On" : "Off")}";
    }
}
