using System.ComponentModel;
using Avalonia;
using Avalonia.Media;
using static Visuwhale.Skeuo.Avalonia.Drawing.InstrumentMaterials;

namespace Visuwhale.Skeuo.Avalonia.Drawing;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class LevelMeterSurface : ObservedSurface
{
    private const int SegmentCount = 16;

    public override void Render(DrawingContext c)
    {
        if (Owner is not LevelMeter meter || Bounds.Width < 60 || Bounds.Height < 30)
            return;
        var housing = meter.HousingColor ?? Color.Parse(Dark ? "#657169" : "#aebbb0");
        var frame = new Rect(5, 5, Bounds.Width - 11, Bounds.Height - 12);
        var enabled = meter.IsEffectivelyEnabled;
        using var disabled = c.PushOpacity(enabled ? 1 : .57);
        Shadow(c, frame, 8, 3);
        c.DrawRectangle(Finish(Shade(housing, .47), Shade(housing, -.04), Shade(housing, -.50)),
            new Pen(Brush(Shade(housing, -.64)), 1), frame, 8, 8);
        var glass = frame.Deflate(6);
        c.DrawRectangle(Finish(Color.Parse("#090f12"), Color.Parse("#182522"), Color.Parse("#26332b")),
            new Pen(Brush(Shade(housing, -.74)), 1), glass, 4, 4);
        var value = meter.Maximum == meter.Minimum ? (meter.Value >= meter.Maximum ? 1 : 0)
            : Math.Clamp((meter.Value - meter.Minimum) / (meter.Maximum - meter.Minimum), 0, 1);
        var peak = meter.PeakValue is { } peakValue
            ? meter.Maximum == meter.Minimum ? 1 : Math.Clamp((peakValue - meter.Minimum) / (meter.Maximum - meter.Minimum), 0, 1)
            : (double?)null;
        var track = glass.Deflate(5);
        var gap = Math.Clamp(track.Width * .012, 1.2, 3);
        var segmentWidth = (track.Width - gap * (SegmentCount - 1)) / SegmentCount;
        if (segmentWidth < 2)
            return;
        using (c.PushClip(new RoundedRect(glass, 4)))
        {
            for (var i = 0; i < SegmentCount; i++)
            {
                var segment = new Rect(track.X + i * (segmentWidth + gap), track.Y, segmentWidth, track.Height);
                var zone = (i + .5) / SegmentCount;
                var color = zone < .62 ? meter.LowColor : zone < .84 ? meter.MidColor : meter.HighColor;
                c.DrawRectangle(Finish(Shade(color, -.86), Shade(color, -.76), Shade(color, -.91)),
                    new Pen(Brush(Shade(color, -.67)), .5), segment, 1.5, 1.5);
                if ((i + 1.0) / SegmentCount <= value + 1e-9)
                {
                    c.DrawRectangle(Brush(Color.FromArgb(38, color.R, color.G, color.B)), null,
                        segment.Inflate(Math.Min(2.8, gap * .65)), 2, 2);
                    c.DrawRectangle(Finish(Shade(color, .52), color, Shade(color, -.24)),
                        new Pen(Brush(Shade(color, .20)), .5), segment.Deflate(.6), 1, 1);
                    c.DrawLine(new Pen(Brush(Shade(color, .72)), .6),
                        new(segment.X + 1, segment.Y + 1.2), new(segment.Right - 1, segment.Y + 1.2));
                }
                if (peak is { } p && i == Math.Clamp((int)Math.Ceiling(p * SegmentCount) - 1, 0, SegmentCount - 1))
                    c.DrawRectangle(null, new Pen(Brush(Shade(color, .75)), 1), segment.Inflate(1), 2, 2);
            }
        }
        c.DrawLine(new Pen(Brush(Shade(housing, .40)), .8), new(glass.X + 4, glass.Y + 1), new(glass.Right - 4, glass.Y + 1));
    }
}
