using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using System.Diagnostics;

namespace Visuwhale.Skeuo.Avalonia;

/// <summary>A two-position rocker with standard ToggleButton input, command and automation behavior.</summary>
public class RockerSwitch : ToggleButton
{
    public static readonly StyledProperty<Color?> HousingColorProperty =
        AvaloniaProperty.Register<RockerSwitch, Color?>(nameof(HousingColor));
    public static readonly StyledProperty<Color?> KeyColorProperty =
        AvaloniaProperty.Register<RockerSwitch, Color?>(nameof(KeyColor));

    /// <summary>Base color of the fixed mounting frame; null uses the theme finish.</summary>
    public Color? HousingColor
    {
        get => GetValue(HousingColorProperty);
        set => SetValue(HousingColorProperty, value);
    }

    /// <summary>Base color of the moving key; null uses the theme finish.</summary>
    public Color? KeyColor
    {
        get => GetValue(KeyColorProperty);
        set => SetValue(KeyColorProperty, value);
    }

    private IPointer? _pressedPointer;
    internal static readonly DirectProperty<RockerSwitch, double> VisualTiltProperty =
        AvaloniaProperty.RegisterDirect<RockerSwitch, double>(nameof(VisualTilt), x => x.VisualTilt);
    private DispatcherTimer? _tiltTimer;
    private double _visualTilt = -1;
    private double _tiltFrom;
    private double _tiltTo = -1;
    private long _tiltStart;
    internal double VisualTilt
    {
        get => _visualTilt;
        private set => SetAndRaise(VisualTiltProperty, ref _visualTilt, value);
    }

    private void AnimateTilt(double target)
    {
        _tiltFrom = VisualTilt;
        _tiltTo = target;
        _tiltStart = Stopwatch.GetTimestamp();
        _tiltTimer ??= new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _tiltTimer.Tick -= TiltTick;
        _tiltTimer.Tick += TiltTick;
        _tiltTimer.Start();
    }

    private void TiltTick(object? sender, EventArgs e)
    {
        var fraction = Math.Clamp(Stopwatch.GetElapsedTime(_tiltStart).TotalMilliseconds / 140, 0, 1);
        var eased = 1 - Math.Pow(1 - fraction, 2);
        VisualTilt = _tiltFrom + (_tiltTo - _tiltFrom) * eased;
        if (fraction >= 1)
            _tiltTimer?.Stop();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            if (!IsRaisedHalf(e.GetPosition(this).Y))
            {
                e.Handled = true;
                return;
            }
        }
        base.OnPointerPressed(e);
        PseudoClasses.Set(":focus-visible", false);
        if (!IsEffectivelyEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;
        _pressedPointer = e.Pointer;
        e.Pointer.Capture(this);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        if (_pressedPointer == e.Pointer && !IsRaisedHalf(e.GetPosition(this).Y))
            CancelPress();
        base.OnPointerReleased(e);
        if (_pressedPointer != e.Pointer)
            return;
        _pressedPointer = null;
        if (e.Pointer.Captured == this)
            e.Pointer.Capture(null);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        if (_pressedPointer == e.Pointer)
            _pressedPointer = null;
        base.OnPointerCaptureLost(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsPressedProperty && IsEffectivelyEnabled)
            AnimateTilt(IsPressed ? 0 : IsChecked == true ? 1 : -1);
        if (change.Property == IsCheckedProperty)
        {
            var detent = IsChecked == true ? 1 : -1;
            if (_tiltTimer == null)
                VisualTilt = detent;
            else if (!IsPressed)
                AnimateTilt(detent);
        }
        if (!IsEffectivelyEnabled)
            CancelPress();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelPress();
        base.OnDetachedFromVisualTree(e);
    }

    private void CancelPress()
    {
        _tiltTimer?.Stop();
        VisualTilt = IsChecked == true ? 1 : -1;
        var pointer = _pressedPointer;
        _pressedPointer = null;
        if (pointer?.Captured == this)
            pointer.Capture(null);
    }

    private bool IsRaisedHalf(double y) => IsChecked == true
        ? y > Bounds.Height * .52
        : y < Bounds.Height * .48;
}
