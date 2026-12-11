using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Visuwhale.Skeuo.Avalonia;
using Xunit;

namespace Visuwhale.Tests;

public class SnapshotTests
{
    [AvaloniaTheory]
    [InlineData("light-normal")]
    [InlineData("dark-on")]
    [InlineData("dark-normal")]
    [InlineData("dark-pressed")]
    [InlineData("dark-keyboard")]
    [InlineData("light-keyboard")]
    [InlineData("dark-knob-keyboard")]
    [InlineData("light-hover")]
    [InlineData("light-disabled")]
    [InlineData("light-sizes")]
    [InlineData("light-pressed")]
    [InlineData("dark-disabled")]
    public void Fixed_Skia_frames(string state)
    {
        var root = FindRoot();
        var b = new MechanicalButton { Width = state.Contains("sizes") ? 72 : 120, Height = state.Contains("sizes") ? 56 : 96 };
        var knob = new RotaryKnob { Width = state.Contains("sizes") ? 192 : 160, Height = state.Contains("sizes") ? 192 : 160, Maximum = 100, Value = state.Contains("on") ? 75 : 25 };
        var lens = new LensIndicator { Width = 90, Height = 90, IsOn = state.Contains("on") };
        var panel = new StackPanel { Orientation = global::Avalonia.Layout.Orientation.Horizontal, Spacing = 30, Margin = new Thickness(24), Children = { b, knob, lens } };
        var w = new Window { Width = 520, Height = 220, Content = panel, Background = Brush.Parse(state.StartsWith("dark") ? "#283b32" : "#d9ddcc"), RequestedThemeVariant = state.StartsWith("dark") ? ThemeVariant.Dark : ThemeVariant.Light };
        try
        {
            w.Show();
            w.UpdateLayout();
            if (state.Contains("disabled"))
                panel.IsEnabled = false;
            if (state.Contains("pressed"))
            {
                w.MouseMove(new Point(65, 85));
                w.MouseDown(new Point(65, 85), MouseButton.Left);
                Assert.True(b.IsPressed);
            }
            if (state.Contains("hover"))
                w.MouseMove(new Point(65, 85));
            if (state.EndsWith("knob-keyboard"))
                knob.Focus(NavigationMethod.Tab);
            else if (state.Contains("keyboard"))
            {
                b.Focus();
                w.KeyPress(Key.Space, RawInputModifiers.None, PhysicalKey.None, null);
                Assert.True(b.IsPressed);
            }
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            using var bitmap = w.CaptureRenderedFrame();
            Assert.NotNull(bitmap);
            var output = Path.Combine(root, "artifacts", "screenshots");
            Directory.CreateDirectory(output);
            var actual = Path.Combine(output, state + ".png");
            bitmap.Save(actual, PngBitmapEncoderOptions.Default);
            var baseline = Path.Combine(root, "tests", "Visuwhale.Skeuo.Avalonia.Tests", "Baselines", state + ".png");
            if (Environment.GetEnvironmentVariable("VISUWHALE_UPDATE_BASELINES") == "1")
            {
                Directory.CreateDirectory(Path.GetDirectoryName(baseline)!);
                File.Copy(actual, baseline, true);
            }
            Assert.True(File.Exists(baseline), "Baseline missing. Explicitly generate and review it.");
            Assert.Equal(File.ReadAllBytes(baseline), File.ReadAllBytes(actual));
        }
        finally { w.Close(); }
    }
    private static string FindRoot()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "Visuwhale.slnx")))
            d = d.Parent;
        return d?.FullName ?? throw new InvalidOperationException("Repository root missing");
    }
}

