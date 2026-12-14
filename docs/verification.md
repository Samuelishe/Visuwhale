# Текущая проверка — checkpoint 0006

Роль: evidence текущего непубликованного состояния. История 0005 сохранена в
[архиве](archive/verification-0005-postci.md); более ранняя — в его ссылках.

## Исходная точка

Владелец сообщил, что hosted CI коммита `f0610fd` прошёл: Release build, 57/57 тестов,
PackageConsumer с семью шаблонами. Это результат предыдущего коммита. Новый срез локален;
commit, push и публикация не выполнялись.

## CI run 48800612986 и локальное исправление — 2026-12-14

[Hosted Windows run](https://github.com/Samuelishe/Visuwhale/actions/runs/48800612986) завершился
failure: locked restore, tooling, version и Release build прошли; тесты — **60/63**, три падения
`InstrumentInputsSnapshots` (light/dark/small); PackageConsumer был skipped. Шаг upload-artifact
прошёл, но шаблон путей тогда не включал `slice-006/inputs-*.png`. Это результат уже отправленного
коммита, а не новый hosted результат.

Локальное сравнение **декодированных пикселей** baseline и воспроизведения до исправления:
в каждом кадре 11 отличающихся пикселей, только знак `12,50`/`12.50` в области 4×4
(`x=508–511,y=77–80` для light/dark; `x=348–351,y=58–61` для small). Остальной кадр совпал;
различий растеризации шрифта или материала нет. Штатный NumericUpDown берёт NumberFormat
из культуры при инициализации типа, поэтому установка культуры потока уже внутри теста
не меняла формат. Snapshot образцы теперь получают явный ru-RU NumberFormat. При тестовых
культурах ru-RU и en-US новые кадры совпали **пиксель в пиксель**. Три baseline обновлены
после просмотра изменений с явным `VISUWHALE_UPDATE_BASELINES=1` и повторно проверены без флага.
CI теперь загружает `artifacts/screenshots/slice-006/inputs-*.png` при любом исходе теста.

Disabled IlluminatedButton сохраняет IsLit: колпачок не принимает нажатие, приглушённое
свечение остаётся отличимым от Disabled Unlit. Пара просмотрена в headless и нативной Gallery
Light/Dark. Отдельный тест проверяет значение IsLit и разницу центральных пикселей обеих пар.

Локально после исправления: `dotnet restore Visuwhale.slnx --locked-mode` PASS;
`pwsh ./eng/test-tooling.ps1` PASS (16 маршрутов); `pwsh ./eng/doc-check.ps1` PASS (87 ссылок);
`dotnet build Visuwhale.slnx -c Release --no-restore` PASS (0 warnings/errors);
`dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests -c Release --no-build` PASS **68/68**;
`pwsh ./scripts/test-package.ps1` PASS (9 templates, Skia frame). Новый hosted успех до push
владельца не заявляется. Кадры: `artifacts/screenshots/slice-006/native-Illuminated-light.png`,
`native-Illuminated-dark.png`, `inputs-disabled-light.png`, `inputs-disabled-dark.png`.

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
