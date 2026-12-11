using System.ComponentModel;
using Avalonia;
using Avalonia.Layout;
using Avalonia.Media;
using static Visuwhale.Skeuo.Avalonia.Drawing.InstrumentMaterials;

namespace Visuwhale.Skeuo.Avalonia.Drawing;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class FaderChannel : ObservedSurface
{
    public override void Render(DrawingContext c)
    {
        if (Owner is not FaderSlider fader || Bounds.Width < 40 || Bounds.Height < 40)
            return;
        var vertical = fader.Orientation == Orientation.Vertical;
        var cross = vertical ? Bounds.Width : Bounds.Height;
        var length = vertical ? Bounds.Height : Bounds.Width;
        Rect AxisRect(double x, double y, double w, double h) => vertical ? new(x, y, w, h) : new(y, x, h, w);
        Point AxisPoint(double x, double y) => vertical ? new(x, y) : new(y, x);
        var enabled = fader.IsEffectivelyEnabled;
        var frame = new Rect(7, 7, Bounds.Width - 14, Bounds.Height - 15);
        Shadow(c, frame, 7, 3);
        var housing = fader.HousingColor;
        c.DrawRectangle(housing is { } baseColor
                ? Finish(Shade(baseColor, enabled ? .42 : .20), Shade(baseColor, Dark ? -.13 : .02), Shade(baseColor, -.43))
                : Finish(Dark ? "#74816e" : "#e5e9d5", Dark ? "#46573f" : "#b5c1a2", Dark ? "#2d3e29" : "#81936f"),
            new Pen(housing is { } edgeColor ? Brush(Shade(edgeColor, -.55)) : Brush("#374e32"), .8), frame, 7, 7);
        var slit = AxisRect(cross / 2 - 7, 30, 14, Math.Max(1, length - 60));
        c.DrawRectangle(housing is { } recessColor
                ? Finish(Shade(recessColor, -.80), Shade(recessColor, -.68), Shade(recessColor, .14))
                : Finish("#0d1b12", "#172a1b", Dark ? "#718166" : "#b3c39e"),
            new Pen(Brush("#1b2d1e"), 1), slit.Inflate(2), 5, 5);
        c.DrawRectangle(Brush("#102018"), null, slit, 4, 4);
        c.DrawLine(new Pen(housing is { } railColor ? Brush(Shade(railColor, .12)) : Brush(Dark ? "#66755d" : "#97aa82"), 1), AxisPoint(cross / 2 + 3, 34), AxisPoint(cross / 2 + 3, length - 34));
        for (var i = 0; i <= 10; i++)
        {
            var y = 35 + i * (length - 70) / 10;
            var tick = i % 5 == 0 ? 8 : 4;
            var pen = new Pen(housing is { } tickColor
                ? Brush(Shade(tickColor, enabled ? (Dark ? .43 : -.52) : -.25))
                : Brush(enabled ? (Dark ? "#bdc9ac" : "#526747") : (Dark ? "#99a291" : "#7e8b74")), .8);
            c.DrawLine(pen, AxisPoint(cross / 2 - 23 - tick, y), AxisPoint(cross / 2 - 23, y));
            c.DrawLine(pen, AxisPoint(cross / 2 + 23, y), AxisPoint(cross / 2 + 23 + tick, y));
        }
        if (ShowKeyboardFocus && fader.IsFocused && enabled)
            c.DrawRectangle(null, new Pen(Brushes.Black, 1), frame.Inflate(3), 9, 9);
    }
}

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class FaderCap : ObservedSurface
{
    public override void Render(DrawingContext c)
    {
        if (Owner is not FaderSlider fader || Bounds.Width < 12 || Bounds.Height < 12)
            return;
        var enabled = fader.IsEffectivelyEnabled;
        var cap = new Rect(4, 3, Bounds.Width - 8, Bounds.Height - 8);
        Shadow(c, cap, 4, IsEngaged ? 1 : 3);
        var material = fader.CapColor;
        c.DrawRectangle(material is { } sideColor ? Brush(Shade(sideColor, -.62)) : Brush("#263b27"),
            new Pen(material is { } edgeColor ? Brush(Shade(edgeColor, -.78)) : Brush("#1b2c20"), .8),
            cap.Translate(new Vector(0, 2)), 4, 4);
        var face = material is { } faceColor
            ? Finish(Shade(faceColor, enabled ? .58 : .25), Shade(faceColor, Dark ? -.05 : .10), Shade(faceColor, enabled ? -.42 : -.53))
            : enabled ? Finish(Dark ? "#d1dbbb" : "#fffde3", Dark ? "#9aa983" : "#d6dfbc", Dark ? "#607951" : "#9db387")
                : Finish("#acb4a7", "#848f7d", "#586b50");
        c.DrawRectangle(face, new Pen(material is { } rimColor ? Brush(Shade(rimColor, .64))
            : Brush(enabled && fader.IsPointerOver ? "#edf2dc" : "#bdc9aa"), .8), cap, 4, 4);
        var vertical = fader.Orientation == Orientation.Vertical;
        for (var i = -1; i <= 1; i++)
        {
            var pen = new Pen(material is { } gripColor ? Brush(Shade(gripColor, i == 0 ? -.73 : -.28))
                : Brush(i == 0 ? "#1a3021" : "#78896a"), i == 0 ? 2 : .7);
            if (vertical)
                c.DrawLine(pen, new Point(cap.X + 5, cap.Center.Y + i * 5), new Point(cap.Right - 5, cap.Center.Y + i * 5));
            else
                c.DrawLine(pen, new Point(cap.Center.X + i * 5, cap.Y + 5), new Point(cap.Center.X + i * 5, cap.Bottom - 5));
        }
    }
}
