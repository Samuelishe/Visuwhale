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
            new("Button / Disabled", DisabledButton, 104, .78),
            new("Knob / Value", MainKnob, 156),
            new("Knob / Read only", ReadOnlyKnob, 120),
            new("Knob / Disabled", DisabledKnob, 156),
            new("Lens / Signal", MainLens, 80),
            new("Lens / On", WarmLens, 80),
            new("Lens / Off", OffLens, 80)
        ]);
        DataContext = Editor;
        DarkMode.IsCheckedChanged += (_, _) => RequestedThemeVariant = DarkMode.IsChecked == true ? ThemeVariant.Dark : ThemeVariant.Light;
        Navigation.SelectionChanged += (_, _) =>
        {
            ButtonsCard.IsVisible = Navigation.SelectedIndex is 0 or 1;
            KnobsCard.IsVisible = Navigation.SelectedIndex is 0 or 2;
            LensesCard.IsVisible = Navigation.SelectedIndex is 0 or 3;
            if (Navigation.SelectedIndex > 0)
                Editor.Selected = Editor.Samples[(Navigation.SelectedIndex - 1) * 3];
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
