# Приборные кнопка и числовой ввод

Роль: публичное поведение IlluminatedButton и InstrumentNumericUpDown. Визуальный материал —
[Skeuo inputs](design/skeuo-inputs.md).

## IlluminatedButton : Button

Обычный `Button`: Click, Command, Space/Enter, focus и Invoke automation остаются штатными.
`IsLit: bool` — отдельное привязываемое состояние лампы; Click и `IsPressed` его не меняют.
`IsEnabled=false` блокирует ввод, но сохраняет показание IsLit с приглушённым свечением.
`LightColor: Color` задаёт цвет света внутри колпачка. `HousingColor: Color?` задаёт материал
неподвижной посадки; null выбирает Light/Dark умолчание. Свечение не делает кнопку ToggleButton.
Колпачок опускается только на время штатного нажатия. Pointer click не оставляет focus outline;
клавиатурный focus обозначен тонким чёрным контуром.

## InstrumentNumericUpDown : NumericUpDown

Класс наследует NumericUpDown Avalonia 12.2.1. `Value: decimal?` остаётся TwoWay и допускает
null; `Text`, `Increment`, `Minimum`, `Maximum`, `FormatString`, `NumberFormat`,
`ParsingNumberStyle`, `ClipValueToMinMax`, `AllowSpin`, `ShowButtonSpinner`,
`ButtonSpinnerLocation`, `IsReadOnly` и spinner/keyboard/automation сохраняют штатный контракт.
Шаблон предоставляет обязательные `PART_TextBox` и `PART_Spinner`; внутри ButtonSpinner —
`PART_IncreaseButton`, `PART_DecreaseButton` и `PART_ContentPresenter`. Текст остаётся
редактируемым TextBox с кареткой. `HousingColor: Color?` и `KeyColor: Color?` меняют отделку
только экземпляра; null оставляет исходный материал.

Проверенная версия Avalonia сохраняет пустое поле как `Value=null`; spin из null начинает от
заданной границы (`Minimum` для Increase, `Maximum` для Decrease). Некорректный промежуточный
текст не заменяет предыдущее Value, временно запрещает spin и при потере фокуса возвращает
форматированное значение. Это поведение исходного NumericUpDown, парсер библиотекой не заменён.
Исходный `NumberFormat` берётся из текущей культуры при инициализации типа; Gallery Windows в
русской культуре показывает запятую. `IsReadOnly` запрещает ввод и штатный spin. Automation —
стандартный Spinner/RangeValue peer Avalonia; примеры имеют осмысленные Name.

Исходники проверенного контракта:
[NumericUpDown 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Controls/NumericUpDown/NumericUpDown.cs),
[Fluent template 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Themes.Fluent/Controls/NumericUpDown.xaml),
[ButtonSpinner template 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Themes.Fluent/Controls/ButtonSpinner.xaml).
