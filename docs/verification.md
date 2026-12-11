# Текущая проверка — checkpoint 0006

Роль: evidence текущего непубликованного состояния. История 0005 сохранена в
[архиве](archive/verification-0005-postci.md); более ранняя — в его ссылках.

## Исходная точка

Владелец сообщил, что hosted CI коммита `f0610fd` прошёл: Release build, 57/57 тестов,
PackageConsumer с семью шаблонами. Это результат предыдущего коммита. Новый срез локален;
commit, push и публикация не выполнялись.

## Поведение и визуальная проверка

IlluminatedButton наследует Button. IsLit отдельно привязывается и не меняется от Click/press;
Click/Command, Space, Invoke automation и disabled проверены. Подвижный колпачок, неподвижное
гнездо, контактная тень и материалы корпуса/света просмотрены в Light/Dark, обычном и крупном
размере. При press лицо уходит на 5/96 размера вниз, боковая грань сокращается. Цвета
экземпляров изолированы и обновляются привязкой. Нативное pointer нажатие и затем Space
увеличили Click count с 0 до 2 без изменения IsLit.

InstrumentNumericUpDown наследует NumericUpDown 12.2.1 с PART_TextBox/PART_Spinner и
штатным ButtonSpinner. ru-RU `12,50` и `1,50` разбираются; пустое поле даёт null; неверный
промежуточный текст сохраняет прежнее Value, при потере фокуса восстанавливается форматированное
значение. Нативно `12,50abc` оставило Value `12,50`, blur вернул `12,50`, spinner дал `12,75`.
Тестом проверены TwoWay nullable Value, spin из null/на Maximum, read-only, editable части,
RangeValue automation. Поле, каретка, кнопки и корпус просмотрены в Light/Dark, 150% и узком окне.
Null sample выглядит пустым полем; обязательного placeholder контракт не обещает.

FaderSlider: в нативной Gallery сопоставлены вертикальный и горизонтальный с поперечником
92 DIP и одинаковой синей отделкой. Свет фасок, борозды, насечек и колпачка остаётся сверху
слева сцены; пересвета после поворота не обнаружено. Slider/Track/Thumb и значения не изменялись.
LevelMeter: ручной и живой образцы показаны; два кадра живого сигнала различаются. Библиотека
не запускает таймер. Убрано ручное NameProperty notification на каждом Value; peer возвращает
текущее значение по запросу и остаётся пассивным Text без Invoke/RangeValue. Через системный
UIAutomationClient подписка на `NameProperty` живого `LiveMeter` дала **0 событий за 2 с**,
при этом запрошенное Name изменилось с `76,28` до `35,42`. Лавины событий нет; речь Narrator
отдельно не записывалась, поэтому фактические устные объявления не подтверждены.

LensIndicator и рисунок сегментов LevelMeter не менялись. Headless, PrintWindow captures и
визуальная приёмка владельца — разные проверки; последняя остаётся открытой. Другие ОС и
системный DPI не проверялись.

## Локальные команды — 2026-12-11

| Команда | Результат |
| --- | --- |
| `dotnet restore Visuwhale.slnx --locked-mode` | PASS |
| `pwsh ./eng/test-tooling.ps1` | PASS: 16 route cases; skeuo-materials 29 776 / 30 000 |
| `pwsh ./eng/test-version.ps1` | PASS: 0.0.0-dev.6 / 0.0.0.0006-dev |
| `pwsh ./eng/doc-check.ps1` | PASS: 87 локальных ссылок, owners и бюджеты |
| `dotnet build Visuwhale.slnx -c Release --no-restore` | PASS, 0 warnings/errors |
| `dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests -c Release --no-build` | PASS 63/63, без baseline flag |
| `pwsh ./scripts/test-package.ps1` | PASS: PackageReference consumer, 9 templates, numeric parts, Skia frame |

Новые `inputs-light`, `inputs-dark`, `inputs-small` PNG просмотрены из `artifacts/screenshots/slice-006/`
перед явной командой с `VISUWHALE_UPDATE_BASELINES=1`. После неё весь набор тестов повторён
без флага. Nupkg description и README перечисляют девять контролов.

## Нативные кадры

Корень: `artifacts/screenshots/slice-006/` (ignored output). Кнопка:
`native-Illuminated-light-zoom.png`, `native-Illuminated-light-zoom-pressed.png`,
`native-Illuminated-light-zoom-released.png`, `native-Illuminated-dark-zoom-narrow.png`,
`native-Illuminated-keyboard.png`.
Число: `native-Numeric-light-invalid-edited.png`, `native-Numeric-light-invalid-blurred.png`,
`native-Numeric-light-invalid-spun.png`, `native-Numeric-dark-zoom-narrow.png`.
Fader: `native-Faders-light.png`, `native-Faders-dark-zoom.png`.
Meter: `native-Meters-dark-zoom-narrow.png`, `native-Meters-live-a.png`,
`native-Meters-live-b.png`. Все перечисленные кадры сняты с версии 0006.
