using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Media;

namespace Visuwhale.Skeuo.Avalonia;

/// <summary>Passive segmented level display. The host supplies Value and optional PeakValue.</summary>
public class LevelMeter : TemplatedControl
{
    public static readonly StyledProperty<double> MinimumProperty =
        AvaloniaProperty.Register<LevelMeter, double>(nameof(Minimum), validate: double.IsFinite);
    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<LevelMeter, double>(nameof(Maximum), 100, validate: double.IsFinite);
    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<LevelMeter, double>(nameof(Value), defaultBindingMode: BindingMode.TwoWay, validate: double.IsFinite);
    public static readonly StyledProperty<double?> PeakValueProperty =
        AvaloniaProperty.Register<LevelMeter, double?>(nameof(PeakValue), validate: value => !value.HasValue || double.IsFinite(value.Value));
    public static readonly StyledProperty<Color?> HousingColorProperty =
        AvaloniaProperty.Register<LevelMeter, Color?>(nameof(HousingColor));
    public static readonly StyledProperty<Color> LowColorProperty =
        AvaloniaProperty.Register<LevelMeter, Color>(nameof(LowColor), Color.Parse("#58d6a1"));
    public static readonly StyledProperty<Color> MidColorProperty =
        AvaloniaProperty.Register<LevelMeter, Color>(nameof(MidColor), Color.Parse("#e0bd62"));
    public static readonly StyledProperty<Color> HighColorProperty =
        AvaloniaProperty.Register<LevelMeter, Color>(nameof(HighColor), Color.Parse("#ed806d"));

    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    /// <summary>Optional external peak marker. Null hides it; the meter never holds or decays it.</summary>
    public double? PeakValue { get => GetValue(PeakValueProperty); set => SetValue(PeakValueProperty, value); }
    public Color? HousingColor { get => GetValue(HousingColorProperty); set => SetValue(HousingColorProperty, value); }
    public Color LowColor { get => GetValue(LowColorProperty); set => SetValue(LowColorProperty, value); }
    public Color MidColor { get => GetValue(MidColorProperty); set => SetValue(MidColorProperty, value); }
    public Color HighColor { get => GetValue(HighColorProperty); set => SetValue(HighColorProperty, value); }

    public LevelMeter()
    {
        Focusable = false;
        IsHitTestVisible = false;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == MinimumProperty && Minimum > Maximum)
            SetCurrentValue(MaximumProperty, Minimum);
        else if (change.Property == MaximumProperty && Maximum < Minimum)
            SetCurrentValue(MinimumProperty, Maximum);
        if (change.Property == MinimumProperty || change.Property == MaximumProperty || change.Property == ValueProperty)
        {
            var bounded = Math.Clamp(Value, Minimum, Maximum);
            if (Value != bounded)
                SetCurrentValue(ValueProperty, bounded);
            ControlAutomationPeer.FromElement(this)?.RaisePropertyChangedEvent(
                AutomationElementIdentifiers.NameProperty, null, $"{AutomationProperties.GetName(this)} — {Value:G4} / {Maximum:G4}");
        }
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new MeterPeer(this);
    private sealed class MeterPeer(LevelMeter owner) : ControlAutomationPeer(owner)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Text;
        protected override string GetClassNameCore() => nameof(LevelMeter);
        protected override string GetNameCore() => $"{base.GetNameCore()} — {owner.Value:G4} / {owner.Maximum:G4}";
    }
}
