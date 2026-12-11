using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Visuwhale.Skeuo.Avalonia;
using Xunit;

namespace Visuwhale.Tests;

public class MechanicalSnapshots
{
    [AvaloniaTheory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("light-pressed")]
    [InlineData("dark-focus")]
    [InlineData("light-sizes")]
    [InlineData("dark-sizes")]
    public void Lever_and_fader_fixed_Skia_scenes(string state)
    {
        var sizes = state.Contains("sizes");
        var off = new LeverSwitch { Width = sizes ? 72 : 100, Height = sizes ? 108 : 150 };
        var panel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 18,
            Margin = new Thickness(24),
            Children = {
                off,
                new LeverSwitch { IsChecked=true, Width=sizes?144:80, Height=sizes?216:120 },
                new LeverSwitch { IsChecked=null, IsThreeState=true },
                new LeverSwitch { IsChecked=true, IsEnabled=false, Width=80, Height=120 },
                new FaderSlider { Maximum=100,Value=25,Height=sizes?380:260 },
                new FaderSlider { Orientation=Orientation.Horizontal,Maximum=100,Value=75,IsDirectionReversed=true,Width=sizes?380:260 },
                new FaderSlider { Maximum=100,Value=50,IsEnabled=false,Height=180 }
            }
        };
        var dark = state.StartsWith("dark");
        var w = new Window { Width = 1120, Height = 460, Content = panel, Background = Brush.Parse(dark ? "#303934" : "#e1e4de"), RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light };
        try
        {
            w.Show();
            w.UpdateLayout();
            if (state.Contains("pressed"))
            {
                var point = off.TranslatePoint(new Point(50, 75), w)!.Value;
                w.MouseMove(point);
                w.MouseDown(point, MouseButton.Left);
                Assert.True(off.IsPressed);
            }
            if (state.Contains("focus"))
                panel.Children.OfType<FaderSlider>().First().Focus(NavigationMethod.Tab);
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            using var frame = w.CaptureRenderedFrame();
            Assert.NotNull(frame);
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Visuwhale.slnx")))
                directory = directory.Parent;
            var root = directory?.FullName ?? throw new InvalidOperationException("Repository root missing");
            var output = Path.Combine(root, "artifacts", "screenshots", "slice-004");
            Directory.CreateDirectory(output);
            var actual = Path.Combine(output, "mechanical-" + state + ".png");
            frame.Save(actual, PngBitmapEncoderOptions.Default);
            var baseline = Path.Combine(root, "tests", "Visuwhale.Skeuo.Avalonia.Tests", "Baselines", "mechanical-" + state + ".png");
            if (Environment.GetEnvironmentVariable("VISUWHALE_UPDATE_BASELINES") == "1")
                File.Copy(actual, baseline, true);
            Assert.True(File.Exists(baseline), "Baseline must be explicitly generated and visually reviewed");
            Assert.Equal(File.ReadAllBytes(baseline), File.ReadAllBytes(actual));
        }
        finally { w.Close(); }
    }
}
