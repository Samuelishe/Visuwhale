using System.ComponentModel;
using Avalonia;
using Avalonia.Media;
using static Visuwhale.Skeuo.Avalonia.Drawing.InstrumentMaterials;

namespace Visuwhale.Skeuo.Avalonia.Drawing;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class RockerSurface : ObservedSurface
{
    public override void Render(DrawingContext c)
    {
        if (Owner is not RockerSwitch rocker || Bounds.Width < 40 || Bounds.Height < 52)
            return;
        var w = Bounds.Width;
        var h = Bounds.Height;
        var enabled = rocker.IsEffectivelyEnabled;
        var housing = rocker.HousingColor ?? Color.Parse(Dark ? "#68766b" : "#b7c5b1");
        var key = rocker.KeyColor ?? Color.Parse(Dark ? "#aab7a4" : "#dadfc8");
        var u = Math.Min(w / 112, h / 148);
        using var disabled = c.PushOpacity(enabled ? 1 : .62);
        var frame = new Rect(6 * u, 5 * u, w - 12 * u, h - 12 * u);
        Shadow(c, frame, 8 * u, 3 * u);
        c.DrawRectangle(Finish(Shade(housing, .53), Shade(housing, -.05), Shade(housing, -.48)),
            new Pen(Brush(Shade(housing, -.63)), u), frame, 8 * u, 8 * u);
        var well = frame.Deflate(5 * u);
        c.DrawRectangle(Finish(Shade(housing, -.77), Shade(housing, -.66), Shade(housing, -.39)),
            new Pen(Brush(Shade(housing, -.79)), u), well, 5 * u, 5 * u);

        // The key rocks around a fixed horizontal pivot. A raised end exposes a
        // dark vertical side; the opposite end recedes into a visible socket gap.
        var tilt = Math.Clamp(rocker.VisualTilt, -1, 1);
        // Positive tilt presses the upper end into the well and lifts the
        // lower end. Negative tilt reverses both roles. Every exposure and
        // contact shadow is derived from this same continuous coordinate.
        var topLift = Math.Max(-tilt, 0);
        var bottomLift = Math.Max(tilt, 0);
        var topPress = bottomLift;
        var bottomPress = topLift;
        var left = well.X + u;
        var right = well.Right - u;
        var middle = well.Center.Y;
        var top = well.Y + (4 + 10 * topLift - 2 * topPress) * u;
        var bottom = well.Bottom - (4 + 10 * bottomLift - 2 * bottomPress) * u;
        // The side bevel has a constant width along the key. Changing its
        // width at the pivot produces false triangular faces as the key rocks.
        var sideInset = 1.8 * u;
        using (c.PushClip(new RoundedRect(well, 5 * u)))
        {
            if (topLift > 0)
                c.DrawGeometry(FaceFinish(Shade(key, -.34), Shade(key, -.56), Shade(key, -.75)), null,
                    Quad(new(left, top - 10 * u * topLift), new(right, top - 10 * u * topLift), new(right, top), new(left, top)));
            if (bottomLift > 0)
                c.DrawGeometry(FaceFinish(Shade(key, -.26), Shade(key, -.57), Shade(key, -.75)), null,
                    Quad(new(left, bottom), new(right, bottom), new(right, bottom + 10 * u * bottomLift), new(left, bottom + 10 * u * bottomLift)));
            c.DrawRectangle(FaceFinish(Shade(key, -.13), Shade(key, -.28), Shade(key, -.43)), null,
                new Rect(left, top, right - left, bottom - top));
            var topFace = Quad(new(left + sideInset, top), new(right - sideInset, top),
                new(right - sideInset, middle), new(left + sideInset, middle));
            var bottomFace = Quad(new(left + sideInset, middle), new(right - sideInset, middle),
                new(right - sideInset, bottom), new(left + sideInset, bottom));
            double Mix(double off, double on) => off + (on - off) * (tilt + 1) / 2;
            c.DrawGeometry(FaceFinish(Shade(key, .14), Shade(key, -.08), Shade(key, -.28)), null,
                Quad(new(left, top), new(left + sideInset, top), new(left + sideInset, middle), new(left, middle)));
            c.DrawGeometry(FaceFinish(Shade(key, -.29), Shade(key, -.39), Shade(key, -.49)), null,
                Quad(new(right - sideInset, top), new(right, top), new(right, middle), new(right - sideInset, middle)));
            c.DrawGeometry(FaceFinish(Shade(key, .11), Shade(key, -.10), Shade(key, -.30)), null,
                Quad(new(left, middle), new(left + sideInset, middle), new(left + sideInset, bottom), new(left, bottom)));
            c.DrawGeometry(FaceFinish(Shade(key, -.30), Shade(key, -.41), Shade(key, -.52)), null,
                Quad(new(right - sideInset, middle), new(right, middle), new(right, bottom), new(right - sideInset, bottom)));
            c.DrawGeometry(FaceFinish(Shade(key, Mix(.48, -.25)), Shade(key, Mix(.16, -.12)), Shade(key, Mix(-.20, -.05))), null, topFace);
            // As the lower end rises, its face becomes evenly exposed to the
            // scene light. A bright band in the middle followed by a deep
            // shadow at the tip makes a planar key read as a rounded hump.
            c.DrawGeometry(FaceFinish(Shade(key, Mix(-.05, .14)), Shade(key, Mix(-.08, .07)), Shade(key, Mix(-.18, -.06))), null, bottomFace);
            if (topPress > 0)
            {
                using var contact = c.PushOpacity(topPress * .75);
                c.DrawRectangle(FaceFinish(Shade(key, -.44), Shade(key, -.29), Shade(key, -.08)), null,
                    new Rect(left + sideInset, top, right - left - 2 * sideInset, 2.5 * u));
            }
            if (bottomPress > 0)
            {
                using var contact = c.PushOpacity(bottomPress * .75);
                c.DrawRectangle(FaceFinish(Shade(key, -.08), Shade(key, -.29), Shade(key, -.44)), null,
                    new Rect(left + sideInset, bottom - 2.5 * u, right - left - 2 * sideInset, 2.5 * u));
            }
            c.DrawLine(new Pen(Brush(Shade(key, -.32)), .75 * u), new(left, middle), new(right, middle));
        }
        if (ShowKeyboardFocus && rocker.IsFocused && enabled)
            c.DrawRectangle(null, new Pen(Brushes.Black, 1), frame.Inflate(3 * u), 9 * u, 9 * u);
    }

    private static StreamGeometry Quad(Point a, Point b, Point d, Point e)
    {
        var shape = new StreamGeometry();
        using var g = shape.Open();
        g.BeginFigure(a, true);
        g.LineTo(b);
        g.LineTo(d);
        g.LineTo(e);
        g.EndFigure(true);
        return shape;
    }

    private static LinearGradientBrush FaceFinish(Color top, Color mid, Color bottom) => new()
    {
        StartPoint = new RelativePoint(.5, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(.5, 1, RelativeUnit.Relative),
        GradientStops = new GradientStops { new(top, 0), new(mid, .5), new(bottom, 1) }
    };
}
