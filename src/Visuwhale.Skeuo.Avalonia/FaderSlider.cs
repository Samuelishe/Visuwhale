using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace Visuwhale.Skeuo.Avalonia;

/// <summary>Instrument fader; Slider/Track/Thumb own range, binding, input and automation.</summary>
public class FaderSlider : Slider
{
    public static readonly StyledProperty<Color?> HousingColorProperty =
        AvaloniaProperty.Register<FaderSlider, Color?>(nameof(HousingColor));
    public static readonly StyledProperty<Color?> CapColorProperty =
        AvaloniaProperty.Register<FaderSlider, Color?>(nameof(CapColor));
    /// <summary>Base color of this fader's fixed frame; null uses the original theme finish.</summary>
    public Color? HousingColor
    {
        get => GetValue(HousingColorProperty);
        set => SetValue(HousingColorProperty, value);
    }
    /// <summary>Base color of this fader's moving cap; null uses the original theme finish.</summary>
    public Color? CapColor
    {
        get => GetValue(CapColorProperty);
        set => SetValue(CapColorProperty, value);
    }
    private IPointer? _gesturePointer;
    private readonly List<Control> _gestureParts = [];

    static FaderSlider()
    {
        OrientationProperty.OverrideDefaultValue<FaderSlider>(Orientation.Vertical);
        ValueProperty.OverrideMetadata<FaderSlider>(new StyledPropertyMetadata<double>(defaultBindingMode: BindingMode.TwoWay));
    }

    public FaderSlider()
    {
        // Observe before Thumb handles the press, without replacing Slider's drag calculations.
        AddHandler(PointerPressedEvent, BeginPointerGesture, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, EndPointerGesture, RoutingStrategies.Tunnel);
    }

    private void BeginPointerGesture(object? sender, PointerPressedEventArgs e)
    {
        if (!IsEffectivelyEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;
        _gesturePointer = e.Pointer;
        Focus(NavigationMethod.Pointer);
        PseudoClasses.Set(":focus-visible", false);
    }

    private void EndPointerGesture(object? sender, PointerReleasedEventArgs e) => _gesturePointer = null;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        CancelPointerGesture();
        foreach (var part in _gestureParts)
            part.PointerCaptureLost -= PartCaptureLost;
        _gestureParts.Clear();
        base.OnApplyTemplate(e);
        foreach (var name in new[] { "PART_Thumb", "PART_DecreaseButton", "PART_IncreaseButton" })
        {
            if (e.NameScope.Find<Control>(name) is not { } part)
                continue;
            _gestureParts.Add(part);
            part.PointerCaptureLost += PartCaptureLost;
        }
    }

    private void PartCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        if (e.Pointer != _gesturePointer)
            return;
        _gesturePointer = null;
        // Slider 12.2.1 completes Thumb drags, but not cancelled track-button drags.
        base.OnThumbDragCompleted(new VectorEventArgs { RoutedEvent = Thumb.DragCompletedEvent });
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        if (e.Pointer == _gesturePointer)
            _gesturePointer = null;
        base.OnPointerCaptureLost(e);
    }

    private void CancelPointerGesture()
    {
        var pointer = _gesturePointer;
        _gesturePointer = null;
        if (pointer == null)
            return;
        base.OnThumbDragCompleted(new VectorEventArgs { RoutedEvent = Thumb.DragCompletedEvent });
        // Thumb's capture-lost event completes Slider's gesture. Keep the last committed Value.
        pointer.Capture(null);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (_gesturePointer != null && (!IsEffectivelyEnabled || change.Property == OrientationProperty || change.Property == IsDirectionReversedProperty))
            CancelPointerGesture();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelPointerGesture();
        base.OnDetachedFromVisualTree(e);
    }
}
