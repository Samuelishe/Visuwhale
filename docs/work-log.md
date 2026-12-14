# Журнал работ Visuwhale

Факты текущего окна работ; [архив](archive/README.md), [правила](governance.md).


## 2026-12-11 — CI-MATERIAL-004

Исправлен Actions 48760113891: точные routes для Skeuo drawing, Controls.cs и themes. Button/Knob получили индивидуальный MaterialColor, Button лишился hover обводки. Рычагу уменьшено центральное увеличение и выпрямлены риски; nuspec Description перечисляет пять контролов. История verification сохранена в архиве.

Проверка: Locked restore, tooling 11 routes, version, Release build 0/0, tests 50/50 и package consumer PASS. Native Gallery Light/Dark цвета, hover и 9 кадров рычага просмотрены; baselines обновлены явно. Hosted run ещё не повторён; визуальная приёмка, DPI/UIA открыты.

## 2026-12-11 — ROCKER-METER-005

RockerSwitch с активной выступающей половиной, непрерывным наклоном и материалами; пассивный LevelMeter; отделки FaderSlider, Gallery и пакетный потребитель.

Проверка: Headless Light/Dark/size кадры, native Gallery press/release 9 кадров, meter live, keyboard и narrow scale; итоговые локальные команды записаны в verification.

## 2026-12-11 — ROCKER-LIGHT-005

После замечаний владельца rocker переведён на непрерывный знаковый наклон, активную выступающую половину и ровное вертикальное освещение; очищен стык оси без лишнего контура и нижней полосы.

Проверка: Нативные Off/pressed/On 112 и 72 DIP Light/Dark, покадровые press/release и zoom 150% просмотрены; Release 57/57, package consumer 7 templates PASS до записи verification.

## 2026-12-11 — ROCKER-SHADOW-005

Исправлена модель RockerSwitch: постоянная ширина боковых скосов, тень утопленного края и видимый торец поднятого края зависят от непрерывного наклона; сохранена полярность false — поднят верх, true — поднят низ.

Проверка: Нативные Off/pressed/On 150%, девять кадров press/release, 72 DIP Light/Dark и узкое окно 150% просмотрены; locked restore, tooling 13 routes, version, doc-check, Release build, 57/57 tests и package consumer PASS.

## 2026-12-11 — SLICE-006

Added IlluminatedButton and InstrumentNumericUpDown with bindable materials and independent lamp state; added real Gallery samples and nine-template package consumer. Compared Fader lighting across orientations and removed LevelMeter per-value NameProperty notifications.

Проверка: Locked restore, tooling, version, doc-check, Release build, 63/63 tests, nine-template PackageConsumer and native Light/Dark 150% Gallery captures passed; owner visual review and external screen reader remain open.

## 2026-12-14 — CI-006-INPUTS

Diagnosed hosted run 48800612986 snapshot failure as culture-dependent decimal separator: 11 decoded pixels per frame, no material or font raster difference. Pinned NumberFormat per snapshot, uploaded slice-006 inputs artifacts, and retained dimmed IsLit on disabled IlluminatedButton with side-by-side Gallery examples.

Проверка: Reviewed ru-RU/en-US decoded PNGs and native Light/Dark disabled pairs. Locked restore, tooling, doc-check, Release build, 68/68 tests without baseline flag, and nine-template PackageConsumer passed locally; hosted rerun awaits owner push.
