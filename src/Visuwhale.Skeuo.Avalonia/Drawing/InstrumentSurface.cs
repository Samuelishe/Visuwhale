using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace Visuwhale.Skeuo.Avalonia.Drawing;

// Public only for compiled XAML construction. Not a consumer control.
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class InstrumentSurface : Control
{
    public static readonly StyledProperty<Control?> OwnerProperty = AvaloniaProperty.Register<InstrumentSurface, Control?>(nameof(Owner));
    public static readonly StyledProperty<bool> ShowKeyboardFocusProperty = AvaloniaProperty.Register<InstrumentSurface, bool>(nameof(ShowKeyboardFocus));
    public bool ShowKeyboardFocus
    {
        get => GetValue(ShowKeyboardFocusProperty);
        set => SetValue(ShowKeyboardFocusProperty, value);
    }
    public Control? Owner
    {
        get => GetValue(OwnerProperty); set => SetValue(OwnerProperty, value);
    }
    private Control? _observed;
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Observe(Owner);
    }
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Observe(null);
        base.OnDetachedFromVisualTree(e);
    }
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property == OwnerProperty)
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
    private static SolidColorBrush B(string c) => new(Color.Parse(c));
    private static LinearGradientBrush Metal(string top, string middle, string bottom) => new()
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(.3, 1, RelativeUnit.Relative),
        GradientStops = new GradientStops { new(Color.Parse(top), 0), new(Color.Parse(middle), .48), new(Color.Parse(bottom), 1) }
    };
    private static void Circle(DrawingContext c, IBrush b, IPen? p, double x, double y, double r) => c.DrawEllipse(b, p, new Point(x, y), r, r);
    public override void Render(DrawingContext c)
    {
        if (Owner == null || Bounds.Width <= 0 || Bounds.Height <= 0)
            return;
        var dark = ActualThemeVariant == ThemeVariant.Dark;
        using var opacity = c.PushOpacity(Owner is LensIndicator && !Owner.IsEffectivelyEnabled ? .42 : 1);
        var w = Bounds.Width;
        var h = Bounds.Height;
        if (Owner is MechanicalButton button)
            DrawButton(c, w, h, dark, button, ShowKeyboardFocus);
        else if (Owner is RotaryKnob knob)
            DrawKnob(c, w, h, dark, knob, ShowKeyboardFocus);
        else if (Owner is LensIndicator lens)
            DrawLens(c, w, h, lens);
    }
    // Convex metal is lit from upper-left; concave openings reverse this response.
    private static LinearGradientBrush LitMetal(string top, string middle, string bottom) => new()
    {
        StartPoint = new RelativePoint(.1, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(.9, 1, RelativeUnit.Relative),
        GradientStops = new GradientStops { new(Color.Parse(top), 0), new(Color.Parse(middle), .5), new(Color.Parse(bottom), 1) }
    };
    private static Color Shade(Color color, double amount)
    {
        var target = amount >= 0 ? 255 : 0;
        var strength = Math.Clamp(Math.Abs(amount), 0, 1);
        byte Channel(byte value) => (byte)Math.Round(value + (target - value) * strength);
        return Color.FromRgb(Channel(color.R), Channel(color.G), Channel(color.B));
    }
    private static LinearGradientBrush LitMetal(Color top, Color middle, Color bottom) => new()
    {
        StartPoint = new RelativePoint(.1, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(.9, 1, RelativeUnit.Relative),
        GradientStops = new GradientStops { new(top, 0), new(middle, .5), new(bottom, 1) }
    };
    private static void DrawButton(DrawingContext c, double w, double h, bool dark, MechanicalButton b, bool showKeyboardFocus)
    {
        var enabled = b.IsEffectivelyEnabled;
        var pressed = b.IsPressed;
        var frame = new Rect(8, 8, Math.Max(1, w - 16), Math.Max(1, h - 18));
        // Fixed mounting shoulder and its cast shadow, below and to the right.
        for (var spread = 5; spread >= 1; spread--)
            c.DrawRectangle(new SolidColorBrush(Color.FromArgb((byte)(13 - spread), 0, 0, 0)), null,
                frame.Translate(new Vector(1.5, 3)).Inflate(spread * .65), 12, 12);
        c.DrawRectangle(B(dark ? "#151d18" : "#596157"), new Pen(B(dark ? "#101610" : "#7f897c"), 1), frame.Inflate(1), 12, 12);
        c.DrawRectangle(LitMetal(dark ? "#a0aa9d" : "#eef0df", dark ? "#616d60" : "#a2ad9b", dark ? "#333e33" : "#6c7967"),
            new Pen(B(dark ? "#667462" : "#c3cbb8"), .7), frame, 11, 11);
        var well = frame.Deflate(5);
        c.DrawRectangle(LitMetal("#101a13", dark ? "#202d23" : "#46523f", dark ? "#53624d" : "#88977c"),
            new Pen(B("#172319"), .8), well.Inflate(1), 7, 7);

        // The bottom of the moving key stays inside the same socket. Its exposed side
        // shrinks from six to two DIPs when the face travels down by four DIPs.
        var depth = pressed ? 2 : 6;
        var face = new Rect(well.X + 2, well.Y - 1 + (pressed ? 4 : 0), Math.Max(1, well.Width - 4), Math.Max(1, well.Height - 5));
        using (c.PushClip(new RoundedRect(well.Inflate(1), 8)))
        {
            for (var spread = pressed ? 2 : 4; spread >= 1; spread--)
                c.DrawRectangle(new SolidColorBrush(Color.FromArgb((byte)(30 - spread * 4), 0, 0, 0)), null,
                    face.Translate(new Vector(pressed ? .5 : 1.5, depth + 1)).Inflate(spread * .5), 6, 6);
            var side = b.MaterialColor is { } sideColor
                ? LitMetal(Shade(sideColor, -.10), Shade(sideColor, -.38), Shade(sideColor, -.68))
                : LitMetal(dark ? "#4d5c4c" : "#939e85", dark ? "#293a29" : "#65755a", dark ? "#1c2c1f" : "#475b3e");
            c.DrawRectangle(side,
                new Pen(B("#263626"), .8), face.Translate(new Vector(0, depth)), 6, 6);
            var top = !enabled ? (dark ? "#828782" : "#cacdc5") : (dark ? "#aebba0" : "#fff9dc");
            var middle = !enabled ? (dark ? "#626b62" : "#afb7a8") : (dark ? "#697e60" : "#d5ddbc");
            var bottom = !enabled ? (dark ? "#4b554c" : "#8e9b87") : (dark ? "#425a3c" : "#a7b58e");
            if (pressed)
                top = dark ? "#7c9070" : "#cad3ad";
            var finish = b.MaterialColor is { } faceColor
                ? LitMetal(Shade(faceColor, enabled ? (pressed ? .30 : .58) : .28),
                    Shade(faceColor, dark ? -.18 : .06), Shade(faceColor, enabled ? -.38 : -.48))
                : LitMetal(top, middle, bottom);
            c.DrawRectangle(finish, new Pen(B(pressed ? "#32452f" : (dark ? "#c3ccb5" : "#fffde7")), .8), face, 6, 6);
            // Fine brushing follows the material rather than adding a decorative layer.
            using (c.PushClip(new RoundedRect(face.Deflate(1), 5)))
            {
                for (var y = face.Y + 2; y < face.Bottom; y += 2)
                    c.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(enabled ? (byte)9 : (byte)4, 255, 255, 240)), .5), new Point(face.X, y), new Point(face.Right, y));
                if (pressed)
                    c.DrawRectangle(new LinearGradientBrush
                    {
                        StartPoint = new RelativePoint(.5, 0, RelativeUnit.Relative),
                        EndPoint = new RelativePoint(.5, 1, RelativeUnit.Relative),
                        GradientStops = new GradientStops { new(Color.FromArgb(72, 7, 14, 8), 0), new(Color.FromArgb(22, 7, 14, 8), .4), new(Colors.Transparent, 1) }
                    }, null, new Rect(face.X, face.Y, face.Width, Math.Min(10, face.Height)));
            }
        }
        if (showKeyboardFocus && b.IsFocused && enabled)
            c.DrawRectangle(null, new Pen(Brushes.Black, 1), frame.Inflate(3), 14, 14);
    }
    private static void DrawKnob(DrawingContext c, double w, double h, bool dark, RotaryKnob k, bool showKeyboardFocus)
    {
        var enabled = k.IsEffectivelyEnabled;
        var x = w / 2;
        var y = h / 2;
        var r = Math.Max(1, Math.Min(w, h) / 2 - 14);
        for (var i = 6; i > 0; i--)
            Circle(c, new SolidColorBrush(Color.FromArgb((byte)(17 - i), 0, 0, 0)), null, x + 2, y + 4, r + i);
        var material = k.MaterialColor;
        var rim = material is { } rimColor
            ? LitMetal(Shade(rimColor, .38), Shade(rimColor, -.24), Shade(rimColor, -.67))
            : LitMetal("#bfc8b7", "#73826e", "#344531");
        Circle(c, rim, new Pen(B(dark ? "#6d7f63" : "#7c8b71"), 1), x, y, r);
        for (var i = 0; i < 96; i++)
        {
            var a = i * Math.PI / 48;
            // Each flute's normal sees the same upper-left light as the frame/face.
            var illumination = Math.Max(0, -.6 * Math.Cos(a) - .8 * Math.Sin(a));
            var luminance = (byte)(enabled ? 105 + illumination * 116 : 107 + illumination * 63);
            var col = material is { } fluteColor
                ? Shade(fluteColor, -.48 + illumination * (enabled ? .95 : .55))
                : Color.FromRgb(luminance, (byte)Math.Min(255, luminance + (enabled ? 9 : 3)), (byte)Math.Max(0, luminance - (enabled ? 13 : 1)));
            var p = new Point(x + Math.Cos(a) * (r - 1), y + Math.Sin(a) * (r - 1));
            c.DrawLine(new Pen(new SolidColorBrush(col), 1), p, new Point(x + Math.Cos(a) * (r - 7), y + Math.Sin(a) * (r - 7)));
        }
        Circle(c, B("#1d2a1c"), new Pen(B(dark ? "#7c8d71" : "#c3ceae"), .7), x, y, r - 8);
        var face = material is { } faceColor
            ? LitMetal(Shade(faceColor, enabled ? (dark ? .30 : .65) : .30),
                Shade(faceColor, dark ? -.18 : .03), Shade(faceColor, enabled ? -.45 : -.55))
            : !enabled ? LitMetal(dark ? "#7b827d" : "#c5cac1", dark ? "#5e6860" : "#a3afa1", dark ? "#46534a" : "#7f917f")
            : LitMetal(dark ? "#a4b497" : "#fffde3", dark ? "#637d58" : "#cedabb", dark ? "#384f30" : "#91a67e");
        Circle(c, face, new Pen(B(enabled ? "#24391e" : "#536354"), 1.2), x, y - 1, r - 11);
        for (var i = 0; i <= 10; i++)
        {
            var a = (135 + i * 27) * Math.PI / 180;
            c.DrawLine(new Pen(B(dark ? "#a2b397" : "#627257"), i % 5 == 0 ? 2 : 1), new Point(x + Math.Cos(a) * (r + 5), y + Math.Sin(a) * (r + 5)), new Point(x + Math.Cos(a) * (r + 9), y + Math.Sin(a) * (r + 9)));
        }
        var fraction = k.Maximum > k.Minimum ? (k.Value - k.Minimum) / (k.Maximum - k.Minimum) : 0;
        var angle = (135 + 270 * fraction) * Math.PI / 180;
        var p1 = new Point(x + Math.Cos(angle) * (r * .38), y - 1 + Math.Sin(angle) * (r * .38));
        var p2 = new Point(x + Math.Cos(angle) * (r * .68), y - 1 + Math.Sin(angle) * (r * .68));
        c.DrawLine(new Pen(B("#21331f"), 5, lineCap: PenLineCap.Round), p1, p2);
        c.DrawLine(new Pen(B(enabled ? "#d3edc4" : "#b1b9b1"), 1.4, lineCap: PenLineCap.Round), p1, p2);
        if (showKeyboardFocus && k.IsFocused && enabled)
            Circle(c, Brushes.Transparent, new Pen(Brushes.Black, 1), x, y, r + 12);
    }
    private static void DrawLens(DrawingContext c, double w, double h, LensIndicator l)
    {
        var x = w / 2;
        var y = h / 2;
        var r = Math.Max(1, Math.Min(w, h) / 2 - 12);
        var col = l.LensColor;
        if (l.IsOn)
            Circle(c, new RadialGradientBrush { GradientStops = new GradientStops { new(Color.FromArgb(100, col.R, col.G, col.B), 0), new(Colors.Transparent, 1) } }, null, x, y, r + 12);
        Circle(c, Metal("#dee2cd", "#35443a", "#9daa96"), new Pen(B("#27392d"), 1), x, y, r);
        Circle(c, B("#14271d"), null, x, y, r - 3);
        var bright = l.IsOn ? col : Color.FromRgb((byte)(col.R * .17), (byte)(col.G * .17), (byte)(col.B * .17));
        Circle(c, new RadialGradientBrush { Center = new RelativePoint(.4, .35, RelativeUnit.Relative), GradientStops = new GradientStops { new(bright, 0), new(Color.FromRgb((byte)(bright.R * .3), (byte)(bright.G * .3), (byte)(bright.B * .3)), 1) } }, new Pen(B("#73907a"), .6), x, y, r - 5);
        c.DrawEllipse(Metal("#80ffffff", "#28ffffff", "#00ffffff"), null, new Rect(x - r * .56, y - r * .65, r * 1.12, r * .62));
    }
}

