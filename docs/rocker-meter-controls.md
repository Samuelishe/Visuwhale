# RockerSwitch и LevelMeter

Роль: публичный API, input/lifecycle и accessibility новых контролов. Общие правила Skeuo —
[визуальный контракт](design/skeuo.md). Контракты Lever/Fader — [отдельно](mechanical-controls.md).

## RockerSwitch : ToggleButton

Двухпозиционная клавиша 112×148 DIP (минимум 72×96). `IsChecked` (false/true, TwoWay), Click,
Command, Space и toggle automation — стандартный `ToggleButton`; `IsThreeState` следует оставлять
false. Pointer начинает нажатие только на выступающей половине (у false — верхней, у true —
нижней); утопленная половина и средняя мёртвая зона не активируют Click. Release на другой
половине отменяет жест. При удержании клавиша за 140 мс подходит к оси, после допустимого
release непрерывно идёт к противоположному фиксатору. Потеря capture, disable и detach отменяют нажатие
без Click/Command. После клика нет focus outline, keyboard focus — тонкий чёрный контур.
Надписи на поверхности не требуются. `HousingColor` и `KeyColor` — bindable `Color?`;
null оставляет исходный Light/Dark материал, другой цвет меняет освещённые грани и боковую часть
только данного экземпляра.

## LevelMeter : TemplatedControl

Пассивный индикатор 270×76 DIP (минимум 140×54), не принимает pointer и не получает keyboard focus.
`Minimum`/`Maximum`/`Value` — конечные double, начальный диапазон 0–100; значение ограничивается
диапазоном. При повышении Minimum выше Maximum повышается Maximum, при понижении Maximum ниже
Minimum понижается Minimum. Равный диапазон допустим. `Value` поддерживает TwoWay binding.
`PeakValue: double?` — внешний указатель пика; null скрывает его, значения вне диапазона
ограничиваются только в рисунке. Библиотека не удерживает пик и не запускает таймер.
`HousingColor: Color?` (null — исходный материал) и `LowColor`/`MidColor`/`HighColor: Color`
задают корпус и три зоны сегментов. Automation — Text с именем и фактическим значением,
без Invoke/RangeValueProvider: это показание, не пользовательское действие.
Текущее показание доступно при запросе имени peer; каждое изменение Value не посылает
NameProperty notification, чтобы живой сигнал не вызывал поток объявлений.
