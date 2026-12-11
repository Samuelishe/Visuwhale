using System.Reflection;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace Visuwhale.Gallery;

public partial class MainWindow : Window
{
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
            new("Fader / Vertical", MainFader, 260, minimum: 180, maximum: 380, fixedCrossSize: 92, sizeIsHeight: true, category: "Faders"),
            new("Fader / Horizontal", HorizontalFader, 260, minimum: 180, maximum: 380, fixedCrossSize: 92, category: "Faders"),
            new("Fader / Disabled", DisabledFader, 220, minimum: 180, maximum: 380, fixedCrossSize: 92, sizeIsHeight: true, category: "Faders")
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
        DarkMode.IsCheckedChanged += (_, _) => RequestedThemeVariant = DarkMode.IsChecked == true ? ThemeVariant.Dark : ThemeVariant.Light;
        Navigation.SelectionChanged += (_, _) =>
        {
            ButtonsCard.IsVisible = Navigation.SelectedIndex is 0 or 1;
            KnobsCard.IsVisible = Navigation.SelectedIndex is 0 or 2;
            LensesCard.IsVisible = Navigation.SelectedIndex is 0 or 3;
            LeversCard.IsVisible = Navigation.SelectedIndex is 0 or 4;
            FadersCard.IsVisible = Navigation.SelectedIndex is 0 or 5;
            if (Navigation.SelectedIndex > 0)
                Editor.Selected = Editor.Samples.First(s => s.Category == (Navigation.SelectedItem as ListBoxItem)?.Content?.ToString());
        };
        ViewScale.ValueChanged += (_, _) => SampleTransform.LayoutTransform = new ScaleTransform(ViewScale.Value, ViewScale.Value);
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
