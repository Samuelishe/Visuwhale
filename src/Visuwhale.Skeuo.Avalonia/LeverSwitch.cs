using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace Visuwhale.Skeuo.Avalonia;

/// <summary>Mechanical toggle with off, on and a distinct neutral (null) position.</summary>
public class LeverSwitch : ToggleButton
{
    public static readonly StyledProperty<Color> HousingColorProperty =
        AvaloniaProperty.Register<LeverSwitch, Color>(nameof(HousingColor), Color.Parse("#aab6a6"));
    public static readonly StyledProperty<Color> MetalColorProperty =
        AvaloniaProperty.Register<LeverSwitch, Color>(nameof(MetalColor), Color.Parse("#babca8"));

    /// <summary>Base color of the fixed housing; lighting and recess tones are derived from it.</summary>
    public Color HousingColor
    {
        get => GetValue(HousingColorProperty);
        set => SetValue(HousingColorProperty, value);
    }

    /// <summary>Base color of the moving shaft and grip; highlights and side faces are derived from it.</summary>
    public Color MetalColor
    {
        get => GetValue(MetalColorProperty);
        set => SetValue(MetalColorProperty, value);
    }

    internal static readonly DirectProperty<LeverSwitch, double?> DragPositionProperty =
        AvaloniaProperty.RegisterDirect<LeverSwitch, double?>(nameof(DragPosition), x => x.DragPosition);

    private IPointer? _dragPointer;
    private double? _dragPosition;
    private double _pressY;
    private double _startPosition;
    private bool _moved;
    private bool _suppressClick;

    internal double? DragPosition
    {
        get => _dragPosition;
        private set => SetAndRaise(DragPositionProperty, ref _dragPosition, value);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        PseudoClasses.Set(":focus-visible", false);
        if (!IsEffectivelyEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed || _dragPointer != null)
            return;

        _dragPointer = e.Pointer;
        _pressY = e.GetPosition(this).Y;
        _startPosition = StatePosition(IsChecked);
        _moved = false;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_dragPointer != e.Pointer || !IsEffectivelyEnabled)
            return;

        var delta = (_pressY - e.GetPosition(this).Y) / Math.Max(1, Bounds.Height * .27);
        if (!_moved && Math.Abs(_pressY - e.GetPosition(this).Y) < 4)
            return;

        if (!_moved)
            e.Pointer.Capture(this);
        _moved = true;
        var position = Math.Clamp(_startPosition + delta, -1, 1);
        DragPosition = DetentPosition(position);
        var state = StatePosition(IsChecked);
        var next = state;
        // The entry and exit thresholds differ so small pointer reversals do not chatter.
        if (IsThreeState)
        {
            if (state < 0 && position > .42) next = 1;
            else if (state < 0 && position > -.30) next = 0;
            else if (state > 0 && position < -.42) next = -1;
            else if (state > 0 && position < .30) next = 0;
            else if (state == 0 && position > .42) next = 1;
            else if (state == 0 && position < -.42) next = -1;
        }
        else
        {
            if (state < 0 && position > .12) next = 1;
            else if (state > 0 && position < -.12) next = -1;
            else if (state == 0 && Math.Abs(position) > .12) next = Math.Sign(position);
        }
        if (next != state)
            SetCurrentValue(IsCheckedProperty, next == 0 ? null : next > 0);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        if (_dragPointer == e.Pointer)
        {
            _suppressClick = _moved;
            DragPosition = null;
        }
        try { base.OnPointerReleased(e); }
        finally
        {
            if (_dragPointer == e.Pointer)
                EndDrag();
            _suppressClick = false;
        }
    }

    protected override void OnClick()
    {
        if (!_suppressClick)
            base.OnClick();
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        EndDrag();
        base.OnPointerCaptureLost(e);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        EndDrag();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsEnabledProperty && !IsEffectivelyEnabled)
            EndDrag();
    }

    private void EndDrag()
    {
        var pointer = _dragPointer;
        _dragPointer = null;
        DragPosition = null;
        _moved = false;
        if (pointer?.Captured == this)
            pointer.Capture(null);
    }

    private static double StatePosition(bool? state) => state is true ? 1 : state is false ? -1 : 0;

    private static double DetentPosition(double position)
    {
        var nearest = Math.Round(position);
        var distance = position - nearest;
        return Math.Abs(distance) < .14 ? nearest + distance * Math.Abs(distance) / .14 : position;
    }
}
