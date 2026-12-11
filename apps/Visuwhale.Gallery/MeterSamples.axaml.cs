using Avalonia.Controls;
using Visuwhale.Skeuo.Avalonia;

namespace Visuwhale.Gallery;

public partial class MeterSamples : UserControl
{
    public MeterSamples() => InitializeComponent();
    public LevelMeter Manual => MainMeter;
    public LevelMeter Live => LiveMeter;
    public LevelMeter Blue => BlueMeter;
    public LevelMeter Warm => WarmMeter;
    public LevelMeter Small => SmallMeter;
    public LevelMeter Disabled => DisabledMeter;
    public CheckBox Run => LiveMeterRun;
}
