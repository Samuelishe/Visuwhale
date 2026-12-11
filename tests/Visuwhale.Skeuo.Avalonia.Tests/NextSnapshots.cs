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

public class NextSnapshots
{
    [AvaloniaTheory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("dark-small")]
    public void Rocker_meter_and_material_fader_scenes(string state)
    {
        var small = state.Contains("small");
        var rocker = new RockerSwitch { Width = small ? 72 : 112, Height = small ? 96 : 148 };
        var panel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 16,
            Margin = new Thickness(24),
            Children = {
                rocker,
                new RockerSwitch { IsChecked = true, Width = small ? 72 : 112, Height = small ? 96 : 148 },
                new RockerSwitch { IsChecked = true, HousingColor = Color.Parse("#687f97"), KeyColor = Color.Parse("#8cb9d6") },
                new RockerSwitch { HousingColor = Color.Parse("#806b58"), KeyColor = Color.Parse("#d1a47b") },
                new LevelMeter { Width = small ? 140 : 270, Height = small ? 54 : 76, Value = 0 },
                new LevelMeter { Value = 68, PeakValue = 80, HousingColor = Color.Parse("#647c91"), LowColor = Color.Parse("#5fcbdc"), MidColor = Color.Parse("#a1afe6"), HighColor = Color.Parse("#d48ece") },
                new FaderSlider { Height = small ? 180 : 260, Maximum = 100, Value = 40, HousingColor = Color.Parse("#718ba3"), CapColor = Color.Parse("#9bc5d8") },
                new FaderSlider { Orientation = Orientation.Horizontal, Width = small ? 180 : 260, Maximum = 100, Value = 60, HousingColor = Color.Parse("#907960"), CapColor = Color.Parse("#d1a47b") }
            }
        };
        var dark = state.StartsWith("dark");
        var w = new Window { Width = 1800, Height = 390, Content = panel, Background = Brush.Parse(dark ? "#303934" : "#e1e4de"), RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light };
        try
        {
            w.Show();
            w.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            using var frame = w.CaptureRenderedFrame();
            Assert.NotNull(frame);
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Visuwhale.slnx")))
                directory = directory.Parent;
            var root = directory?.FullName ?? throw new InvalidOperationException("Repository root missing");
            var output = Path.Combine(root, "artifacts", "screenshots", "slice-005");
            Directory.CreateDirectory(output);
            var actual = Path.Combine(output, "next-" + state + ".png");
            frame.Save(actual, PngBitmapEncoderOptions.Default);
            var baseline = Path.Combine(root, "tests", "Visuwhale.Skeuo.Avalonia.Tests", "Baselines", "next-" + state + ".png");
            if (Environment.GetEnvironmentVariable("VISUWHALE_UPDATE_BASELINES") == "1")
                File.Copy(actual, baseline, true);
            Assert.True(File.Exists(baseline), "Baseline must be explicitly generated and reviewed");
            Assert.Equal(File.ReadAllBytes(baseline), File.ReadAllBytes(actual));
        }
        finally { w.Close(); }
    }
}
