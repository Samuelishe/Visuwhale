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
using Avalonia.Layout;
using Avalonia.Media.Imaging;
using Avalonia.Media;
using Avalonia.VisualTree;
using Avalonia.Styling;
using Visuwhale.Skeuo.Avalonia.Drawing;
using Visuwhale.Skeuo.Avalonia;
using Xunit;

namespace Visuwhale.Tests;

public class NewControlsTests
{
    [AvaloniaTheory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void New_controls_use_keyboard_only_focus_and_clear_it_on_pointer(bool fader, bool dark)
    {
        Control target = fader ? new FaderSlider { Maximum = 100, Value = 50 } : new LeverSwitch();
        target.Margin = new Thickness(20, 40, 0, 0);
        target.HorizontalAlignment = HorizontalAlignment.Left;
        target.VerticalAlignment = VerticalAlignment.Top;
        var previous = new Button { Width = 12, Height = 12, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        var w = new Window { Width = 380, Height = 380, RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light, Content = new Panel { Children = { previous, target } } };
        try
        {
            w.Show();
            w.UpdateLayout();
            previous.Focus(NavigationMethod.Pointer);
            var point = target is FaderSlider ? target.GetVisualDescendants().OfType<Thumb>().Single().TranslatePoint(new Point(29, 17), w)!.Value : new Point(70, 115);
            w.MouseDown(point, MouseButton.Left);
            w.MouseUp(point, MouseButton.Left);
            var surface = target.GetVisualDescendants().OfType<ObservedSurface>().First(s => s is LeverSurface or FaderChannel);
            Assert.True(target.IsFocused);
            Assert.False(surface.ShowKeyboardFocus);
            previous.Focus(NavigationMethod.Pointer);
            Key(w, global::Avalonia.Input.Key.Tab);
            Assert.True(target.IsFocused);
            Assert.True(surface.ShowKeyboardFocus);
            w.MouseDown(point, MouseButton.Left);
            w.MouseUp(point, MouseButton.Left);
            Assert.False(surface.ShowKeyboardFocus);
        }
        finally { w.Close(); }
    }

    [AvaloniaFact]
    public void Fader_bounds_equal_range_and_reattachment_preserve_effective_value()
    {
        var fader = new FaderSlider { Minimum = -20, Maximum = 20, Value = 0, SmallChange = 2, LargeChange = 10 };
        var w = Show(fader);
        try
        {
            fader.Focus();
            Key(w, global::Avalonia.Input.Key.PageUp);
            Assert.Equal(10, fader.Value);
            fader.Value = 999;
            Assert.Equal(20, fader.Value);
            fader.Value = double.NaN;
            Assert.True(double.IsFinite(fader.Value));
            fader.Minimum = 20;
            fader.Maximum = 20;
            Key(w, global::Avalonia.Input.Key.Home);
            Assert.Equal(20, fader.Value);
            for (var i = 0; i < 8; i++)
            {
                var host = (Panel)w.Content!;
                host.Children.Clear();
                host.Children.Add(fader);
                w.UpdateLayout();
                Assert.Equal(20, fader.Value);
                Assert.Single(fader.GetVisualDescendants().OfType<Thumb>());
            }
        }
        finally { w.Close(); }
    }
    private static Window Show(Control target)
    {
        target.HorizontalAlignment = HorizontalAlignment.Left;
        target.VerticalAlignment = VerticalAlignment.Top;
        var w = new Window { Width = 460, Height = 420, Content = new Panel { Children = { target } } };
        w.Show();
        w.UpdateLayout();
        return w;
    }
    private static void Key(Window w, Key key)
    {
        w.KeyPress(key, RawInputModifiers.None, PhysicalKey.None, null);
        w.KeyRelease(key, RawInputModifiers.None, PhysicalKey.None, null);
    }

    [AvaloniaFact]
    public void Lever_cycles_bound_states_with_real_input_and_inherits_command_and_toggle_peer()
    {
        var model = new Model();
        var command = new Counter();
        var lever = new LeverSwitch { IsThreeState = true, DataContext = model, Command = command };
        lever.Bind(ToggleButton.IsCheckedProperty, new Binding(nameof(Model.Checked)));
        AutomationProperties.SetName(lever, "Channel routing");
        var w = Show(lever);
        try
        {
            w.MouseDown(new Point(50, 75), MouseButton.Left);
            Assert.True(lever.IsPressed);
            w.MouseUp(new Point(50, 75), MouseButton.Left);
            Assert.True(model.Checked);
            Assert.Equal(1, command.Count);
            lever.Focus();
            Key(w, global::Avalonia.Input.Key.Space);
            Assert.Null(model.Checked);
            Assert.Equal(2, command.Count);
            Key(w, global::Avalonia.Input.Key.Space);
            Assert.False(model.Checked);
            model.Checked = null;
            Assert.Null(lever.IsChecked);
            var peer = ControlAutomationPeer.CreatePeerForElement(lever)!;
            Assert.Equal("Channel routing", peer.GetName());
            var toggle = Assert.IsAssignableFrom<IToggleProvider>(peer.GetProvider<IToggleProvider>());
            Assert.Equal(ToggleState.Indeterminate, toggle.ToggleState);
            toggle.Toggle();
            Assert.False(lever.IsChecked);
            lever.IsThreeState = false;
            model.Checked = null;
            Key(w, global::Avalonia.Input.Key.Space);
            Assert.False(model.Checked);
            lever.IsEnabled = false;
            var count = command.Count;
            w.MouseDown(new Point(50, 75), MouseButton.Left);
            w.MouseUp(new Point(50, 75), MouseButton.Left);
            Key(w, global::Avalonia.Input.Key.Space);
            Assert.False(model.Checked);
            Assert.Equal(count, command.Count);
        }
        finally { w.Close(); }
    }

    [AvaloniaFact]
    public void Lever_cancelled_click_does_not_toggle_or_execute_command()
    {
        var command = new Counter();
        var lever = new LeverSwitch { Command = command };
        var w = Show(lever);
        IPointer? pointer = null;
        lever.AddHandler(InputElement.PointerPressedEvent, (_, e) => pointer = e.Pointer, global::Avalonia.Interactivity.RoutingStrategies.Tunnel);
        try
        {
            w.MouseDown(new Point(50, 75), MouseButton.Left);
            pointer!.Capture(w);
            w.MouseUp(new Point(300, 300), MouseButton.Left);
            Assert.False(lever.IsPressed);
            Assert.False(lever.IsChecked);
            Assert.Equal(0, command.Count);
        }
        finally { w.Close(); }
    }

    [AvaloniaFact]
    public void Lever_drag_renders_intermediate_positions_and_does_not_click_on_release()
    {
        var command = new Counter();
        var lever = new LeverSwitch { IsThreeState = true, Command = command };
        var w = Show(lever);
        var clicks = 0;
        lever.Click += (_, _) => clicks++;
        try
        {
            w.MouseDown(new Point(50, 116), MouseButton.Left);
            var frames = new HashSet<string>();
            for (var y = 114; y >= 34; y -= 2)
            {
                w.MouseMove(new Point(50, y), RawInputModifiers.LeftMouseButton);
                Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                using var frame = w.CaptureRenderedFrame();
                using var stream = new MemoryStream();
                frame!.Save(stream, PngBitmapEncoderOptions.Default);
                frames.Add(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream.ToArray())));
            }
            Assert.True(frames.Count > 12, $"Only {frames.Count} distinct drag frames");
            Assert.True(lever.IsChecked);
            w.MouseUp(new Point(50, 34), MouseButton.Left);
            Assert.True(lever.IsChecked);
            Assert.Equal(0, clicks);
            Assert.Equal(0, command.Count);
            w.MouseDown(new Point(50, 34), MouseButton.Left);
            w.MouseUp(new Point(50, 34), MouseButton.Left);
            Assert.Null(lever.IsChecked);
            Assert.Equal(1, clicks);
        }
        finally { w.Close(); }
    }

    [AvaloniaFact]
    public void Lever_drag_hysteresis_and_release_settle_to_detent()
    {
        var lever = new LeverSwitch { IsThreeState = true };
        var w = Show(lever);
        try
        {
            w.MouseDown(new Point(50, 116), MouseButton.Left);
            w.MouseMove(new Point(50, 84), RawInputModifiers.LeftMouseButton);
            Assert.Null(lever.IsChecked);
            foreach (var y in new[] { 89, 91, 90, 88, 91 })
            {
                w.MouseMove(new Point(50, y), RawInputModifiers.LeftMouseButton);
                Assert.Null(lever.IsChecked);
            }
            w.MouseUp(new Point(50, 91), MouseButton.Left);
            Assert.Null(lever.IsChecked);
            var surface = Assert.Single(lever.GetVisualDescendants().OfType<LeverSurface>());
            Assert.NotNull(surface);
            w.MouseDown(new Point(50, 76), MouseButton.Left);
            w.MouseMove(new Point(50, 35), RawInputModifiers.LeftMouseButton);
            Assert.True(lever.IsChecked);
            w.MouseUp(new Point(50, 35), MouseButton.Left);
            Assert.True(lever.IsChecked);
        }
        finally { w.Close(); }
    }

    [AvaloniaFact]
    public void Lever_material_colors_are_per_instance_and_follow_binding()
    {
        var model = new Model();
        var first = new LeverSwitch { DataContext = model, IsChecked = null };
        first.Bind(LeverSwitch.HousingColorProperty, new Binding(nameof(Model.Housing)));
        first.Bind(LeverSwitch.MetalColorProperty, new Binding(nameof(Model.Metal)));
        var second = new LeverSwitch { HousingColor = Color.Parse("#718287"), MetalColor = Color.Parse("#bbcbd0") };
        var w = Show(new StackPanel { Orientation = Orientation.Horizontal, Children = { first, second } });
        try
        {
            var before = first.HousingColor;
            model.Housing = Color.Parse("#ad8c5d");
            model.Metal = Color.Parse("#d7b76f");
            Assert.NotEqual(before, first.HousingColor);
            Assert.Equal(model.Metal, first.MetalColor);
            Assert.Equal(Color.Parse("#718287"), second.HousingColor);
            Assert.Equal(Color.Parse("#bbcbd0"), second.MetalColor);
            Assert.Single(first.GetVisualDescendants().OfType<LeverSurface>());
        }
        finally { w.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void Fader_thumb_drag_uses_track_range_direction_capture_and_two_way_binding(bool horizontal, bool reversed)
    {
        var model = new Model { Level = 50 };
        var fader = new FaderSlider { Orientation = horizontal ? Orientation.Horizontal : Orientation.Vertical, IsDirectionReversed = reversed, Maximum = 100, DataContext = model };
        fader.Bind(RangeBase.ValueProperty, new Binding(nameof(Model.Level)));
        var w = Show(fader);
        IPointer? pointer = null;
        fader.AddHandler(InputElement.PointerPressedEvent, (_, e) => pointer = e.Pointer, global::Avalonia.Interactivity.RoutingStrategies.Tunnel);
        try
        {
            var thumb = Assert.Single(fader.GetVisualDescendants().OfType<Thumb>());
            var point = thumb.TranslatePoint(new Point(thumb.Bounds.Width / 2, thumb.Bounds.Height / 2), w)!.Value;
            w.MouseDown(point, MouseButton.Left);
            Assert.NotNull(pointer);
            Assert.NotNull(pointer.Captured);
            w.MouseMove(point + (horizontal ? new Vector(50, 0) : new Vector(0, -50)), RawInputModifiers.LeftMouseButton);
            if (reversed)
                Assert.True(fader.Value < 50);
            else
                Assert.True(fader.Value > 50);
            Assert.Equal(fader.Value, model.Level);
            w.MouseMove(new Point(-200, -200), RawInputModifiers.LeftMouseButton);
            Assert.InRange(fader.Value, 0, 100);
            w.MouseUp(new Point(-200, -200), MouseButton.Left);
            Assert.Null(pointer.Captured);
            model.Level = 30;
            Assert.Equal(30, fader.Value);
            fader.Focus();
            Key(w, global::Avalonia.Input.Key.End);
            Assert.Equal(100, model.Level);
            Key(w, global::Avalonia.Input.Key.Home);
            Assert.Equal(0, model.Level);
            Key(w, global::Avalonia.Input.Key.Up);
            Assert.Equal(reversed ? 0 : fader.SmallChange, fader.Value);
            var range = ControlAutomationPeer.CreatePeerForElement(fader)!.GetProvider<IRangeValueProvider>();
            Assert.NotNull(range);
            range.SetValue(65);
            Assert.Equal(65, model.Level);
            fader.IsEnabled = false;
            Key(w, global::Avalonia.Input.Key.Home);
            Assert.Equal(65, fader.Value);
        }
        finally { w.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Fader_capture_loss_and_disable_finish_drag_without_restarting(bool trackClick)
    {
        var fader = new FaderSlider { Maximum = 100, Value = 50 };
        var w = Show(fader);
        IPointer? pointer = null;
        fader.AddHandler(InputElement.PointerPressedEvent, (_, e) => pointer = e.Pointer, global::Avalonia.Interactivity.RoutingStrategies.Tunnel);
        try
        {
            w.MouseDown(new Point(46, trackClick ? 50 : 130), MouseButton.Left);
            Assert.NotNull(pointer);
            pointer.Capture(w);
            var value = fader.Value;
            w.MouseMove(new Point(46, 220), RawInputModifiers.LeftMouseButton);
            Assert.Equal(value, fader.Value);
            w.MouseUp(new Point(46, 220), MouseButton.Left);
            w.MouseDown(new Point(46, 50), MouseButton.Left);
            fader.IsEnabled = false;
            fader.IsEnabled = true;
            value = fader.Value;
            w.MouseMove(new Point(46, 210), RawInputModifiers.LeftMouseButton);
            Assert.Equal(value, fader.Value);
            w.MouseUp(new Point(46, 210), MouseButton.Left);
            w.Content = null;
        }
        finally { w.Close(); }
    }

    private sealed class Counter : ICommand
    {
        public int Count;
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => Count++;
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
    private sealed class Model : INotifyPropertyChanged
    {
        private bool? _checked = false; private double _level;
        private Color _housing = Color.Parse("#aab6a6");
        private Color _metal = Color.Parse("#babca8");
        public Color Housing { get => _housing; set { _housing = value; PropertyChanged?.Invoke(this, new(nameof(Housing))); } }
        public Color Metal { get => _metal; set { _metal = value; PropertyChanged?.Invoke(this, new(nameof(Metal))); } }
        public bool? Checked
        {
            get => _checked; set
            {
                _checked = value;
                PropertyChanged?.Invoke(this, new(nameof(Checked)));
            }
        }
        public double Level
        {
            get => _level; set
            {
                _level = value;
                PropertyChanged?.Invoke(this, new(nameof(Level)));
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
