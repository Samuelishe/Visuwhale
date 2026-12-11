using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace Visuwhale.Skeuo.Avalonia;

/// <summary>A momentary instrument button with independently controlled illumination.</summary>
public class IlluminatedButton : Button
{
    public static readonly StyledProperty<bool> IsLitProperty =
        AvaloniaProperty.Register<IlluminatedButton, bool>(nameof(IsLit));
    public static readonly StyledProperty<Color> LightColorProperty =
        AvaloniaProperty.Register<IlluminatedButton, Color>(nameof(LightColor), Color.Parse("#62d6ab"));
    public static readonly StyledProperty<Color?> HousingColorProperty =
        AvaloniaProperty.Register<IlluminatedButton, Color?>(nameof(HousingColor));

    /// <summary>External lamp state; pressing the button does not change it.</summary>
    public bool IsLit { get => GetValue(IsLitProperty); set => SetValue(IsLitProperty, value); }
    /// <summary>Color of light transmitted through the cap.</summary>
    public Color LightColor { get => GetValue(LightColorProperty); set => SetValue(LightColorProperty, value); }
    /// <summary>Base color of the fixed metal housing; null uses the theme finish.</summary>
    public Color? HousingColor { get => GetValue(HousingColorProperty); set => SetValue(HousingColorProperty, value); }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        PseudoClasses.Set(":focus-visible", false);
    }
}
