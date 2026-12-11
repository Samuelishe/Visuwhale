using System.ComponentModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Visuwhale.Skeuo.Avalonia;
using Xunit;

[assembly: AvaloniaTestApplication(typeof(Visuwhale.Tests.TestApp))]
namespace Visuwhale.Tests;

public class TestApp : Application
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<TestApp>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        Resources.MergedDictionaries.Add(new ResourceInclude(new Uri("avares://Visuwhale.Skeuo.Avalonia/Themes/Skeuo.axaml")) { Source = new Uri("avares://Visuwhale.Skeuo.Avalonia/Themes/Skeuo.axaml") });
    }
}
public class BehaviorTests
{
    [AvaloniaFact]
    public void Bound_button_and_knob_materials_change_rendered_pixels_independently()
    {
        var model = new MaterialModel();
        var button = new MechanicalButton { DataContext = model };
        var knob = new RotaryKnob { DataContext = model };
        button.Bind(MechanicalButton.MaterialColorProperty, new Binding(nameof(MaterialModel.Button)));
        knob.Bind(RotaryKnob.MaterialColorProperty, new Binding(nameof(MaterialModel.Knob)));
        var w = Show(new StackPanel { Orientation = global::Avalonia.Layout.Orientation.Horizontal, Children = { button, knob } });
        try
        {
            byte[] Frame()
            {
                Dispatcher.UIThread.RunJobs();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                using var bitmap = w.CaptureRenderedFrame()!;
                using var stream = new MemoryStream();
                bitmap.Save(stream, PngBitmapEncoderOptions.Default);
                return stream.ToArray();
            }
            var original = Frame();
            model.Button = Color.Parse("#c38e69");
            var buttonChanged = Frame();
            model.Knob = Color.Parse("#789bb8");
            var knobChanged = Frame();
            Assert.NotEqual(original, buttonChanged);
            Assert.NotEqual(buttonChanged, knobChanged);
            Assert.Equal(model.Button, button.MaterialColor);
            Assert.Equal(model.Knob, knob.MaterialColor);
        }
        finally { w.Close(); }
    }

    [AvaloniaFact]
    public void Button_pointer_cancel_and_capture_loss_restore_unpressed_state_without_command()
    {
        var command = new Counter();
        var b = new MechanicalButton { Command = command, HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left, VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top };
        var host = new Panel { Children = { b } };
        var w = Show(host);
        IPointer? pointer = null;
        b.AddHandler(InputElement.PointerPressedEvent, (_, e) => pointer = e.Pointer, global::Avalonia.Interactivity.RoutingStrategies.Tunnel);
        try
        {
            w.MouseDown(new Point(40, 30), MouseButton.Left);
            Assert.True(b.IsPressed);
            w.MouseMove(new Point(220, 180), RawInputModifiers.LeftMouseButton);
            w.MouseUp(new Point(220, 180), MouseButton.Left);
            Assert.False(b.IsPressed);
            Assert.Equal(0, command.Count);
            w.MouseDown(new Point(40, 30), MouseButton.Left);
            Assert.True(b.IsPressed);
            Assert.NotNull(pointer);
            pointer.Capture(host);
            Assert.False(b.IsPressed);
            w.MouseUp(new Point(220, 180), MouseButton.Left);
            Assert.Equal(0, command.Count);
            b.Focus();
            w.KeyPress(Key.Space, RawInputModifiers.None, PhysicalKey.None, null);
            Assert.True(b.IsPressed);
            w.KeyRelease(Key.Space, RawInputModifiers.None, PhysicalKey.None, null);
            Assert.False(b.IsPressed);
            Assert.Equal(1, command.Count);
        }
        finally { w.Close(); }
    }
    private static Window Show(Control control)
    {
        var w = new Window { Width = 360, Height = 260, Content = control };
        w.Show();
        w.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        return w;
    }
    [AvaloniaFact]
    public void Button_mouse_and_keyboard_execute_standard_command_and_disabled_blocks_input()
    {
        var command = new Counter();
        var b = new MechanicalButton { Command = command, HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left, VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top };
        var w = Show(b);
        try
        {
            w.MouseMove(new Point(40, 30));
            w.MouseDown(new Point(40, 30), MouseButton.Left);
            Assert.True(b.IsPressed);
            Assert.Equal(0, command.Count);
            w.MouseUp(new Point(40, 30), MouseButton.Left);
            Assert.False(b.IsPressed);
            Assert.Equal(1, command.Count);
            b.Focus();
            w.KeyPress(Key.Space, RawInputModifiers.None, PhysicalKey.None, null);
            w.KeyRelease(Key.Space, RawInputModifiers.None, PhysicalKey.None, null);
            Assert.Equal(2, command.Count);
            b.IsEnabled = false;
            w.MouseDown(new Point(40, 30), MouseButton.Left);
            w.MouseUp(new Point(40, 30), MouseButton.Left);
            w.KeyPress(Key.Enter, RawInputModifiers.None, PhysicalKey.None, null);
            w.KeyRelease(Key.Enter, RawInputModifiers.None, PhysicalKey.None, null);
            Assert.Equal(2, command.Count);
        }
        finally { w.Close(); }
    }
    [AvaloniaFact]
    public void Knob_two_way_binding_keyboard_limits_and_readonly()
    {
        var model = new Level();
        var k = new RotaryKnob { Minimum = 0, Maximum = 100, SmallChange = 2, LargeChange = 20, DataContext = model };
        k.Bind(RangeBase.ValueProperty, new Binding(nameof(Level.Value)));
        var w = Show(k);
        try
        {
            model.Value = 30;
            Assert.Equal(30, k.Value);
            k.Focus();
            var events = 0;
            k.ValueChanged += (_, _) => events++;
            w.KeyPress(Key.Up, RawInputModifiers.None, PhysicalKey.None, null);
            Assert.Equal(32, model.Value);
            w.KeyPress(Key.PageUp, RawInputModifiers.None, PhysicalKey.None, null);
            Assert.Equal(52, k.Value);
            w.KeyPress(Key.End, RawInputModifiers.None, PhysicalKey.None, null);
            Assert.Equal(100, k.Value);
            w.KeyPress(Key.Up, RawInputModifiers.None, PhysicalKey.None, null);
            Assert.Equal(100, k.Value);
            w.KeyPress(Key.Home, RawInputModifiers.None, PhysicalKey.None, null);
            Assert.Equal(0, k.Value);
            Assert.True(events >= 4);
            k.Value = 500;
            Assert.Equal(100, k.Value);
            k.Value = double.NaN;
            Assert.True(double.IsFinite(k.Value));
            k.Maximum = double.PositiveInfinity;
            Assert.True(double.IsFinite(k.Maximum));
            k.IsReadOnly = true;
            w.KeyPress(Key.Home, RawInputModifiers.None, PhysicalKey.None, null);
            Assert.Equal(100, k.Value);
            k.IsReadOnly = false;
            k.IsEnabled = false;
            w.KeyPress(Key.Home, RawInputModifiers.None, PhysicalKey.None, null);
            Assert.Equal(100, k.Value);
        }
        finally { w.Close(); }
    }
    [AvaloniaFact]
    public void Knob_drag_step_clamp_capture_loss_and_wheel_focus()
    {
        var k = new RotaryKnob { Minimum = 0, Maximum = 100, Value = 50, Step = 5, SmallChange = 5, HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left, VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top };
        var w = Show(k);
        try
        {
            w.MouseDown(new Point(130, 78), MouseButton.Left);
            Assert.Equal(50, k.Value);
            w.MouseMove(new Point(78, 130), RawInputModifiers.LeftMouseButton);
            Assert.Equal(85, k.Value);
            w.MouseMove(new Point(26, 78), RawInputModifiers.LeftMouseButton);
            Assert.Equal(100, k.Value);
            // Read-only cancels real pointer capture; stale moves must not resume the drag.
            k.IsReadOnly = true;
            w.MouseMove(new Point(70, 150), RawInputModifiers.LeftMouseButton);
            Assert.Equal(100, k.Value);
            k.IsReadOnly = false;
            w.MouseMove(new Point(70, 170), RawInputModifiers.LeftMouseButton);
            Assert.Equal(100, k.Value);
            w.MouseUp(new Point(70, 170), MouseButton.Left);
            k.Focus();
            w.MouseWheel(new Point(70, 70), new Vector(0, -1));
            Assert.Equal(95, k.Value);
        }
        finally { w.Close(); }
    }
    [AvaloniaFact]
    public void Circular_drag_crosses_atan_seam_without_jump_and_ignores_spindle()
    {
        var k = new RotaryKnob { Minimum = 0, Maximum = 100, Value = 50, HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left, VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top };
        var w = Show(k);
        try
        {
            w.MouseDown(new Point(26, 79), MouseButton.Left);
            w.MouseMove(new Point(26, 77), RawInputModifiers.LeftMouseButton);
            Assert.InRange(k.Value, 50, 52);
            var before = k.Value;
            w.MouseMove(new Point(78, 78), RawInputModifiers.LeftMouseButton);
            Assert.Equal(before, k.Value);
            w.MouseMove(new Point(130, 78), RawInputModifiers.LeftMouseButton);
            Assert.Equal(before, k.Value);
            w.MouseMove(new Point(78, 26), RawInputModifiers.LeftMouseButton);
            Assert.InRange(k.Value, 16, 19);
            w.MouseUp(new Point(78, 26), MouseButton.Left);
            before = k.Value;
            w.MouseMove(new Point(26, 78));
            Assert.Equal(before, k.Value);
        }
        finally { w.Close(); }
    }
    [AvaloniaFact]
    public void Lens_binding_and_peers_expose_roles_and_state()
    {
        var source = new CheckBox();
        var lens = new LensIndicator();
        lens.Bind(LensIndicator.IsOnProperty, new Binding(nameof(CheckBox.IsChecked)) { Source = source });
        AutomationProperties.SetName(lens, "Signal");
        var k = new RotaryKnob { Maximum = 100, Value = 40 };
        var w = Show(new StackPanel { Children = { source, lens, k } });
        try
        {
            var peer = ControlAutomationPeer.CreatePeerForElement(lens)!;
            Assert.Equal(AutomationControlType.Text, peer.GetAutomationControlType());
            Assert.Contains("Off", peer.GetName());
            source.IsChecked = true;
            Assert.True(lens.IsOn);
            Assert.Contains("On", peer.GetName());
            Assert.False(lens.Focusable);
            var kp = ControlAutomationPeer.CreatePeerForElement(k)!;
            Assert.Equal(AutomationControlType.Slider, kp.GetAutomationControlType());
            var range = Assert.IsAssignableFrom<IRangeValueProvider>(kp.GetProvider<IRangeValueProvider>());
            range.SetValue(65);
            Assert.Equal(65, k.Value);
            k.IsReadOnly = true;
            Assert.True(range.IsReadOnly);
            range.SetValue(90);
            Assert.Equal(65, k.Value);
        }
        finally { w.Close(); }
    }
    [AvaloniaFact]
    public void Knob_stolen_capture_and_parent_disable_cancel_gesture()
    {
        var k = new RotaryKnob { Maximum = 100, Value = 50, HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left, VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top };
        var host = new Panel { Children = { k } };
        var w = Show(host);
        IPointer? pointer = null;
        k.AddHandler(InputElement.PointerPressedEvent, (_, e) => pointer = e.Pointer, global::Avalonia.Interactivity.RoutingStrategies.Tunnel);
        try
        {
            w.MouseDown(new Point(130, 78), MouseButton.Left);
            Assert.NotNull(pointer);
            pointer.Capture(host);
            w.MouseMove(new Point(78, 130), RawInputModifiers.LeftMouseButton);
            Assert.Equal(50, k.Value);
            w.MouseUp(new Point(78, 130), MouseButton.Left);
            w.MouseDown(new Point(130, 78), MouseButton.Left);
            host.IsEnabled = false;
            host.IsEnabled = true;
            w.MouseMove(new Point(78, 130), RawInputModifiers.LeftMouseButton);
            Assert.Equal(50, k.Value);
            w.MouseUp(new Point(78, 130), MouseButton.Left);
            k.Step = 30;
            k.Focus();
            w.KeyPress(Key.End, RawInputModifiers.None, PhysicalKey.None, null);
            Assert.Equal(100, k.Value);
        }
        finally { w.Close(); }
    }
    [AvaloniaFact]
    public void Themes_resources_and_repeated_attach_detach()
    {
        for (var i = 0; i < 16; i++)
        {
            var b = new MechanicalButton();
            var k = new RotaryKnob();
            var l = new LensIndicator { IsOn = true };
            var w = Show(new StackPanel { Children = { b, k, l } });
            try
            {
                Assert.NotNull(b.Template);
                Assert.NotNull(k.Template);
                Assert.NotNull(l.Template);
                w.RequestedThemeVariant = ThemeVariant.Light;
                Dispatcher.UIThread.RunJobs();
                var lightInk = Assert.IsAssignableFrom<ISolidColorBrush>(b.Foreground).Color;
                w.RequestedThemeVariant = ThemeVariant.Dark;
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(ThemeVariant.Dark, k.ActualThemeVariant);
                Assert.NotEqual(lightInk, Assert.IsAssignableFrom<ISolidColorBrush>(b.Foreground).Color);
                w.RequestedThemeVariant = ThemeVariant.Light;
                Assert.Equal(ThemeVariant.Light, l.ActualThemeVariant);
                w.Content = null;
                w.Content = new StackPanel { Children = { new RotaryKnob() } };
            }
            finally { w.Close(); }
        }
    }
    private sealed class Counter : ICommand
    {
        public int Count; public bool CanExecute(object? p) => true; public void Execute(object? p) => Count++;
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
    private sealed class MaterialModel : INotifyPropertyChanged
    {
        private Color? _button;
        private Color? _knob;
        public Color? Button { get => _button; set { _button = value; PropertyChanged?.Invoke(this, new(nameof(Button))); } }
        public Color? Knob { get => _knob; set { _knob = value; PropertyChanged?.Invoke(this, new(nameof(Knob))); } }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
    private sealed class Level : INotifyPropertyChanged
    {
        private double _value;
        public double Value
        {
            get => _value; set
            {
                _value = value;
                PropertyChanged?.Invoke(this, new(nameof(Value)));
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}


