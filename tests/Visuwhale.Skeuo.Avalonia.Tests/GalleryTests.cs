using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Visuwhale.Skeuo.Avalonia;
using Visuwhale.Gallery;
using Xunit;

namespace Visuwhale.Tests;

public class GalleryTests
{
    [AvaloniaFact]
    public void Lever_gallery_shows_equal_state_sizes_and_live_finish_binding()
    {
        var w = new MainWindow();
        try
        {
            w.Show();
            w.UpdateLayout();
            var off = w.FindControl<LeverSwitch>("MainLever")!;
            var neutral = w.FindControl<LeverSwitch>("NeutralLever")!;
            var on = w.FindControl<LeverSwitch>("OnLever")!;
            Assert.Equal((off.Width, off.Height), (neutral.Width, neutral.Height));
            Assert.Equal((off.Width, off.Height), (on.Width, on.Height));
            var steel = w.FindControl<LeverSwitch>("SteelLever")!;
            var brass = w.FindControl<LeverSwitch>("BrassLever")!;
            Assert.NotEqual(steel.MetalColor, brass.MetalColor);
            w.FindControl<CheckBox>("WarmLeverFinish")!.IsChecked = true;
            Assert.Equal(brass.HousingColor, off.HousingColor);
            Assert.Equal(brass.MetalColor, off.MetalColor);
            Assert.Equal(72, w.FindControl<LeverSwitch>("SmallLever")!.Width);
            Assert.Equal(144, w.FindControl<LeverSwitch>("LargeLever")!.Width);
        }
        finally { w.Close(); }
    }

    [AvaloniaFact]
    public void Sample_selection_retains_individual_sizes_and_view_scale_does_not_resize_controls()
    {
        var w = new MainWindow();
        try
        {
            w.Show();
            w.UpdateLayout();
            var picker = w.FindControl<ComboBox>("SamplePicker")!;
            Slider Size()
            {
                w.UpdateLayout();
                Dispatcher.UIThread.RunJobs();
                return w.GetVisualDescendants().OfType<Slider>().Single(s => s.Name == "SampleSize");
            }
            var scale = w.FindControl<Slider>("ViewScale")!;
            var editor = w.Editor;
            var verticalFader = Array.FindIndex(editor.Samples.ToArray(), s => s.Label == "Fader / Vertical");
            var horizontalFader = Array.FindIndex(editor.Samples.ToArray(), s => s.Label == "Fader / Horizontal");
            Size().Value = 72;
            Assert.Equal(72, editor.Samples[0].Control.Width);
            picker.SelectedIndex = 1;
            Assert.Same(editor.Samples[1], editor.Selected);
            Size().Value = 192;
            Assert.Equal(192, editor.Samples[1].Control.Width);
            picker.SelectedIndex = verticalFader;
            Assert.Equal(180, Size().Minimum);
            Assert.Equal(380, Size().Maximum);
            Size().Value = 380;
            Assert.Equal(380, editor.Samples[verticalFader].Control.Height);
            Assert.Equal(92, editor.Samples[verticalFader].Control.Width);
            picker.SelectedIndex = 0;
            Assert.Equal(72, Size().Value);
            Assert.Equal(72, editor.Samples[0].Control.Width);
            picker.SelectedIndex = verticalFader;
            Assert.Equal(380, Size().Value);
            picker.SelectedIndex = horizontalFader;
            Size().Value = 180;
            Assert.Equal(180, editor.Samples[horizontalFader].Control.Width);
            Assert.Equal(92, editor.Samples[horizontalFader].Control.Height);
            picker.SelectedIndex = 1;
            Assert.Equal(192, Size().Value);
            picker.SelectedIndex = 0;
            Assert.Equal(72, Size().Value);
            Assert.Equal(192, editor.Samples[1].Control.Width);
            // Disabled specimens are selected via the host, so their size can also be edited.
            picker.SelectedIndex = 5;
            Size().Value = 144;
            Assert.Equal(144, editor.Samples[5].Control.Width);
            var widths = editor.Samples.Select(s => s.Control.Width).ToArray();
            scale.Value = 1.5;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(widths, editor.Samples.Select(s => s.Control.Width).ToArray());
            Assert.Equal(1.5, Assert.IsType<ScaleTransform>(w.FindControl<LayoutTransformControl>("SampleTransform")!.LayoutTransform).ScaleX);
            picker.SelectedIndex = 1;
            Assert.Equal(192, Size().Value);
            Assert.Equal(72, editor.Samples[0].Size);
            w.FindControl<ListBox>("Navigation")!.SelectedIndex = 2;
            Assert.Same(editor.Samples[3], editor.Selected);
            w.FindControl<ListBox>("Navigation")!.SelectedIndex = 1;
            Assert.Equal(72, Size().Value);
            Assert.Equal(192, editor.Samples[1].Control.Width);
        }
        finally { w.Close(); }
    }
}

