using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Visuwhale.Skeuo.Avalonia;
using Visuwhale.Skeuo.Avalonia.Drawing;
using Xunit;

namespace Visuwhale.Tests;

public class FocusTests
{
    [AvaloniaTheory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void Pointer_focus_has_no_outline_and_Tab_focus_is_visible(bool knob, bool dark)
    {
        Control target = knob ? new RotaryKnob { Maximum = 100, Value = 50 } : new MechanicalButton();
        target.Width = 120;
        target.Height = 120;
        target.Margin = new Thickness(20, 40, 0, 0);
        target.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;
        target.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;
        var previous = new Button { Width = 12, Height = 12, HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left, VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top };
        var w = new Window
        {
            Width = 280, Height = 240,
            RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light,
            Background = Brush.Parse(dark ? "#303934" : "#e1e4de"),
            Content = new Panel { Children = { previous, target } }
        };
        try
        {
            w.Show();
            w.UpdateLayout();
            previous.Focus(NavigationMethod.Pointer);
            w.MouseMove(new Point(60, 80));
            var surface = Assert.Single(target.GetVisualDescendants().OfType<InstrumentSurface>());
            var before = Frame(w);
            w.MouseDown(new Point(60, 80), MouseButton.Left);
            w.MouseUp(new Point(60, 80), MouseButton.Left);
            Assert.True(target.IsFocused);
            Assert.False(surface.ShowKeyboardFocus);
            // Mouse focus must not add any painted contour, including a host focus adorner.
            Assert.Equal(before, Frame(w));

            previous.Focus(NavigationMethod.Pointer);
            w.KeyPress(Key.Tab, RawInputModifiers.None, PhysicalKey.Tab, null);
            w.KeyRelease(Key.Tab, RawInputModifiers.None, PhysicalKey.Tab, null);
            Assert.True(target.IsFocused);
            Assert.True(surface.ShowKeyboardFocus);
            Assert.False(before.AsSpan().SequenceEqual(Frame(w)));

            // A pointer press on an already keyboard-focused sample hides the outline again.
            w.MouseDown(new Point(60, 80), MouseButton.Left);
            w.MouseUp(new Point(60, 80), MouseButton.Left);
            Assert.False(surface.ShowKeyboardFocus);
            Assert.Equal(before, Frame(w));
        }
        finally { w.Close(); }
    }

    private static byte[] Frame(Window window)
    {
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        using var bitmap = window.CaptureRenderedFrame();
        Assert.NotNull(bitmap);
        using var stream = new MemoryStream();
        bitmap.Save(stream, PngBitmapEncoderOptions.Default);
        return stream.ToArray();
    }
}
