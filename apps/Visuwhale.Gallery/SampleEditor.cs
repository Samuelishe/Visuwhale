using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Media;

namespace Visuwhale.Gallery;

/// <summary>Presentation state: each sample retains its own physical size.</summary>
public sealed class GallerySample(string label, Control control, double size, double aspectRatio = 1,
    double minimum = 72, double maximum = 192, double? fixedCrossSize = null, bool sizeIsHeight = false,
    string category = "Buttons") : INotifyPropertyChanged
{
    public string Label { get; } = label;
    public Control Control { get; } = control;
    private double _size = size;
    public double Size
    {
        get => _size; set => Resize(value);
    }
    public double Minimum { get; } = minimum;
    public double Maximum { get; } = maximum;
    public string Category { get; } = category;
    public string Dimension { get; } = fixedCrossSize.HasValue ? "Length" : "Width";
    public string SizeLabel => $"{Dimension} · {Size:F0} DIP";
    public event PropertyChangedEventHandler? PropertyChanged;
    public void Resize(double size)
    {
        if (!double.IsFinite(size))
            return;
        _size = Math.Clamp(size, Minimum, Maximum);
        Control.Width = sizeIsHeight ? fixedCrossSize ?? Size / aspectRatio : Size;
        Control.Height = sizeIsHeight ? Size : fixedCrossSize ?? Size * aspectRatio;
        PropertyChanged?.Invoke(this, new(nameof(Size)));
        PropertyChanged?.Invoke(this, new(nameof(SizeLabel)));
    }
}

public sealed class SampleEditor : INotifyPropertyChanged
{
    private Color? _liveIlluminatedHousingColor;
    private Color? _liveNumericHousingColor;
    private Color? _liveNumericKeyColor;
    public Color? LiveIlluminatedHousingColor
    {
        get => _liveIlluminatedHousingColor;
        set { _liveIlluminatedHousingColor = value; PropertyChanged?.Invoke(this, new(nameof(LiveIlluminatedHousingColor))); }
    }
    public Color? LiveNumericHousingColor
    {
        get => _liveNumericHousingColor;
        set { _liveNumericHousingColor = value; PropertyChanged?.Invoke(this, new(nameof(LiveNumericHousingColor))); }
    }
    public Color? LiveNumericKeyColor
    {
        get => _liveNumericKeyColor;
        set { _liveNumericKeyColor = value; PropertyChanged?.Invoke(this, new(nameof(LiveNumericKeyColor))); }
    }
    private Color? _liveRockerHousingColor;
    private Color? _liveRockerKeyColor;
    private Color? _liveFaderHousingColor;
    private Color? _liveFaderCapColor;
    public Color? LiveRockerHousingColor
    {
        get => _liveRockerHousingColor;
        set { _liveRockerHousingColor = value; PropertyChanged?.Invoke(this, new(nameof(LiveRockerHousingColor))); }
    }
    public Color? LiveRockerKeyColor
    {
        get => _liveRockerKeyColor;
        set { _liveRockerKeyColor = value; PropertyChanged?.Invoke(this, new(nameof(LiveRockerKeyColor))); }
    }
    public Color? LiveFaderHousingColor
    {
        get => _liveFaderHousingColor;
        set { _liveFaderHousingColor = value; PropertyChanged?.Invoke(this, new(nameof(LiveFaderHousingColor))); }
    }
    public Color? LiveFaderCapColor
    {
        get => _liveFaderCapColor;
        set { _liveFaderCapColor = value; PropertyChanged?.Invoke(this, new(nameof(LiveFaderCapColor))); }
    }
    private Color? _liveButtonColor;
    private Color? _liveKnobColor;
    public Color? LiveButtonColor
    {
        get => _liveButtonColor;
        set { _liveButtonColor = value; PropertyChanged?.Invoke(this, new(nameof(LiveButtonColor))); }
    }
    public Color? LiveKnobColor
    {
        get => _liveKnobColor;
        set { _liveKnobColor = value; PropertyChanged?.Invoke(this, new(nameof(LiveKnobColor))); }
    }
    private Color _liveHousingColor = Color.Parse("#aab6a6");
    private Color _liveMetalColor = Color.Parse("#babca8");
    public Color LiveHousingColor
    {
        get => _liveHousingColor;
        set { _liveHousingColor = value; PropertyChanged?.Invoke(this, new(nameof(LiveHousingColor))); }
    }
    public Color LiveMetalColor
    {
        get => _liveMetalColor;
        set { _liveMetalColor = value; PropertyChanged?.Invoke(this, new(nameof(LiveMetalColor))); }
    }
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
        }
    }
    public event PropertyChangedEventHandler? PropertyChanged;
}
