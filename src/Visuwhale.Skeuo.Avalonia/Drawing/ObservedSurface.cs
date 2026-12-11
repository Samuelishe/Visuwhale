using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace Visuwhale.Skeuo.Avalonia.Drawing;

/// <summary>Template drawing plumbing, not a consumer-facing control.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public abstract class ObservedSurface : Control
{
    public static readonly StyledProperty<Control?> OwnerProperty = AvaloniaProperty.Register<ObservedSurface, Control?>(nameof(Owner));
    public static readonly StyledProperty<bool> ShowKeyboardFocusProperty = AvaloniaProperty.Register<ObservedSurface, bool>(nameof(ShowKeyboardFocus));
    public static readonly StyledProperty<bool> IsEngagedProperty = AvaloniaProperty.Register<ObservedSurface, bool>(nameof(IsEngaged));
    private Control? _observed;
    private bool _attached;
    public Control? Owner
    {
        get => GetValue(OwnerProperty); set => SetValue(OwnerProperty, value);
    }
    public bool ShowKeyboardFocus
    {
        get => GetValue(ShowKeyboardFocusProperty); set => SetValue(ShowKeyboardFocusProperty, value);
    }
    public bool IsEngaged
    {
        get => GetValue(IsEngagedProperty); set => SetValue(IsEngagedProperty, value);
    }
    protected bool Dark => ActualThemeVariant == ThemeVariant.Dark;
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _attached = true;
        Observe(Owner);
    }
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _attached = false;
        Observe(null);
        base.OnDetachedFromVisualTree(e);
    }
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property == OwnerProperty && _attached)
            Observe(Owner);
        InvalidateVisual();
    }
    private void Observe(Control? owner)
    {
        if (_observed != null)
            _observed.PropertyChanged -= Changed;
        _observed = owner;
        if (_observed != null)
            _observed.PropertyChanged += Changed;
        InvalidateVisual();
    }
    private void Changed(object? sender, AvaloniaPropertyChangedEventArgs e) => InvalidateVisual();
}

internal static class InstrumentMaterials
{
    public static SolidColorBrush Brush(string color) => new(Color.Parse(color));
    public static SolidColorBrush Brush(Color color) => new(color);
    public static Color Shade(Color color, double amount)
    {
        var target = amount >= 0 ? 255 : 0;
        var strength = Math.Clamp(Math.Abs(amount), 0, 1);
        byte Channel(byte value) => (byte)Math.Round(value + (target - value) * strength);
        return Color.FromRgb(Channel(color.R), Channel(color.G), Channel(color.B));
    }
    public static LinearGradientBrush Finish(Color light, Color mid, Color shade) => new()
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
        GradientStops = new GradientStops { new(light, 0), new(mid, .48), new(shade, 1) }
    };
    public static LinearGradientBrush Finish(string light, string mid, string shade) => new()
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
        GradientStops = new GradientStops { new(Color.Parse(light), 0), new(Color.Parse(mid), .48), new(Color.Parse(shade), 1) }
    };
    public static void Shadow(DrawingContext c, Rect shape, double radius, double depth)
    {
        for (var i = 5; i >= 1; i--)
            c.DrawRectangle(new SolidColorBrush(Color.FromArgb((byte)(20 - i * 2), 0, 0, 0)), null,
                shape.Translate(new Vector(depth * .3, depth)).Inflate(i * .6), radius, radius);
    }
}
