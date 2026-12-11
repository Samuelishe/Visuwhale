using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Visuwhale.Skeuo.Avalonia;

namespace PackageConsumer;

public class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime d) d.MainWindow = new ConsumerWindow();
        base.OnFrameworkInitializationCompleted();
    }
}
public partial class ConsumerWindow : Window { public ConsumerWindow() => InitializeComponent(); }
internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        var builder = AppBuilder.Configure<App>();
        if (!args.Contains("--verify")) return builder.UsePlatformDetect().StartWithClassicDesktopLifetime(args);
        builder.UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        var w = new ConsumerWindow();
        try
        {
            w.Show(); w.UpdateLayout(); Dispatcher.UIThread.RunJobs();
            // Compiled AXAML is resolved by ResourceInclude, not exposed as a raw AssetLoader file.
            if (!w.TryFindResource("SkeuoInk", out var ink) || ink is not global::Avalonia.Media.IBrush)
                throw new Exception("Missing material dictionary from installed package");
            var controls = w.GetVisualDescendants().OfType<global::Avalonia.Controls.Primitives.TemplatedControl>().Where(c => c is MechanicalButton or RotaryKnob or LensIndicator or LeverSwitch or RockerSwitch or FaderSlider or LevelMeter or IlluminatedButton or InstrumentNumericUpDown).ToArray();
            if (controls.Length != 9 || controls.Any(c => c.Template == null || !c.GetVisualDescendants().Any())) throw new Exception("Package templates missing");
            var fader = controls.OfType<FaderSlider>().Single();
            if (!fader.GetVisualDescendants().OfType<global::Avalonia.Controls.Primitives.Thumb>().Any()) throw new Exception("Installed fader has no real Thumb");
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            using var frame = w.CaptureRenderedFrame() ?? throw new Exception("No rendered frame");
            var dest = args.SkipWhile(a => a != "--output").Skip(1).FirstOrDefault() ?? "consumer.png";
            frame.Save(dest, PngBitmapEncoderOptions.Default);
            var numeric = controls.OfType<InstrumentNumericUpDown>().Single();
            if (!numeric.GetVisualDescendants().OfType<TextBox>().Any(t => t.Name == "PART_TextBox") || !numeric.GetVisualDescendants().OfType<ButtonSpinner>().Any(s => s.Name == "PART_Spinner")) throw new Exception("Installed numeric editing parts missing");
            Console.WriteLine("PASS: installed package, nine templates, real fader Thumb and numeric parts, material resources, Skia frame: " + dest);
            return 0;
        }
        finally { w.Close(); }
    }
}

