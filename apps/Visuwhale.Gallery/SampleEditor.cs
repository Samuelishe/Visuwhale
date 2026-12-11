using System.ComponentModel;
using Avalonia.Controls;

namespace Visuwhale.Gallery;

/// <summary>Presentation state: each sample retains its own physical size.</summary>
public sealed class GallerySample(string label, Control control, double size, double aspectRatio = 1)
{
    public string Label { get; } = label;
    public Control Control { get; } = control;
    public double Size { get; private set; } = size;
    public void Resize(double size)
    {
        Size = Math.Clamp(size, 72, 192);
        Control.Width = Size;
        Control.Height = Size * aspectRatio;
    }
}

public sealed class SampleEditor : INotifyPropertyChanged
{
    private GallerySample _selected;
    public SampleEditor(IReadOnlyList<GallerySample> samples)
    {
        Samples = samples;
        _selected = samples[0];
        foreach (var sample in samples)
            sample.Resize(sample.Size);
    }
    public IReadOnlyList<GallerySample> Samples
    {
        get;
    }
    public GallerySample Selected
    {
        get => _selected;
        set
        {
            if (value == null || ReferenceEquals(_selected, value))
                return;
            _selected = value;
            PropertyChanged?.Invoke(this, new(nameof(Selected)));
            PropertyChanged?.Invoke(this, new(nameof(SelectedSize)));
        }
    }
    public double SelectedSize
    {
        get => Selected.Size;
        set
        {
            if (!double.IsFinite(value) || value == Selected.Size)
                return;
            Selected.Resize(value);
            PropertyChanged?.Invoke(this, new(nameof(SelectedSize)));
        }
    }
    public event PropertyChangedEventHandler? PropertyChanged;
}
