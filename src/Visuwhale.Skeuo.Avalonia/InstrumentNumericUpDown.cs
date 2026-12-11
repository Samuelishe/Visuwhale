using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Visuwhale.Skeuo.Avalonia;

/// <summary>A NumericUpDown with an instrument housing and physical spinner buttons.</summary>
public class InstrumentNumericUpDown : NumericUpDown
{
    public static readonly StyledProperty<Color?> HousingColorProperty =
        AvaloniaProperty.Register<InstrumentNumericUpDown, Color?>(nameof(HousingColor));
    public static readonly StyledProperty<Color?> KeyColorProperty =
        AvaloniaProperty.Register<InstrumentNumericUpDown, Color?>(nameof(KeyColor));

    /// <summary>Base color of the fixed housing; null uses the theme finish.</summary>
    public Color? HousingColor { get => GetValue(HousingColorProperty); set => SetValue(HousingColorProperty, value); }
    /// <summary>Base color of the two moving spinner keys; null uses the theme finish.</summary>
    public Color? KeyColor { get => GetValue(KeyColorProperty); set => SetValue(KeyColorProperty, value); }

    public InstrumentNumericUpDown()
    {
        AddHandler(PointerPressedEvent, (_, _) => PseudoClasses.Set(":focus-visible", false),
            RoutingStrategies.Tunnel);
    }
}
