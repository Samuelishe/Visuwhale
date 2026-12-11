# Проверка вертикального среза

## LeverSwitch material review — 2026-12-11

Рисунок LeverSwitch переработан: корпус, посадочная фаска и отверстие неподвижны; шарнир,
объёмный стержень и рукоятка с боковой гранью движутся от одной drag координаты. Передняя
кромка перекрывает стержень, контактная тень и отражения зависят от положения. Введены
`HousingColor` и `MetalColor`; Gallery показывает равные 100×150 Off/Neutral/On, три материала,
72/144 DIP, disabled и смену основного экземпляра через binding. FaderSlider/LensIndicator не
переделывались.

Windows Gallery: `artifacts/screenshots/lever-review/light-default-final.png` и
`dark-default-final.png` просмотрены целиком; 3× фрагменты states/materials/sizes просмотрены.
`dark-warm-final.png` показывает смену цвета главного экземпляра во время работы при неизменных
соседних. Серия `dark-drag-strip.png` собрана из native PrintWindow frames при последовательных
mouse move событиях по 2 DIP с паузой 80 мс; `dark-drag-released.png` показывает фиксированный
On после отпускания. Это проверка живого Windows окна через native mouse messages, не ручная
визуальная приёмка владельца. Новые Skia baselines обновлены только с явным
`VISUWHALE_UPDATE_BASELINES=1` после просмотра фактических кадров; затем тесты повторены без флага.

Финальный `dotnet build Visuwhale.slnx` — PASS, 0 warnings/errors; `dotnet test
tests/Visuwhale.Skeuo.Avalonia.Tests --no-build` — PASS 48/48 без update flag;
`pwsh ./scripts/test-package.ps1` — PASS, dev.4 и независимый consumer; `pwsh
./eng/doc-check.ps1` — PASS. Шесть просмотренных baselines совпадают по SHA с новыми кадрами.
`git diff --check` сообщает ранее существовавшие blank-line-at-EOF в других правках дерева.
Коррекция перспективы: центр крупнее крайних положений. В живой Gallery просмотрены
9 кадров Light/Dark и 3× фрагмент: `artifacts/screenshots/lever-review/center-perspective-*.png`.
Шесть baselines обновлены после просмотра с явным флагом.
Визуальная приёмка владельца, системный DPI и внешний screen reader остаются открытыми.

## LeverSwitch drag — 2026-12-11

Рычаг при зажатом drag теперь рисует непрерывное промежуточное положение, коротко замедляется
у фиксаторов и меняет `IsChecked` по порогам с гистерезисом. На отпускании рисунок встаёт
в фиксированное положение; `Click`/`Command` после drag не срабатывают. FaderSlider и LensIndicator
не менялись.

`dotnet build Visuwhale.slnx` — PASS, 0 warnings/errors. `dotnet test
tests/Visuwhale.Skeuo.Avalonia.Tests` — PASS 46/46: непрерывный ряд отрисованных кадров,
пороговый возврат, отпускание и отсутствие лишнего Click. Существующие Skia baselines прошли
без обновления. `pwsh ./scripts/test-package.ps1` — PASS, package consumer из dev.4 и Skia frame.
`pwsh ./eng/doc-check.ps1` — PASS.

В запущенной Windows Gallery выбран `Lever / Three state`; в native окно переданы 41 mouse move
событие с шагом 2 DIP и паузой 80 мс при зажатой левой кнопке. PrintWindow captures
`artifacts/lever-live-*.png` показывают несколько промежуточных положений и false → null → true;
после отпускания проверен верхний фиксатор. Это native message driven проверка живого окна,
но не ручная визуальная приёмка владельца. Системный DPI и внешний screen reader не проверялись.
`git diff --check` сообщает только ранее существовавшие blank-line-at-EOF в других файлах;
затронутые здесь файлы таких ошибок не добавили.

Текущий срез 0004: [LeverSwitch / FaderSlider](../slice-004.md). Предыдущие результаты ниже относятся
к своим локальным версиям. Репозиторий Samuelishe/Visuwhale публичный; 0BSD выбрана владельцем.

## LED cleanup 0003 — 2026-12-11

По скриншоту владельца удалён единственный нижний декоративный DrawLine в DrawLens.
Сравнение renderer до/после показывает только удаление этой строки: верхний блик, свечение,
цвет, ободок и геометрия сохранены. API и поведение не менялись. Checkpoint — 0.0.0.0003-dev.

`dotnet build Visuwhale.slnx` и Release build — PASS, 0 warnings/errors; tests Debug/Release —
25/25 PASS. 12 Skia baselines явно обновлены, затем тесты повторены без update flag.
`pwsh ./scripts/test-package.ps1` — PASS, isolated consumer и новый 0.0.0-dev.3.nupkg.
SHA-256 пакета: `b84496784b70c1d533da235f01eb7289a487d71cdac75a49afdd13a1f6692b8c`.

Native Release Gallery запущена; свежие Light/Dark кадры и 3× фрагмент просмотрены.
Файлы: `artifacts/screenshots/lens-cleanup/light.png`, `dark.png`, `led-light.png`, `led-dark-3x.png`.
Нижних штрихов нет у зелёной/янтарной включённой и выключенной линзы. Полная визуальная приёмка
владельца, системный DPI и внешняя UIA остаются открытыми. Git index сохранён, commit/push не выполнялись.

## Предыдущие проходы

Текущий результат после замечаний владельца: [Gallery/Skeuo checkpoint 0002](../visual-review-002.md).
Ниже сохранено evidence первого прохода 0001; его снимки не доказывают рендер 0002.

Дата: 2026-12-11. Windows 10.0.26300 / win-x64, SDK 10.0.405, Avalonia 12.2.1.
Это локальное evidence, не визуальная приёмка владельцем. История hosted CI — в GitHub Actions.

## Реализовано и решения

Три реальных класса: MechanicalButton : Button, RotaryKnob : RangeBase, LensIndicator :
TemplatedControl. [API](../controls.md), [границы/ADR](../architecture.md), [дизайн](../design/skeuo.md).
Library владеет compiled themes/materials/drawing; Gallery — host. Core не создавался.
Knob после замечания владельца использует круговой incremental gesture, не vertical drag.
Исправленный блик Lens оставлен без дальнейших изменений по последней инструкции владельца.

## Выполненное до финального RAG/versioning прохода

| Команда | Результат |
| --- | --- |
| git status --short; git remote -v; чтение slnx/файлов; dotnet --info; dotnet --list-sdks | Пустой slnx, master, remote отсутствует; staged .gitignore/slnx сохранены; SDK 10.0.405 |
| dotnet build Visuwhale.slnx | PASS, 0 warnings / 0 errors |
| dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests | PASS 11/11, включая 4 fixed Skia snapshots |
| dotnet build Visuwhale.slnx -c Release --no-restore | PASS, 0/0 |
| dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests -c Release --no-build | PASS 11/11 |
| dotnet restore Visuwhale.slnx --locked-mode | PASS |
| pwsh ./scripts/test-package.ps1 | PASS: pack, isolated PackageReference restore/build, 3 templates/material dictionary, rendered frame |
| git check-ignore -v output/IDE/env examples | PASS; bin/obj/artifacts/.idea/.env исключены |

Версия этих первых package checks была локальной 0.1.0-preview.1. Владелец затем изменил правила;
текущий source — Version.props, пакет 0.0.0-dev.1. Итоговый проход ниже должен относиться к нему.

## Визуальные проверки

Нативная Gallery запущена и получены PrintWindow captures. Через Win32 mouse messages проверены
нажатие (счётчик команды 0→1), circular drag (42→100), Light→Dark, выбор Lens category,
размер окна 1176×859→920×740 и view-scale. Снимки открыты для просмотра. Headless consumer
и native PackageConsumer также запускались; package-consumer.png просмотрен.

Артефакты (ignored): artifacts/screenshots/ — fixed light-normal, light-pressed, dark-on,
dark-disabled; gallery-message-pressed/dark, gallery-native-circular/lenses/resized-scale,
gallery-final-light, package-consumer, package-consumer-native и detail-3x.
Baselines для Git: tests/Visuwhale.Skeuo.Avalonia.Tests/Baselines/*.png.
Nupkg: artifacts/packages/; ZIP listing: artifacts/package-contents.txt. Runtime XAML embedded
в lib/net10.0/Visuwhale.Skeuo.Avalonia.dll; исходников/Gallery/design в runtime package нет.

Первый просмотр выявил неправильный ARGB блик линзы, исправлен до сохранения актуальных baseline.
Raw AssetLoader.Exists оказался неправильной проверкой compiled AXAML; consumer теперь проверяет
разрешённые templates/material dictionary и фактический Skia frame. Полная повторная загрузка
всех desktop dependencies в чистый кэш задерживалась; pack script повторно использует только
third-party cache, никогда старую Visuwhale package identity.

## Границы и открытые пункты

- Внешняя screen-reader/UIA session, системные DPI Windows, другие ОС не проверены.
- In-process peers проверены: Button framework Invoke, knob Slider/IRangeValueProvider,
  lens Text+On/Off без Toggle/Invoke. Notifications предусмотрены, внешние объявления не доказаны.
- Снимки сравниваются byte-exact на pinned Windows/Skia; перенос baselines на другую платформу
  требует анализа, не автоматического принятия новых PNG.
- Материалы процедурные; естественность блика/кромки и визуальная зрелость требуют review владельца.
- GitHub workflow и hosted результаты проверяются в Actions; публичность репозитория и 0BSD
  зафиксированы в текущем срезе. NuGet-публикация не выполняется этим workflow.
- RAG — локальный lexical retrieval + exact owners; не vector database и не semantic dependency proof.

## Итоговый проход

После Version.props (0.0.0-dev.1) и RAG tooling:

| Команда | Фактический результат |
| --- | --- |
| dotnet build Visuwhale.slnx | PASS, 0 warnings / 0 errors |
| dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests | PASS 11/11 |
| dotnet restore Visuwhale.slnx --locked-mode | PASS |
| dotnet build Visuwhale.slnx -c Release --no-restore | PASS, 0/0 |
| dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests -c Release --no-build | PASS 11/11, baseline update flag отсутствует |
| pwsh ./scripts/test-package.ps1 | PASS; Visuwhale.Skeuo.Avalonia.0.0.0-dev.1.nupkg, consumer без ProjectReference, resource/template checks и PNG |
| pwsh ./eng/test-version.ps1 | PASS: package 0.0.0-dev.1, display 0.0.0.0001-dev из одного Version.props |
| pwsh ./eng/test-tooling.ps1 | PASS: containment/private Windows paths/ADS/Git exclusions, insufficient budget, deterministic plan, dry-run, Unicode LF, byte-exact archive и запрет повторных ID в active/archive |
| pwsh ./eng/context-eval.ps1 (через test-tooling) | PASS 6 exact routes и 3 retrieval queries; archive/private/generated не попали в default index |
| pwsh ./eng/context-index.ps1 | PASS: ignored artifacts/rag/index.json |
| pwsh ./eng/doc-check.ps1 | PASS: owners/routes/budgets/local target links/archive hashes; anchors/external URLs не проверяются |
| git diff --check | PASS; текстовые LF attributes заданы без изменения глобальной Git config |

Release Gallery новой версии запускалась отдельно; gallery-dev-0001-light/dark.png сохранены.
Светлый и тёмный material canvas, version badge и фокус просмотрены, enlarged detail-3x.png
также открыт. Последующая упаковочная правка добавила самостоятельный PACKAGE_README.md вместо
ссылок из root README на отсутствующие в NuGet docs; pack/consumer после неё повторно PASS.

Self-review: поведение кнопки остаётся framework-owned; user changes/staged index сохранены;
в пакете нет Gallery/design/source; обязательные RAG owners не вытесняются рейтингом, история
не выдаётся за current state. Новых известных блокирующих функциональных дефектов не выявлено;
дизайн остаётся кандидатом, перечисленные DPI/UIA/platform ограничения открыты.

Последний visual review обнаружил тёмную надпись AUX в Dark: default ink в основном словаре
перекрывал theme dictionary. Fallback перенесён в ThemeDictionaries/Default. В существующий
theme/lifecycle test добавлена проверка фактического изменения Foreground, не только варианта темы.
После исправления Debug/Release build 0/0, tests 11/11 и pack/consumer вновь PASS. Нативный
gallery-dev-0001-dark-fixed.png открыт: AUX светлый, контраст восстановлен. Блик Lens не менялся.

Git: master, remote отсутствует; `AM .gitignore`, `AM Visuwhale.slnx`, остальные deliverables — `??`.
Исходный index по-прежнему содержит только два первоначально staged файла. .idea/output/cache
исключены; ничего не добавлялось в index, не коммитилось и не публиковалось. Полный status snapshot —
ignored artifacts/final-git-status.txt. Старый непубликованный preview nupkg может оставаться в artifacts
как след этой рабочей итерации; актуальный пакет — 0.0.0-dev.1.

Полный список deliverable файлов: [file-inventory](../file-inventory.md).

Финальный SHA-256 nupkg: 5b4846ed71c6b0b76bdb41bf0a9f6bc9f4cfe494ee0b1adebbcbba4f4068c7d8
