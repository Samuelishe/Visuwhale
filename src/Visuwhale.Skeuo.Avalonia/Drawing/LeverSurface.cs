using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Media;

namespace Visuwhale.Skeuo.Avalonia.Drawing;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class LeverSurface : ObservedSurface
{
    public override void Render(DrawingContext c)
    {
        if (Owner is not LeverSwitch lever || Bounds.Width < 30 || Bounds.Height < 50)
            return;

        using (c.PushTransform(Matrix.CreateScale(Bounds.Width / 100, Bounds.Height / 150)))
        {
            var housing = Dark ? Shade(lever.HousingColor, -.26) : lever.HousingColor;
            var metal = Dark ? Shade(lever.MetalColor, -.10) : lever.MetalColor;
            var enabled = lever.IsEffectivelyEnabled;
            if (!enabled)
            {
                housing = Shade(housing, -.12);
                metal = Shade(metal, -.18);
            }
            var p = Math.Clamp(lever.DragPosition ?? (lever.IsChecked is true ? 1 : lever.IsChecked is false ? -1 : 0), -1, 1);
            // The centre of the swing is nearest the viewer, so its projection is largest.
            var proximity = 1 - Math.Abs(p);
            var face = new Rect(9, 8, 82, 132);

            // The cast housing, inset rim and deep opening stay fixed as the lever moves.
            c.DrawRectangle(Solid(Shade(housing, -.72)), null, face.Translate(new Vector(2, 4)), 13, 13);
            c.DrawRectangle(Ramp(Shade(housing, .55), Shade(housing, -.12), Shade(housing, -.50), true),
                new Pen(Solid(Shade(housing, -.75)), 1.1), face, 12, 12);
            c.DrawLine(new Pen(Solid(Shade(housing, .75)), 1.4), new Point(20, 11), new Point(77, 11));
            c.DrawLine(new Pen(Solid(Shade(housing, -.53)), 1.2), new Point(18, 137), new Point(82, 137));

            var rim = new Rect(26, 25, 48, 103);
            c.DrawRectangle(Ramp(Shade(housing, -.65), Shade(housing, .25), Shade(housing, .47), true),
                new Pen(Solid(Shade(housing, -.82)), 1.1), rim, 23, 23);
            var throat = new Rect(31, 30, 38, 93);
            c.DrawRectangle(Ramp(Shade(housing, -.88), Shade(housing, -.94), Shade(housing, -.68)), null, throat, 19, 19);
            c.DrawEllipse(Solid(Shade(housing, -.99)), null, new Point(50, 76), 17, 39);
            c.DrawEllipse(Ramp(Shade(housing, -.36), Shade(housing, -.81), Shade(housing, -.93), true),
                null, new Point(50, 76), 13, 17);

            // A single depth coordinate drives the ball, projected stem, shadow and grip.
            var gripY = 76 - p * 42;
            var gripWidth = 44 + proximity * 13;
            var gripHeight = 19 + proximity * 7;
            var gripLeft = 50 - gripWidth / 2;
            var gripTop = gripY - gripHeight / 2;
            var shaftTip = p >= 0 ? gripY + 4 : gripY - 4;
            var shaft = Quad(new Point(44, 76), new Point(56, 76), new Point(54, shaftTip), new Point(46, shaftTip));
            using (c.PushTransform(Matrix.CreateTranslation(3 + p, 3 + proximity * 2)))
                c.DrawGeometry(Solid(Color.FromArgb((byte)(75 + proximity * 55), 0, 0, 0)), null, shaft);
            c.DrawEllipse(Ramp(Shade(metal, .55), Shade(metal, -.23), Shade(metal, -.67), true),
                new Pen(Solid(Shade(metal, -.83)), 1), new Point(50, 76), 11, 12);
            c.DrawGeometry(Ramp(Shade(metal, .70 - p * .09), Shade(metal, -.06), Shade(metal, -.70 + p * .08), true),
                new Pen(Solid(Shade(metal, -.76)), .65), shaft);
            c.DrawLine(new Pen(Solid(Shade(metal, .83)), 1.25), new Point(46.5, 76), new Point(47.4, shaftTip));

            // The foreground lip occludes the stem root inside the opening.
            c.DrawEllipse(Ramp(Shade(housing, -.28), Shade(housing, -.72), Shade(housing, -.88)),
                null, new Point(50, 112), 17, 7);
            c.DrawLine(new Pen(Solid(Shade(housing, .39)), 1), new Point(35, 113), new Point(65, 113));

            var grip = new Rect(gripLeft, gripTop, gripWidth, gripHeight);
            var shadow = new Rect(gripLeft + 2 + p, gripTop + 5 + proximity * 5, gripWidth, gripHeight);
            c.DrawRectangle(Solid(Color.FromArgb((byte)(95 + proximity * 55), 0, 0, 0)), null, shadow, 5, 5);
            var right = Quad(new Point(grip.Right - 5, grip.Top + 2), new Point(grip.Right + 2, grip.Top + 5),
                new Point(grip.Right + 2, grip.Bottom + 3 + proximity * 3), new Point(grip.Right - 5, grip.Bottom));
            c.DrawGeometry(Ramp(Shade(metal, -.38), Shade(metal, -.66), Shade(metal, -.78)), null, right);
            var lower = new Rect(grip.Left + 2, grip.Bottom - 3, grip.Width - 3, 7 + proximity * 3);
            c.DrawRectangle(Ramp(Shade(metal, -.12), Shade(metal, -.55), Shade(metal, -.75)),
                new Pen(Solid(Shade(metal, -.83)), .7), lower, 3, 3);
            c.DrawRectangle(enabled
                    ? Ramp(Shade(metal, .75 + p * .04), Shade(metal, .24 - p * .08), Shade(metal, -.38 - p * .05), true)
                    : Ramp(Shade(metal, .34), Shade(metal, -.11), Shade(metal, -.51), true),
                new Pen(Solid(Shade(metal, -.75)), .8), grip, 5, 5);
            c.DrawLine(new Pen(Solid(Shade(metal, .92)), 1.25),
                new Point(grip.Left + 5, grip.Top + 2), new Point(grip.Right - 6, grip.Top + 2));
            for (var i = 0; i < 7; i++)
            {
                var x = grip.Left + 6 + i * (grip.Width - 12) / 6;
                c.DrawLine(new Pen(Solid(Shade(metal, -.30)), .75),
                    new Point(x, grip.Top + 5), new Point(x - p * 1.3, grip.Bottom - 3));
                c.DrawLine(new Pen(Solid(Shade(metal, .57)), .55),
                    new Point(x + 1, grip.Top + 5), new Point(x + 1 - p * 1.3, grip.Bottom - 3));
            }
            if (ShowKeyboardFocus && lever.IsFocused && enabled)
                c.DrawRectangle(null, new Pen(Brushes.Black, 1), face.Inflate(3), 15, 15);
        }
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

    private static SolidColorBrush Solid(Color color) => new(color);

    private static Color Shade(Color color, double amount)
    {
        var target = amount >= 0 ? 255 : 0;
        var strength = Math.Clamp(Math.Abs(amount), 0, 1);
        byte Channel(byte value) => (byte)Math.Round(value + (target - value) * strength);
        return Color.FromRgb(Channel(color.R), Channel(color.G), Channel(color.B));
    }

    private static LinearGradientBrush Ramp(Color light, Color middle, Color dark, bool diagonal = false) => new()
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(diagonal ? 1 : 0, 1, RelativeUnit.Relative),
        GradientStops = new GradientStops { new(light, 0), new(middle, .48), new(dark, 1) }
    };
}
