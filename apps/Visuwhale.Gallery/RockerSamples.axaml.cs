using Avalonia.Controls;
using Visuwhale.Skeuo.Avalonia;

namespace Visuwhale.Gallery;

public partial class RockerSamples : UserControl
{
    public RockerSamples() => InitializeComponent();
    public RockerSwitch Off => OffRocker;
    public RockerSwitch Main => MainRocker;
    public RockerSwitch On => OnRocker;
    public RockerSwitch Blue => BlueRocker;
    public RockerSwitch Copper => CopperRocker;
    public RockerSwitch Small => SmallRocker;
    public RockerSwitch SmallPressed => SmallPressedRocker;
    public RockerSwitch SmallOn => SmallOnRocker;
    public RockerSwitch Disabled => DisabledRocker;
    public CheckBox WarmFinish => WarmRockerFinish;
}
