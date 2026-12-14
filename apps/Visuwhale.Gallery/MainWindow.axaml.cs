using System.Reflection;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;

namespace Visuwhale.Gallery;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _meterTimer = new() { Interval = TimeSpan.FromMilliseconds(70) };
    private double _meterPhase;
    public MainWindow()
    {
        InitializeComponent();
        VersionLabel.Text = typeof(App).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        var count = 0;
        ActionButton.Command = new ActionCommand(() => CommandCount.Text = $"Commands · {++count}");
        Editor = new SampleEditor([
            new("Button / Normal", ActionButton, 104, .78),
            new("Button / Content", ContentButton, 136, .78),
            new("Button / Blue", BlueButton, 104, .78),
            new("Button / Copper", CopperButton, 104, .78),
            new("Button / Disabled", DisabledButton, 104, .78),
            new("Knob / Value", MainKnob, 156, category: "Knobs"),
            new("Knob / Read only", ReadOnlyKnob, 120, category: "Knobs"),
            new("Knob / Blue", BlueKnob, 120, category: "Knobs"),
            new("Knob / Copper", CopperKnob, 120, category: "Knobs"),
            new("Knob / Disabled", DisabledKnob, 156, category: "Knobs"),
            new("Lens / Signal", MainLens, 80, category: "Indicators"),
            new("Lens / On", WarmLens, 80, category: "Indicators"),
            new("Lens / Off", OffLens, 80, category: "Indicators"),
            new("Lever / Three state", MainLever, 100, 1.5, maximum: 144, category: "Levers"),
            new("Lever / On", OnLever, 100, 1.5, maximum: 144, category: "Levers"),
            new("Lever / Neutral", NeutralLever, 100, 1.5, maximum: 144, category: "Levers"),
            new("Lever / Steel", SteelLever, 100, 1.5, maximum: 144, category: "Levers"),
            new("Lever / Brass", BrassLever, 100, 1.5, maximum: 144, category: "Levers"),
            new("Lever / Graphite", GraphiteLever, 100, 1.5, maximum: 144, category: "Levers"),
            new("Lever / Small", SmallLever, 72, 1.5, maximum: 144, category: "Levers"),
            new("Lever / Large", LargeLever, 144, 1.5, maximum: 144, category: "Levers"),
            new("Lever / Disabled", DisabledLever, 100, 1.5, maximum: 144, category: "Levers"),
            new("Rocker / Off", RockersCard.Off, 112, 1.32, maximum: 160, category: "Rockers"),
            new("Rocker / Press", RockersCard.Main, 112, 1.32, maximum: 160, category: "Rockers"),
            new("Rocker / On", RockersCard.On, 112, 1.32, maximum: 160, category: "Rockers"),
            new("Rocker / Blue", RockersCard.Blue, 112, 1.32, maximum: 160, category: "Rockers"),
            new("Rocker / Copper", RockersCard.Copper, 112, 1.32, maximum: 160, category: "Rockers"),
            new("Rocker / Small", RockersCard.Small, 72, 1.32, maximum: 160, category: "Rockers"),
            new("Rocker / Small press", RockersCard.SmallPressed, 72, 1.32, maximum: 160, category: "Rockers"),
            new("Rocker / Small on", RockersCard.SmallOn, 72, 1.32, maximum: 160, category: "Rockers"),
            new("Rocker / Disabled", RockersCard.Disabled, 112, 1.32, maximum: 160, category: "Rockers"),
            new("Fader / Vertical", FadersCard.Main, 260, minimum: 180, maximum: 380, fixedCrossSize: 92, sizeIsHeight: true, category: "Faders"),
            new("Fader / Horizontal", FadersCard.Horizontal, 260, minimum: 180, maximum: 380, fixedCrossSize: 92, category: "Faders"),
            new("Fader / Blue V", FadersCard.BlueVertical, 260, minimum: 180, maximum: 380, fixedCrossSize: 92, sizeIsHeight: true, category: "Faders"),
            new("Fader / Blue H", FadersCard.BlueHorizontal, 260, minimum: 180, maximum: 380, fixedCrossSize: 92, category: "Faders"),
            new("Fader / Copper H", FadersCard.Copper, 260, minimum: 180, maximum: 380, fixedCrossSize: 92, category: "Faders"),
            new("Fader / Disabled", FadersCard.Disabled, 220, minimum: 180, maximum: 380, fixedCrossSize: 92, sizeIsHeight: true, category: "Faders"),
            new("Meter / Manual", MetersCard.Manual, 270, .28, minimum: 140, maximum: 380, category: "Meters"),
            new("Meter / Live", MetersCard.Live, 270, .28, minimum: 140, maximum: 380, category: "Meters"),
            new("Meter / Blue", MetersCard.Blue, 270, .28, minimum: 140, maximum: 380, category: "Meters"),
            new("Meter / Warm", MetersCard.Warm, 270, .28, minimum: 140, maximum: 380, category: "Meters"),
            new("Meter / Small", MetersCard.Small, 140, .39, minimum: 140, maximum: 380, category: "Meters"),
            new("Meter / Disabled", MetersCard.Disabled, 270, .28, minimum: 140, maximum: 380, category: "Meters"),
            new("Illuminated / Off", IlluminatedCard.Off, 96, category: "Illuminated"),
            new("Illuminated / Live", IlluminatedCard.Main, 96, category: "Illuminated"),
            new("Illuminated / Amber", IlluminatedCard.Amber, 96, category: "Illuminated"),
            new("Illuminated / Blue", IlluminatedCard.Blue, 96, category: "Illuminated"),
            new("Illuminated / Small", IlluminatedCard.Small, 56, minimum: 48, category: "Illuminated"),
            new("Illuminated / Large", IlluminatedCard.Large, 128, category: "Illuminated"),
            new("Illuminated / Disabled", IlluminatedCard.Disabled, 96, category: "Illuminated"),
            new("Illuminated / Disabled off", IlluminatedCard.DisabledUnlit, 96, category: "Illuminated"),
            new("Numeric / Editable", NumericCard.Main, 220, minimum: 130, maximum: 320, fixedCrossSize: 58, category: "Numeric"),
            new("Numeric / Integer", NumericCard.Integer, 200, minimum: 130, maximum: 320, fixedCrossSize: 58, category: "Numeric"),
            new("Numeric / Fraction", NumericCard.Fraction, 200, minimum: 130, maximum: 320, fixedCrossSize: 58, category: "Numeric"),
            new("Numeric / Maximum", NumericCard.Maximum, 170, minimum: 130, maximum: 320, fixedCrossSize: 58, category: "Numeric"),
            new("Numeric / Null", NumericCard.Empty, 170, minimum: 130, maximum: 320, fixedCrossSize: 58, category: "Numeric"),
            new("Numeric / Blue", NumericCard.Blue, 200, minimum: 130, maximum: 320, fixedCrossSize: 58, category: "Numeric"),
            new("Numeric / Read only", NumericCard.ReadOnly, 180, minimum: 130, maximum: 320, fixedCrossSize: 58, category: "Numeric"),
            new("Numeric / Disabled", NumericCard.Disabled, 180, minimum: 130, maximum: 320, fixedCrossSize: 58, category: "Numeric")
        ]);
        DataContext = Editor;
        WarmButtonFinish.IsCheckedChanged += (_, _) =>
            Editor.LiveButtonColor = WarmButtonFinish.IsChecked == true ? Color.Parse("#c38e69") : null;
        WarmKnobFinish.IsCheckedChanged += (_, _) =>
            Editor.LiveKnobColor = WarmKnobFinish.IsChecked == true ? Color.Parse("#bc8862") : null;
        WarmLeverFinish.IsCheckedChanged += (_, _) =>
        {
            var warm = WarmLeverFinish.IsChecked == true;
            Editor.LiveHousingColor = Color.Parse(warm ? "#a89672" : "#aab6a6");
            Editor.LiveMetalColor = Color.Parse(warm ? "#d0aa65" : "#babca8");
        };
        RockersCard.WarmFinish.IsCheckedChanged += (_, _) =>
        {
            var warm = RockersCard.WarmFinish.IsChecked == true;
            Editor.LiveRockerHousingColor = warm ? Color.Parse("#806b58") : null;
            Editor.LiveRockerKeyColor = warm ? Color.Parse("#d1a47b") : null;
        };
        FadersCard.WarmFinish.IsCheckedChanged += (_, _) =>
        {
            var warm = FadersCard.WarmFinish.IsChecked == true;
            Editor.LiveFaderHousingColor = warm ? Color.Parse("#907960") : null;
            Editor.LiveFaderCapColor = warm ? Color.Parse("#d1a47b") : null;
        };
        var illuminatedClicks = 0;
        IlluminatedCard.Main.Click += (_, _) => IlluminatedCard.Count.Text = $"Click · {++illuminatedClicks}";
        IlluminatedCard.Warm.IsCheckedChanged += (_, _) =>
            Editor.LiveIlluminatedHousingColor = IlluminatedCard.Warm.IsChecked == true ? Color.Parse("#a48c6d") : null;
        NumericCard.Warm.IsCheckedChanged += (_, _) =>
        {
            var warm = NumericCard.Warm.IsChecked == true;
            Editor.LiveNumericHousingColor = warm ? Color.Parse("#9d866c") : null;
            Editor.LiveNumericKeyColor = warm ? Color.Parse("#d2b28b") : null;
        };
        _meterTimer.Tick += (_, _) =>
        {
            _meterPhase += .14;
            var level = 50 + 34 * Math.Sin(_meterPhase) + 12 * Math.Sin(_meterPhase * 2.7);
            MetersCard.Live.Value = Math.Clamp(level, 0, 100);
            MetersCard.Live.PeakValue = Math.Clamp(MetersCard.Live.Value + 9, 0, 100);
        };
        MetersCard.Run.IsCheckedChanged += (_, _) => UpdateMeterTimer();
        Opened += (_, _) => UpdateMeterTimer();
        Closed += (_, _) => _meterTimer.Stop();
        DarkMode.IsCheckedChanged += (_, _) => RequestedThemeVariant = DarkMode.IsChecked == true ? ThemeVariant.Dark : ThemeVariant.Light;
        Navigation.SelectionChanged += (_, _) =>
        {
            ButtonsCard.IsVisible = Navigation.SelectedIndex is 0 or 1;
            KnobsCard.IsVisible = Navigation.SelectedIndex is 0 or 2;
            LensesCard.IsVisible = Navigation.SelectedIndex is 0 or 3;
            LeversCard.IsVisible = Navigation.SelectedIndex is 0 or 4;
            RockersCard.IsVisible = Navigation.SelectedIndex is 0 or 5;
            FadersCard.IsVisible = Navigation.SelectedIndex is 0 or 6;
            MetersCard.IsVisible = Navigation.SelectedIndex is 0 or 7;
            IlluminatedCard.IsVisible = Navigation.SelectedIndex is 0 or 8;
            NumericCard.IsVisible = Navigation.SelectedIndex is 0 or 9;
            UpdateMeterTimer();
            if (Navigation.SelectedIndex > 0)
                Editor.Selected = Editor.Samples.First(s => s.Category == (Navigation.SelectedItem as ListBoxItem)?.Content?.ToString());
        };
        ViewScale.ValueChanged += (_, _) => SampleTransform.LayoutTransform = new ScaleTransform(ViewScale.Value, ViewScale.Value);
    }
    private void UpdateMeterTimer()
    {
        if (IsVisible && MetersCard.IsVisible && MetersCard.Run.IsChecked == true)
            _meterTimer.Start();
        else
            _meterTimer.Stop();
    }
    public SampleEditor Editor
    {
        get;
    }
    private sealed class ActionCommand(Action execute) : ICommand
    {
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => execute();
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
