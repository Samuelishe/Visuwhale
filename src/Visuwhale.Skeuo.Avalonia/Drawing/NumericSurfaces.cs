using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using static Visuwhale.Skeuo.Avalonia.Drawing.InstrumentMaterials;

namespace Visuwhale.Skeuo.Avalonia.Drawing;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class NumericHousingSurface : ObservedSurface
{
    public override void Render(DrawingContext c)
    {
        if (Owner is not InstrumentNumericUpDown numeric || Bounds.Width < 90 || Bounds.Height < 35)
            return;
        var u = Math.Min(Bounds.Height / 58, Bounds.Width / 200);
        var housing = numeric.HousingColor ?? Color.Parse(Dark ? "#68766b" : "#b8c4b2");
        var frame = new Rect(4 * u, 4 * u, Bounds.Width - 8 * u, Bounds.Height - 9 * u);
        Shadow(c, frame, 7 * u, 2.5 * u);
        c.DrawRectangle(Finish(Shade(housing, .52), Shade(housing, -.06), Shade(housing, -.52)),
            new Pen(Brush(Shade(housing, -.63)), .8 * u), frame, 7 * u, 7 * u);
        var well = frame.Deflate(4 * u);
        c.DrawRectangle(Finish(Shade(housing, -.78), Shade(housing, -.59), Shade(housing, -.28)),
            new Pen(Brush(Shade(housing, -.77)), .7 * u), well, 4 * u, 4 * u);
        var keyWidth = numeric.ShowButtonSpinner ? 42.0 : 0;
        var leftSpinner = numeric.ButtonSpinnerLocation == Location.Left;
        var field = new Rect(well.X + 2 * u + (leftSpinner ? keyWidth : 0), well.Y + 2 * u,
            Math.Max(1, well.Width - 4 * u - keyWidth), well.Height - 4 * u);
        var surface = Dark ? Color.Parse("#293a32") : Color.Parse("#e3e8d8");
        c.DrawRectangle(Finish(Shade(surface, -.16), surface, Shade(surface, .14)),
            new Pen(Brush(Shade(housing, -.48)), .7 * u), field, 2 * u, 2 * u);
        if (!numeric.IsEffectivelyEnabled)
        {
            using var opacity = c.PushOpacity(.22);
            c.DrawRectangle(Brush(housing), null, field, 2 * u, 2 * u);
        }
    }
}

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class NumericSpinSurface : ObservedSurface
{
    public static readonly StyledProperty<bool> IsIncreaseProperty =
        AvaloniaProperty.Register<NumericSpinSurface, bool>(nameof(IsIncrease));
    public bool IsIncrease { get => GetValue(IsIncreaseProperty); set => SetValue(IsIncreaseProperty, value); }

    public override void Render(DrawingContext c)
    {
        if (Owner is not InstrumentNumericUpDown numeric || Bounds.Width < 18 || Bounds.Height < 12)
            return;
        var u = Math.Min(Bounds.Width / 42, Bounds.Height / 22);
        var enabled = numeric.IsEffectivelyEnabled && !numeric.IsReadOnly && IsEnabled;
        var material = numeric.KeyColor ?? Color.Parse(Dark ? "#a8b5a5" : "#c9d2bd");
        var press = IsEngaged && enabled;
        var frame = new Rect(1 * u, 1 * u, Bounds.Width - 2 * u, Bounds.Height - 2 * u);
        c.DrawRectangle(Brush(Shade(material, -.72)), null, frame, 2 * u, 2 * u);
        var face = new Rect(frame.X + u, frame.Y + (press ? 2 : 0) * u,
            frame.Width - 2 * u, frame.Height - (press ? 3 : 2) * u);
        c.DrawRectangle(Finish(Shade(material, enabled ? .43 : .12), Shade(material, -.08), Shade(material, -.42)),
            new Pen(Brush(Shade(material, -.53)), .7 * u), face, 2 * u, 2 * u);
        var x = face.Center.X;
        var y = face.Center.Y;
        var dy = IsIncrease ? 1 : -1;
        var pen = new Pen(Brush(Shade(material, -.76)), 1.8 * u, lineCap: PenLineCap.Round);
        c.DrawLine(pen, new Point(x - 4 * u, y + dy * 1.5 * u), new Point(x, y - dy * 2 * u));
        c.DrawLine(pen, new Point(x, y - dy * 2 * u), new Point(x + 4 * u, y + dy * 1.5 * u));
    }
}
