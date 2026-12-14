using System.ComponentModel;
using System.Globalization;
using System.Windows.Input;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Visuwhale.Skeuo.Avalonia;
using Visuwhale.Skeuo.Avalonia.Drawing;
using Xunit;

namespace Visuwhale.Tests;

public class InstrumentInputsTests
{
    [AvaloniaFact]
    public void Illuminated_button_retains_button_input_and_independent_lamp()
    {
        var model = new Model();
        var command = new Counter();
        var button = new IlluminatedButton { DataContext = model, Command = command };
        button.Bind(IlluminatedButton.IsLitProperty, new Binding(nameof(Model.Lit)));
        var window = Show(button);
        try
        {
            window.MouseDown(new Point(48, 48), MouseButton.Left);
            Assert.True(button.IsPressed);
            Assert.False(button.IsLit);
            window.MouseUp(new Point(48, 48), MouseButton.Left);
            Assert.Equal(1, command.Count);
            Assert.False(model.Lit);
            model.Lit = true;
            Assert.True(button.IsLit);
            button.Focus();
            window.KeyPress(Key.Space, RawInputModifiers.None, PhysicalKey.None, null);
            window.KeyRelease(Key.Space, RawInputModifiers.None, PhysicalKey.None, null);
            Assert.Equal(2, command.Count);
            Assert.True(model.Lit);
            Assert.NotNull(ControlAutomationPeer.CreatePeerForElement(button)!.GetProvider<IInvokeProvider>());
            button.IsEnabled = false;
            Assert.True(button.IsLit);
            window.MouseDown(new Point(48, 48), MouseButton.Left);
            window.MouseUp(new Point(48, 48), MouseButton.Left);
            Assert.Equal(2, command.Count);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Numeric_uses_real_editing_parts_and_spinner_with_bound_nullable_value()
    {
        var model = new Model { Number = 1.25m };
        var numeric = new InstrumentNumericUpDown
        {
            DataContext = model, Width = 220, Height = 58, Minimum = -2, Maximum = 2,
            Increment = .25m, FormatString = "F2", NumberFormat = CultureInfo.GetCultureInfo("ru-RU").NumberFormat
        };
        numeric.Bind(NumericUpDown.ValueProperty, new Binding(nameof(Model.Number)));
        var blur = new Button { Width = 30, Height = 30 };
        var window = Show(new StackPanel { Children = { numeric, blur } });
        try
        {
            var text = Assert.Single(numeric.GetVisualDescendants().OfType<TextBox>());
            Assert.Equal("PART_TextBox", text.Name);
            var spinner = Assert.Single(numeric.GetVisualDescendants().OfType<ButtonSpinner>());
            Assert.Equal("PART_Spinner", spinner.Name);
            Assert.Single(spinner.GetVisualDescendants().OfType<RepeatButton>(), x => x.Name == "PART_IncreaseButton");
            Assert.Single(spinner.GetVisualDescendants().OfType<RepeatButton>(), x => x.Name == "PART_DecreaseButton");
            Assert.Contains(',', text.Text!);
            text.Text = "1,50";
            Assert.Equal(1.50m, model.Number);
            text.Focus();
            text.Text = "invalid";
            Assert.Equal(1.50m, model.Number);
            Assert.Equal("invalid", text.Text);
            blur.Focus();
            Assert.Equal(1.50m, model.Number);
            Assert.NotEqual("invalid", text.Text);
            text.Text = string.Empty;
            Assert.Null(model.Number);
            var up = spinner.GetVisualDescendants().OfType<RepeatButton>().Single(x => x.Name == "PART_IncreaseButton");
            var point = up.TranslatePoint(new Point(up.Bounds.Width / 2, up.Bounds.Height / 2), window)!.Value;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Assert.Equal(-2m, model.Number);
            numeric.Value = 2;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Assert.Equal(2m, model.Number);
            numeric.IsReadOnly = true;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Assert.Equal(2m, model.Number);
            Assert.NotNull(ControlAutomationPeer.CreatePeerForElement(numeric)!.GetProvider<IRangeValueProvider>());
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Bound_finishes_are_per_instance_and_meter_name_is_read_on_demand()
    {
        var model = new Model();
        var button = new IlluminatedButton { DataContext = model };
        button.Bind(IlluminatedButton.HousingColorProperty, new Binding(nameof(Model.Color)));
        var otherButton = new IlluminatedButton();
        var numeric = new InstrumentNumericUpDown { DataContext = model, Value = 3 };
        numeric.Bind(InstrumentNumericUpDown.KeyColorProperty, new Binding(nameof(Model.Color)));
        var otherNumeric = new InstrumentNumericUpDown { Value = 4 };
        var meter = new LevelMeter { Value = 20 };
        var window = Show(new StackPanel { Children = { button, otherButton, numeric, otherNumeric, meter } });
        try
        {
            model.Color = Color.Parse("#bc7658");
            Assert.Equal(model.Color, button.HousingColor);
            Assert.Equal(model.Color, numeric.KeyColor);
            Assert.Null(otherButton.HousingColor);
            Assert.Null(otherNumeric.KeyColor);
            Assert.Equal(3, numeric.Value);
            Assert.Equal(4, otherNumeric.Value);
            Assert.Single(button.GetVisualDescendants().OfType<IlluminatedSurface>());
            Assert.Single(numeric.GetVisualDescendants().OfType<NumericHousingSurface>());
            var peer = ControlAutomationPeer.CreatePeerForElement(meter)!;
            var before = peer.GetName();
            meter.Value = 73;
            Assert.NotEqual(before, peer.GetName());
            Assert.Contains("73", peer.GetName());
            Assert.Null(peer.GetProvider<IInvokeProvider>());
        }
        finally { window.Close(); }
    }

    private static Window Show(Control content)
    {
        content.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;
        content.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;
        var window = new Window { Width = 480, Height = 650, Content = content };
        window.Show();
        window.UpdateLayout();
        return window;
    }

    private sealed class Counter : ICommand
    {
        public int Count { get; private set; }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => Count++;
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }

    private sealed class Model : INotifyPropertyChanged
    {
        private bool _lit;
        private decimal? _number;
        private Color? _color;
        public bool Lit { get => _lit; set { _lit = value; PropertyChanged?.Invoke(this, new(nameof(Lit))); } }
        public decimal? Number { get => _number; set { _number = value; PropertyChanged?.Invoke(this, new(nameof(Number))); } }
        public Color? Color { get => _color; set { _color = value; PropertyChanged?.Invoke(this, new(nameof(Color))); } }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
