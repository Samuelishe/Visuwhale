using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Visuwhale.Skeuo.Avalonia;
using Xunit;

namespace Visuwhale.Tests;

public class InstrumentInputsSnapshots
{
    [AvaloniaTheory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("small")]
    public void Button_and_numeric_materials_have_stable_rendering(string state)
    {
        var small = state == "small";
        var panel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            VerticalAlignment = VerticalAlignment.Top,
            Spacing = 16,
            Margin = new Thickness(24),
            Children =
            {
                new IlluminatedButton { Width = small ? 56 : 96, Height = small ? 56 : 96 },
                new IlluminatedButton { IsLit = true, Width = small ? 56 : 96, Height = small ? 56 : 96 },
                new IlluminatedButton { IsLit = true, LightColor = Color.Parse("#e3a348"), HousingColor = Color.Parse("#886b53"), Width = small ? 56 : 96, Height = small ? 56 : 96 },
                new IlluminatedButton { IsLit = true, IsEnabled = false, Width = small ? 56 : 96, Height = small ? 56 : 96 },
                new InstrumentNumericUpDown { Value = 12.5m, FormatString = "F2", Increment = .25m, Width = small ? 140 : 220 },
                new InstrumentNumericUpDown { Value = null, PlaceholderText = "—", HousingColor = Color.Parse("#718da2"), KeyColor = Color.Parse("#9bc5d8"), Width = small ? 140 : 220 },
                new InstrumentNumericUpDown { Value = 9, IsReadOnly = true, Width = small ? 140 : 220 },
                new InstrumentNumericUpDown { Value = 9, IsEnabled = false, Width = small ? 140 : 220 }
            }
        };
        var dark = state == "dark";
        var window = new Window { Width = 1500, Height = 150, Content = panel, Background = Brush.Parse(dark ? "#303934" : "#e1e4de"), RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light };
        try
        {
            window.Show(); window.UpdateLayout(); Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Visuwhale.slnx")))
                directory = directory.Parent;
            var root = directory?.FullName ?? throw new InvalidOperationException("Repository root missing");
            var output = Path.Combine(root, "artifacts", "screenshots", "slice-006");
            Directory.CreateDirectory(output);
            var actual = Path.Combine(output, "inputs-" + state + ".png");
            frame.Save(actual, PngBitmapEncoderOptions.Default);
            var baseline = Path.Combine(root, "tests", "Visuwhale.Skeuo.Avalonia.Tests", "Baselines", "inputs-" + state + ".png");
            if (Environment.GetEnvironmentVariable("VISUWHALE_UPDATE_BASELINES") == "1")
                File.Copy(actual, baseline, true);
            Assert.True(File.Exists(baseline), "Baseline must be explicitly generated and reviewed");
            Assert.Equal(File.ReadAllBytes(baseline), File.ReadAllBytes(actual));
        }
        finally { window.Close(); }
    }
}
