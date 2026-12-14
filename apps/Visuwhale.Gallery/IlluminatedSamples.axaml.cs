using Avalonia.Controls;
using Visuwhale.Skeuo.Avalonia;

namespace Visuwhale.Gallery;

public partial class IlluminatedSamples : UserControl
{
    public IlluminatedSamples() => InitializeComponent();
    public IlluminatedButton Off => OffButton;
    public IlluminatedButton Main => MainButton;
    public IlluminatedButton Amber => AmberButton;
    public IlluminatedButton Blue => BlueButton;
    public IlluminatedButton Small => SmallButton;
    public IlluminatedButton Large => LargeButton;
    public IlluminatedButton Disabled => DisabledButton;
    public IlluminatedButton DisabledUnlit => DisabledUnlitButton;
    public CheckBox Warm => WarmHousing;
    public TextBlock Count => ClickCount;
}
