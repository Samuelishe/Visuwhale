using Avalonia.Controls;
using Visuwhale.Skeuo.Avalonia;

namespace Visuwhale.Gallery;

public partial class FaderSamples : UserControl
{
    public FaderSamples() => InitializeComponent();
    public FaderSlider Main => MainFader;
    public FaderSlider Horizontal => HorizontalFader;
    public FaderSlider BlueVertical => BlueFader;
    public FaderSlider BlueHorizontal => BlueHorizontalFader;
    public FaderSlider Copper => CopperFader;
    public FaderSlider Disabled => DisabledFader;
    public CheckBox WarmFinish => WarmFaderFinish;
}
