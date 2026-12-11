using Avalonia.Controls;
using Visuwhale.Skeuo.Avalonia;

namespace Visuwhale.Gallery;

public partial class NumericSamples : UserControl
{
    public NumericSamples() => InitializeComponent();
    public InstrumentNumericUpDown Main => MainNumeric;
    public InstrumentNumericUpDown Integer => IntegerNumeric;
    public InstrumentNumericUpDown Fraction => FractionNumeric;
    public InstrumentNumericUpDown Maximum => MaximumNumeric;
    public InstrumentNumericUpDown Empty => EmptyNumeric;
    public InstrumentNumericUpDown Blue => BlueNumeric;
    public InstrumentNumericUpDown ReadOnly => ReadOnlyNumeric;
    public InstrumentNumericUpDown Disabled => DisabledNumeric;
    public CheckBox Warm => WarmFinish;
}
