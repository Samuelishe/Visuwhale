using System.ComponentModel;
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
using Avalonia.Styling;
using Avalonia.VisualTree;
using Visuwhale.Skeuo.Avalonia;
using Visuwhale.Skeuo.Avalonia.Drawing;
using Xunit;

namespace Visuwhale.Tests;

public class NextControlsTests
{
    [AvaloniaFact]
    public void Small_rocker_accepts_only_the_raised_half()
    {
        var rocker = new RockerSwitch { Width = 72, Height = 96 };
        var w = Show(rocker);
        try
        {
            w.MouseDown(new Point(36, 72), MouseButton.Left);
            w.MouseUp(new Point(36, 72), MouseButton.Left);
            Assert.False(rocker.IsChecked);
            w.MouseDown(new Point(36, 24), MouseButton.Left);
            w.MouseUp(new Point(36, 24), MouseButton.Left);
            Assert.True(rocker.IsChecked);
            w.MouseDown(new Point(36, 24), MouseButton.Left);
            w.MouseUp(new Point(36, 24), MouseButton.Left);
            Assert.True(rocker.IsChecked);
            w.MouseDown(new Point(36, 72), MouseButton.Left);
            w.MouseUp(new Point(36, 72), MouseButton.Left);
            Assert.False(rocker.IsChecked);
        }
        finally { w.Close(); }
    }

    [AvaloniaFact]
    public void Rocker_uses_toggle_binding_command_keyboard_and_cancels_capture_loss()
    {
        var model = new Model();
        var command = new Counter();
        var rocker = new RockerSwitch { DataContext = model, Command = command };
        rocker.Bind(ToggleButton.IsCheckedProperty, new Binding(nameof(Model.Checked)));
        var w = Show(rocker);
        try
        {
            var point = new Point(56, 35);
            w.MouseDown(point, MouseButton.Left);
            Assert.True(rocker.IsPressed);
            Assert.False(model.Checked);
            w.MouseUp(point, MouseButton.Left);
            Assert.True(model.Checked);
            Assert.Equal(1, command.Count);
            rocker.Focus();
            PressKey(w, Key.Space);
            Assert.False(model.Checked);
            Assert.Equal(2, command.Count);
            // The recessed half is physically inaccessible and cannot issue Click.
            w.MouseDown(new Point(56, 115), MouseButton.Left);
            Assert.False(rocker.IsPressed);
            w.MouseUp(new Point(56, 115), MouseButton.Left);
            Assert.False(model.Checked);
            Assert.Equal(2, command.Count);
            w.MouseDown(new Point(56, 35), MouseButton.Left);
            w.MouseUp(new Point(56, 35), MouseButton.Left);
            Assert.True(model.Checked);
            Assert.Equal(3, command.Count);
            w.MouseDown(new Point(56, 35), MouseButton.Left);
            Assert.False(rocker.IsPressed);
            w.MouseUp(new Point(56, 35), MouseButton.Left);
            Assert.True(model.Checked);
            Assert.Equal(3, command.Count);
            w.MouseDown(new Point(56, 115), MouseButton.Left);
            w.MouseUp(new Point(56, 115), MouseButton.Left);
            Assert.False(model.Checked);
            Assert.Equal(4, command.Count);
            w.MouseDown(point, MouseButton.Left);
            w.MouseMove(new Point(56, 115), RawInputModifiers.LeftMouseButton);
            w.MouseUp(new Point(56, 115), MouseButton.Left);
            Assert.False(model.Checked);
            Assert.Equal(4, command.Count);
            var peer = ControlAutomationPeer.CreatePeerForElement(rocker)!;
            Assert.NotNull(peer.GetProvider<IToggleProvider>());
            IPointer? pointer = null;
            rocker.AddHandler(InputElement.PointerPressedEvent, (_, e) => pointer = e.Pointer, global::Avalonia.Interactivity.RoutingStrategies.Tunnel);
            w.MouseDown(point, MouseButton.Left);
            Assert.NotNull(pointer);
            pointer.Capture(w);
            w.MouseUp(point, MouseButton.Left);
            Assert.False(model.Checked);
            Assert.Equal(4, command.Count);
            w.MouseDown(point, MouseButton.Left);
            rocker.IsEnabled = false;
            w.MouseUp(point, MouseButton.Left);
            Assert.False(model.Checked);
            Assert.Equal(4, command.Count);
        }
        finally { w.Close(); }
    }

    [AvaloniaFact]
    public void Meter_bounds_binding_passive_automation_and_external_peak()
    {
        var model = new Model { Level = 20 };
        var meter = new LevelMeter { DataContext = model, Minimum = -20, Maximum = 80 };
        meter.Bind(LevelMeter.ValueProperty, new Binding(nameof(Model.Level)));
        var w = Show(meter);
        try
        {
            Assert.Equal(20, meter.Value);
            model.Level = 90;
            Assert.Equal(80, meter.Value);
            meter.Minimum = 80;
            meter.Maximum = 80;
            Assert.Equal(80, meter.Value);
            Assert.ThrowsAny<Exception>(() => meter.Value = double.NaN);
            meter.PeakValue = 200;
            Assert.Equal(200, meter.PeakValue);
            var peer = ControlAutomationPeer.CreatePeerForElement(meter)!;
            Assert.Null(peer.GetProvider<IRangeValueProvider>());
            Assert.Null(peer.GetProvider<IInvokeProvider>());
            Assert.False(meter.IsHitTestVisible);
            Assert.Single(meter.GetVisualDescendants().OfType<LevelMeterSurface>());
        }
        finally { w.Close(); }
    }

    [AvaloniaFact]
    public void Bound_materials_update_only_their_instances_without_changing_values()
    {
        var model = new Model();
        var rocker = new RockerSwitch { DataContext = model };
        var fader = new FaderSlider { DataContext = model, Maximum = 100, Value = 35 };
        rocker.Bind(RockerSwitch.KeyColorProperty, new Binding(nameof(Model.Color)));
        fader.Bind(FaderSlider.CapColorProperty, new Binding(nameof(Model.Color)));
        var other = new FaderSlider { Orientation = global::Avalonia.Layout.Orientation.Horizontal, Maximum = 100, Value = 60 };
        var w = Show(new StackPanel { Children = { rocker, fader, other } });
        try
        {
            model.Color = Color.Parse("#ca9271");
            Assert.Equal(model.Color, rocker.KeyColor);
            Assert.Equal(model.Color, fader.CapColor);
            Assert.Null(other.CapColor);
            Assert.Equal(35, fader.Value);
            Assert.Equal(60, other.Value);
            Assert.Single(fader.GetVisualDescendants().OfType<FaderCap>());
            Assert.Single(other.GetVisualDescendants().OfType<FaderChannel>());
        }
        finally { w.Close(); }
    }

    private static Window Show(Control content)
    {
        content.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;
        content.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;
        var w = new Window { Width = 480, Height = 650, Content = content };
        w.Show();
        w.UpdateLayout();
        return w;
    }
    private static void PressKey(Window w, Key key)
    {
        w.KeyPress(key, RawInputModifiers.None, PhysicalKey.None, null);
        w.KeyRelease(key, RawInputModifiers.None, PhysicalKey.None, null);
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
        private bool? _checked = false;
        private double _level;
        private Color? _color;
        public bool? Checked { get => _checked; set { _checked = value; PropertyChanged?.Invoke(this, new(nameof(Checked))); } }
        public double Level { get => _level; set { _level = value; PropertyChanged?.Invoke(this, new(nameof(Level))); } }
        public Color? Color { get => _color; set { _color = value; PropertyChanged?.Invoke(this, new(nameof(Color))); } }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
