# Текущая проверка — checkpoint 0005

Роль: evidence текущего непубликованного состояния. Предыдущий отчёт сохранён в
[архиве 0004](archive/verification-0004-postci.md); более ранняя история — там же.
Владелец сообщил, что предыдущий hosted CI прошёл. Для текущего HEAD push не выполнялся;
результаты ниже относятся только к локальной машине Windows.

## Реализация и поведение

RockerSwitch наследует ToggleButton: TwoWay IsChecked, Space, Click/Command и toggle automation
проверены. Pointer принимает только выступающую половину: у false верх, у true низ. Нажатие
утопленной половины и отпускание на ней не переключают; capture loss и disable не дают лишний
Click. Визуальная координата наклона непрерывно проходит от одного фиксатора через почти
горизонтальное нажатие к другому. Нативные кадры press/release показали промежуточные положения.
После замечания владельца убраны диагональное освещение плоскостей, яркая нижняя линия,
двойная обводка шва и выступавшие точки оси. Ширина боковых скосов теперь постоянна у оси.
У выступающего края показана боковая грань, у утопленного — узкая контактная тень; их
интенсивность следует за одной координатой наклона. Сохранена полярность: у false поднят верх,
у true — низ. Стык из присланного фрагмента повторно проверен в увеличенной нативной Gallery.
Off/Press/On в 112 и 72 DIP показаны рядом.

LevelMeter — пассивный показ конечного ограниченного Value с внешним PeakValue, без таймера
в библиотеке и без Invoke/RangeValue automation. Gallery timer запускается только при видимой
секции и включённом Live, останавливается при скрытии/закрытии. Два нативных кадра живого
сигнала различаются по значению и свечению.

FaderSlider сохранил Slider/Track/Thumb, обе ориентации и ввод. Nullable HousingColor/CapColor
дают индивидуальные отделки; исходная палитра остаётся при null. Материалы и тени обеих
ориентаций просмотрены в Light/Dark. LensIndicator не менялся.

## Локальные команды — 2026-12-11

| Команда | Результат |
| --- | --- |
| `dotnet restore Visuwhale.slnx --locked-mode` | PASS |
| `pwsh ./eng/test-tooling.ps1` | PASS: 13 route cases; Skeuo materials 29 899 / 30 000 |
| `pwsh ./eng/doc-check.ps1` | PASS: 80 локальных ссылок, owners и бюджеты |
| `pwsh ./eng/test-version.ps1` | PASS: 0.0.0-dev.5 / 0.0.0.0005-dev |
| `dotnet build Visuwhale.slnx -c Release --no-restore` | PASS, 0 warnings/errors |
| `dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests -c Release --no-build` | PASS 57/57, без baseline flag |
| `pwsh ./scripts/test-package.ps1` | PASS: isolated PackageReference consumer, семь templates, Skia frame |

Новые headless baselines `next-light`, `next-dark`, `next-dark-small` обновлены только после
просмотра фактических PNG с `VISUWHALE_UPDATE_BASELINES=1`; затем тесты повторены без флага.
Nupkg description и package script перечисляют все семь контролов.

## Нативные кадры и пределы

Нативная Gallery: `artifacts/screenshots/slice-005/native-Rockers-light-zoom.png` (увеличенный
стык, Off/On), `native-Rockers-pressed-zoom.png`, `native-Rockers-on-zoom.png`,
`native-Rockers-small-pressed-light.png`, `native-Rockers-small-on-light.png`,
`native-Rockers-dark.png`, `native-Rockers-small-pressed-dark.png`,
`native-Rockers-small-on-dark.png`; кадры полного хода `native-Rockers-frame-0..8.png` и
`native-Rockers-release-0..8.png`. Для узкого окна при 150% есть
`native-Rockers-dark-narrow-zoom.png` и `native-Meters-light-narrow-zoom.png`.
Fader/Meter: `native-Faders-light.png`, `native-Faders-dark.png`, `native-Meters-light.png`,
`native-Meters-dark.png`, `native-Meters-live-a.png`, `native-Meters-live-b.png`.
Все пути выше находятся под `artifacts/screenshots/slice-005/` и игнорируются Git.

Headless PNG, PrintWindow captures и пользовательская визуальная приёмка — разные проверки.
Визуальная приёмка владельца остаётся открытой. Системный DPI Windows, внешний screen reader
и другие ОС здесь не проверялись. Commit/push/package publication не выполнялись.
