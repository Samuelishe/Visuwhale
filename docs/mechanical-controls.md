# LeverSwitch и FaderSlider

Роль: публичный API, input/lifecycle и accessibility новых приборных контролов. Набор Skeuo,
namespace `Visuwhale.Skeuo.Avalonia`; тема подключается так же, как для остальных компонентов.
Рисунки принадлежат LeverSurface/FaderChannel/FaderCap, не Gallery и не общему switch старого renderer.

## LeverSwitch : ToggleButton

Наследует IsChecked (bool?, TwoWay), IsThreeState, IsCheckedChanged, Click, Command/CommandParameter,
IsPressed, Content и keyboard semantics. Default false; default size 100×150 DIPs, минимум 64×96.
Content необязателен, размещается снизу небольшим ContentPresenter; штатных ON/OFF надписей нет.

False — рычаг вниз, true — вверх, null — отчётливо центральное укороченное положение. Null
отображается нейтрально даже при IsThreeState=false, если пришёл из binding/API: ложного off/on нет.
Стандартный цикл при IsThreeState=true: false → true → null → false. При false: false ↔ true,
а внешний null на следующей активации переходит в false. Никаких собственных команд/циклов нет.
Обычный mouse click и Space используют ToggleButton; потеря захвата/отмена клика не переключает состояние.
Pointer focus без дополнительного контура; Tab/directional focus — тонкий чёрный контур.

При зажатом pointer drag рычаг непрерывно следует по оси хода через промежуточные положения;
около каждого фиксированного положения движение кратко замедляется. Три состояния фиксируются
порогами с гистерезисом; `IsChecked` и TwoWay binding обновляются при переходе порога. При
отпускании рисунок встаёт точно в выбранный фиксатор. Drag не вызывает дополнительный `Click`
или `Command`; обычный клик и клавиатурная активация сохраняют стандартный цикл ToggleButton.
При `IsThreeState=false` drag выбирает только false/true, хотя между ними виден промежуточный ход.

`HousingColor` и `MetalColor` — независимые bindable styled properties типа `Avalonia.Media.Color`.
Значения по умолчанию `#aab6a6` и `#babca8`. Первый задаёт материал неподвижного корпуса,
второй — шарнира, стержня и рукоятки; светлые и тёмные грани вычисляются из каждого базового
цвета, включая варианты Light/Dark и disabled. Изменение привязки во время работы сразу
перерисовывает соответствующий экземпляр, не меняя соседние переключатели и `IsChecked`.

Automation наследуется: ToggleButton peer, роль Button с IToggleProvider. Off/On/Indeterminate
совпадают с IsChecked. Consumer задаёт AutomationProperties.Name. Внешний screen reader отдельно
не проверен; in-process peer/input tests не означают такую проверку.

## FaderSlider : Slider

Default Orientation=Vertical, 92×260 DIPs; Horizontal полностью поддержан, default 260×92.
Минимум Vertical 92×140, Horizontal 140×92; не задавайте ползунку квадрат ради общего size editor.
RangeBase даёт Minimum/Maximum/Value/ValueChanged, конечность и coercion диапазона. Value TwoWay.
SmallChange/LargeChange, IsDirectionReversed, IsSnapToTickEnabled/TickFrequency/Ticks — Slider API.
Унаследованные TickPlacement/Ticks влияют на snapping; нарисованная приборная шкала имеет 11
равномерных отметок и не является представлением произвольной коллекции Ticks.

Template содержит настоящий PART_Track, Thumb и track buttons. Drag, click-to-position, bounds,
keyboard и snapping исполняет Slider 12.2.1. По умолчанию увеличение — вверх/вправо, reverse
разворачивает его. Up/Right и Down/Left — SmallChange, Page Up/Down — LargeChange, Home/End — bounds.
Cancel сохраняет последнее применённое Value, не откатывает к началу drag.

В 12.2.1 capture loss Thumb завершает drag, но track-button cancellation может оставить private
drag flag Slider. Узкий lifecycle adapter завершает стандартный drag через OnThumbDragCompleted,
освобождает pointer при disable/detach/смене orientation/direction и отписывается от старых parts
при retemplate. Расчёты Value, Click/Command и клавиши не переписаны. После enable старый drag не
возобновляется; захват чужого контрола не освобождается устаревшей ссылкой на pointer.

Automation — унаследованный Slider peer / IRangeValueProvider. Disabled input не меняет Value;
binding/API продолжает работать. Focusable Thumb не добавлен: клавиатурой управляют самим Slider.
Pointer focus без контура, keyboard focus — чёрный. Публичный IsReadOnly не вводился.

`HousingColor` и `CapColor` — bindable `Color?`. Null оставляет исходную палитру Light/Dark;
цвет задаёт основу отдельных освещённых и теневых граней корпуса/колпачка. Свет остаётся сверху
слева в координатах окна при обеих ориентациях. Изменение цвета не затрагивает Slider API,
Value, соседние экземпляры или pointer capture.

## Gallery / пакет / источники

У каждого экземпляра своя геометрия. Fader editor меняет длину 180–380 при поперечнике 92 DIP;
у Lever width 72–144, aspect 1.5. Один visible editor создаётся под выбранный sample: изменение
range не переносит coerced Value старого editor в размер нового образца. Общий view scale
не меняет его Width/Height. Узкое окно использует wrap + вертикальную прокрутку.

Изучены API/реализации именно Avalonia 12.2.1:
[Slider](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Controls/Slider.cs),
[Track](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Controls/Primitives/Track.cs),
[Thumb](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Controls/Primitives/Thumb.cs).
Функциональная структура template использует эти framework contracts; графика оригинальная.
0BSD Visuwhale не меняет MIT Avalonia и лицензии других зависимостей.
