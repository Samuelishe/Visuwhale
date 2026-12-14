using System.ComponentModel;
using Avalonia;
using Avalonia.Media;
using static Visuwhale.Skeuo.Avalonia.Drawing.InstrumentMaterials;

namespace Visuwhale.Skeuo.Avalonia.Drawing;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class IlluminatedSurface : ObservedSurface
{
    public override void Render(DrawingContext c)
    {
        if (Owner is not IlluminatedButton button || Bounds.Width < 36 || Bounds.Height < 36)
            return;
        var u = Math.Min(Bounds.Width, Bounds.Height) / 96;
        var center = Bounds.Center;
        var r = Math.Min(Bounds.Width, Bounds.Height) / 2 - 8 * u;
        var enabled = button.IsEffectivelyEnabled;
        var pressed = button.IsPressed && enabled;
        var lit = button.IsLit;
        var housing = button.HousingColor ?? Color.Parse(Dark ? "#83918a" : "#b4c0af");
        var light = button.LightColor;

        // Fixed casting, recessed socket, then a cap with a separate exposed side.
        var frame = new Rect(center.X - r, center.Y - r, 2 * r, 2 * r);
        Shadow(c, frame, r, 3 * u);
        c.DrawEllipse(Finish(Shade(housing, enabled ? .58 : .30), Shade(housing, -.10), Shade(housing, -.56)),
            new Pen(Brush(Shade(housing, -.63)), u), center, r, r);
        c.DrawEllipse(Finish(Shade(housing, -.80), Shade(housing, -.70), Shade(housing, -.36)),
            new Pen(Brush(Shade(housing, -.83)), .8 * u), center, r - 5 * u, r - 5 * u);

        var capRadius = r - 10 * u;
        var travel = pressed ? 5 * u : 0;
        var faceCenter = new Point(center.X, center.Y - 2 * u + travel);
        var sideDepth = pressed ? .5 * u : 5.5 * u;
        var sideCenter = faceCenter + new Vector(0, sideDepth);
        c.DrawEllipse(new SolidColorBrush(Color.FromArgb((byte)(pressed ? 105 : 83), 0, 0, 0)), null,
            sideCenter + new Vector(1 * u, 2 * u), capRadius + 2 * u, capRadius + 2 * u);
        c.DrawEllipse(Finish(Shade(housing, -.40), Shade(housing, -.66), Shade(housing, -.83)),
            new Pen(Brush(Shade(housing, -.78)), .6 * u), sideCenter, capRadius, capRadius);

        // The glass remains a dark translucent body when off. Illumination
        // changes light within it and the cavity behind it, not a pasted disc.
        if (lit)
            c.DrawEllipse(new RadialGradientBrush
            {
                GradientStops = new GradientStops
                {
                    new(Color.FromArgb((byte)(enabled ? 80 : 28), light.R, light.G, light.B), 0),
                    new(Color.FromArgb((byte)(enabled ? 18 : 7), light.R, light.G, light.B), .62),
                    new(Colors.Transparent, 1)
                }
            }, null, center, r + 7 * u, r + 7 * u);
        var inner = lit ? Shade(light, enabled ? -.37 : -.62) : Shade(light, -.85);
        var outer = lit ? Shade(light, enabled ? -.77 : -.86) : Shade(light, -.94);
        c.DrawEllipse(new RadialGradientBrush
        {
            Center = new RelativePoint(.36, .28, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(.36, .28, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new(lit ? Shade(light, enabled ? .42 : -.24) : Shade(light, -.72), 0),
                new(inner, .54),
                new(outer, 1)
            }
        }, new Pen(Brush(Shade(housing, -.70)), u), faceCenter, capRadius - u, capRadius - u);
        c.DrawEllipse(null, new Pen(Brush(lit ? Shade(light, enabled ? -.32 : -.63) : Shade(housing, -.30)), .8 * u),
            faceCenter, capRadius - 3 * u, capRadius - 3 * u);

        if (ShowKeyboardFocus && button.IsFocused && enabled)
            c.DrawEllipse(null, new Pen(Brushes.Black, 1), center, r + 4 * u, r + 4 * u);
    }
}
