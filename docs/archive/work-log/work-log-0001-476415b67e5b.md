# Журнал работ Visuwhale

Факты текущего окна работ; [архив](archive/README.md), [правила](governance.md).

## 2026-12-11 — SLICE-001

Созданы independent Skeuo library, Windows Gallery, headless/Skia tests и отдельный PackageReference
consumer. SDK 10.0.405 и Avalonia 12.2.1 проверены восстановлением/сборкой. Исходные staged файлы
сохранены, remote отсутствует. Собственные DrawingContext материалы, чужая графика не копировалась.

Проверка: 11 tests PASS в Debug/Release до последующего RAG/versioning этапа; pack/consumer PASS.
Нативные captures просмотрены; это не визуальная приёмка владельца, DPI/внешняя UIA открыты.

## 2026-12-11 — INPUT-001

По обратной связи vertical drag заменён круговым с incremental angle, seam unwrapping, central
dead zone и capture cancellation. Проверены actual pointer input, bounds, parent-disable и stolen capture.
Блик линзы скорректирован ранее; по последней инструкции владельца больше не меняется.

## 2026-12-11 — KNOWLEDGE-001

Изучены AGENTS/governance/versioning и tools manifests MeasPilot/Fovium через GitHub read-only.
Добавляются bounded ownership/routes/evals, coding и pack-specific design, work-log rotation.
Маркировка PREVIEW 0.1 отклонена владельцем; введён Version.props, display 0.0.0.0001-dev,
NuGet 0.0.0-dev.1. Публикаций и коммитов не было. Итоговая проверка нового состояния — verification.

## 2026-12-11 — VERIFY-001

Завершён локальный checkpoint 0.0.0.0001-dev: circular knob, independent NuGet consumer, правила coding/design/versioning, selective RAG и rotation tools. Блик Lens оставлен по инструкции владельца. Изучены MeasPilot/Fovium; выводы и источники записаны.

Проверка: Debug/Release build 0/0; 11/11 behavior+Skia tests; pack/consumer 0.0.0-dev.1 PASS; 6 context routes, 3 retrieval cases и adversarial/rotation fixtures PASS. Визуальная приёмка владельца, OS DPI, external UIA и GitHub run не выполнены.

## 2026-12-11 — VERIFY-002

Final native review выявил AUX с тёмным Foreground в Dark. Default ink перенесён в ThemeDictionaries/Default; тест проверяет actual Foreground. Блик Lens не менялся. Development identity остаётся прежней: это завершение того же непубликованного checkpoint.

Проверка: Повторные Debug/Release builds 0/0, tests 11/11, pack/consumer 0.0.0-dev.1 PASS. gallery-dev-0001-dark-fixed.png просмотрен, AUX читаем.

## 2026-12-11 — GALLERY-002

Checkpoint 0002: удалены слоганы/постоянные инструкции; отдельный размер каждого образца с общим View scale; спокойный служебный акцент. Button разделён на раму/гнездо/подвижное лицо, согласованы ход и тени; button/knob disabled непрозрачны. Линза сохранена. В AGENTS закреплены UI copy и обязательный английский suggested commit без commit/push.

Проверка: Debug/Release 0 warnings/errors; 19/19 tests, включая 10 Skia scenes; pack/consumer 0.0.0-dev.2 PASS; 7 RAG routes/3 queries и version checks PASS. Native Win32 review, новые full frames/3x crops в review-002. Визуальная приёмка, OS DPI и external UIA открыты.

## 2026-12-11 — FOCUS-002

Завершение checkpoint 0002 по последнему замечанию владельца: удалён оранжевый IsFocused contour. Чёрный keyboard-only контур управляется :focus-visible; pointer press снимает его даже у уже сфокусированного контрола. Knob использует NavigationMethod.Pointer. Линза и остальные готовые правки Gallery сохранены.

Проверка: Debug/Release build 0/0; 25/25 tests, включая 4 focus image/input cases и 12 Skia scenes; pack/consumer 0.0.0-dev.2 PASS. Native Tab→pointer, hold/release, Light/Dark, размеры/масштаб пересняты; свежие 3x crops просмотрены. Визуальная приёмка владельца открыта.

## 2026-12-11 — LENS-003

По новому скриншоту владельца удалён единственный нижний горизонтальный декоративный штрих DrawLine у LensIndicator. Верхний блик, glow, материал и ободок не менялись; button/knob и Gallery поведение сохранены. Правило записано в AGENTS/design. Один корректирующий checkpoint 0003, без MINOR/PATCH bump.

Проверка: Debug/Release build 0 warnings/errors, tests 25/25; 12 baselines явно обновлены и затем проверены без update flag; pack/consumer 0.0.0-dev.3 PASS. Native Light/Dark LED frames и 3x fragment просмотрены в artifacts/screenshots/lens-cleanup. Commit/push не выполнялись.

## 2026-12-11 — LEVER-004

LeverSwitch получил непрерывное положение при drag, фиксаторы с гистерезисом и подавление Click после drag. FaderSlider и линза сохранены.

Проверка: Build 0/0; tests 46/46; package consumer PASS; doc-check PASS; native Gallery: 41 mouse move с шагом 2 DIP и паузой 80 мс, промежуточные кадры и фиксация после release просмотрены. Приёмка владельца открыта.

## 2026-12-11 — LEVER-MATERIAL-004

Перестроен рисунок LeverSwitch: неподвижная посадка, шарнир, стержень и объёмная рукоятка с перекрытиями, тенями и светом от положения. Добавлены bindable HousingColor/MetalColor, Gallery сравнения состояний, материалов и размеров.

Проверка: Финальные build 0/0, tests 48/48 без update flag, package consumer PASS, doc-check PASS. Шесть baselines явно обновлены и просмотрены; native Gallery Light/Dark, 3x states/materials/sizes, смена цвета по binding и медленный drag просмотрены. Визуальная приёмка владельца открыта.

## 2026-12-11 — LEVER-DEPTH-004

Исправлена перспектива LeverSwitch: видимая рукоятка максимальна в центре дуги и плавно уменьшается к обоим крайним фиксаторам; глубина боковой грани и контактная тень следуют тому же параметру.

Проверка: В живой Gallery просмотрены 9 кадров Light и 9 Dark с шагом 10 DIP между снимками и 80 мс между mouse move; 3x край/центр/край просмотрен. Build 0/0, tests 48/48 после явного обновления шести baselines, package consumer PASS. Визуальная приёмка владельца открыта.
