using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Threading;
using Visuwhale.Gallery;
using Xunit;

namespace Visuwhale.Tests;

public class GalleryTests
{
    [AvaloniaFact]
    public void Sample_selection_retains_individual_sizes_and_view_scale_does_not_resize_controls()
    {
        var w = new MainWindow();
        try
        {
            w.Show();
            w.UpdateLayout();
            var picker = w.FindControl<ComboBox>("SamplePicker")!;
            var size = w.FindControl<Slider>("SampleSize")!;
            var scale = w.FindControl<Slider>("ViewScale")!;
            var editor = w.Editor;
            size.Value = 72;
            Assert.Equal(72, editor.Samples[0].Control.Width);
            picker.SelectedIndex = 1;
            Assert.Same(editor.Samples[1], editor.Selected);
            size.Value = 192;
            Assert.Equal(192, editor.Samples[1].Control.Width);
            picker.SelectedIndex = 0;
            Assert.Equal(72, size.Value);
            Assert.Equal(192, editor.Samples[1].Control.Width);
            // Disabled specimens are selected via the host, so their size can also be edited.
            picker.SelectedIndex = 5;
            size.Value = 144;
            Assert.Equal(144, editor.Samples[5].Control.Width);
            var widths = editor.Samples.Select(s => s.Control.Width).ToArray();
            scale.Value = 1.5;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(widths, editor.Samples.Select(s => s.Control.Width).ToArray());
            Assert.Equal(1.5, Assert.IsType<ScaleTransform>(w.FindControl<LayoutTransformControl>("SampleTransform")!.LayoutTransform).ScaleX);
            picker.SelectedIndex = 1;
            Assert.Equal(192, size.Value);
            Assert.Equal(72, editor.Samples[0].Size);
            w.FindControl<ListBox>("Navigation")!.SelectedIndex = 2;
            Assert.Same(editor.Samples[3], editor.Selected);
            w.FindControl<ListBox>("Navigation")!.SelectedIndex = 1;
            Assert.Equal(72, size.Value);
            Assert.Equal(192, editor.Samples[1].Control.Width);
        }
        finally { w.Close(); }
    }
}
