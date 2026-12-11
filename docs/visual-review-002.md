# Gallery и Skeuo — корректировка 0002

Дата: 2026-12-11. Версия 0.0.0.0002-dev, NuGet 0.0.0-dev.2. Визуальная приёмка владельца открыта.
Это evidence текущего прохода; старые gallery-dev-0001 и ранние initial/current кадры не используются.

## Изменения

- AGENTS и Gallery design owner запрещают слоганы, декларации качества и постоянные подсказки
  очевидных действий. Публичные API/automation names при этом сохраняются. В финале любого
  отчёта обязателен английский suggested commit из 1–2 предложений; commit/push делает владелец.
- Убраны рекламный заголовок, описания материалов и постоянные инструкции. Оставлены названия,
  реальные Value/IsOn/IsPressed, состояния и необходимые test controls. Circular drag — tooltip.
- Один редактор выбирает любой из девяти экземпляров и меняет только его размер (72–192 DIPs).
  Размеры соседей и предыдущего выбора сохраняются. View scale (75–150%) не меняет Width/Height.
- Gallery использует нейтральные подложки/акцент Fluent, карточки переносят образцы при узком окне.
  Это host-дизайн, не стиль будущих паков.
- Button: фиксированная рама и углубление отделены от moving face; ход 4 DIP сокращает видимую
  боковую грань с 6 до 2 DIP. Тень движущейся части и вертикальный falloff затенения верхним
  краем гнезда согласованы с ходом. Content движется на те же 4 DIP. Источник света сверху слева.
- Knob: кольцо/лицо и насечка используют одно направление света; brightness канавок зависит
  от нормали. В disabled button/knob нет общей полупрозрачности: матовый менее насыщенный материал
  сохраняет контур, рельеф и положение указателя.
- Линза не переделывалась. Сравнение DrawLens до/после с нормализацией whitespace — совпадение;
  использованный ею старый Metal helper сохранён. Новая световая модель ограничена button/knob.

## Проверки

| Команда | Результат |
| --- | --- |
| dotnet build Visuwhale.slnx | PASS, 0 warnings / 0 errors |
| dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests --no-build | PASS 25/25 без baseline update flag |
| dotnet build Visuwhale.slnx -c Release --no-restore | PASS, 0/0 |
| dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests -c Release --no-build | PASS 25/25 без baseline update flag |
| pwsh ./scripts/test-package.ps1 | PASS pack + isolated PackageReference restore/build + materials/templates + Skia frame |
| pwsh ./eng/test-tooling.ps1 | PASS path/privacy/budget/rotation fixtures, 7 context routes, 3 retrieval queries |
| pwsh ./eng/test-version.ps1 | PASS single version source: 0.0.0-dev.2 / 0.0.0.0002-dev |
| git diff --check | PASS |

25 тестов включают 12 фиксированных Skia-сцен и 13 behavior/Gallery/focus cases. Новые проверки:
индивидуальные размеры через реальные ComboBox/Slider bindings, выбор disabled экземпляра,
смена категории без сброса размеров, независимость View scale, keyboard hold/release, pointer
release outside и stolen capture без команды. Button следует стандартному IsPressed Avalonia:
во время захвата вне кнопки state может оставаться pressed до release; после отмены возвращается.

Последнее уточнение владельца: оранжевый контур удалён полностью. Чёрный контур 1 DIP остаётся
только для :focus-visible (Tab/directional navigation). Pointer click/drag не добавляет контур,
включая повторный клик по уже сфокусированному с клавиатуры контролу. Button/knob явно снимают
:focus-visible на pointer press; knob вызывает Focus(NavigationMethod.Pointer). Default host
FocusAdorner отключён в темах этих двух контролов, чтобы не добавлять вторую рамку.
Четыре focus cases проверяют обе темы/оба контрола реальным вводом: кадр после клика равен
hover-кадру, Tab меняет изображение, повторный клик возвращает изображение без контура.
Чёрный контур на полностью чёрной произвольной подложке может быть неразличим; high-contrast
гарантия не заявлена. Линза не менялась. Checkpoint остаётся 0002: это завершение той же итерации.

Baselines намеренно пересозданы для нового рендера и просмотрены; это не эстетическая приёмка.
Ранний тест ошибочно ожидал снятие IsPressed ещё до release outside; ожидание исправлено по
реальному framework contract. Первая попытка rebuild столкнулась с открытым exe; принадлежащие
этому проходу окна закрыты, финальные сборки прошли без предупреждений о блокировке файлов.

## Свежий native review

Release exe запускался нативно на Windows. `scripts/review-gallery.ps1 -ProcessId <id>` посылает
реальные Win32 mouse/key messages и сохраняет PrintWindow frames. Это координатный review driver
для текущей Gallery, не универсальный UI automation test. Последний проход выполнен после
финальной правки falloff тени; все перечисленные ниже кадры пересняты на этой сборке.

Каталог: `artifacts/screenshots/review-002/`, manifest.json содержит SHA-256 рендера и кадров.

| Проверка | Свежие файлы .png |
| --- | --- |
| Полное окно в обеих темах | light-normal, dark-normal |
| Hover, мышью pressed и возврат после отмены | light-hover, light-held, light-cancelled, dark-held |
| Клавиатурное удержание и отпускание после Tab | light-keyboard-held, light-keyboard-return |
| Keyboard → pointer focus без оранжевого | dark-button-tab-focus, dark-button-pointer-focus, dark-knob-tab-focus, dark-knob-pointer-focus |
| Положения регулятора 0/100 | dark-knob-min, dark-knob-max |
| Button 72/192 DIPs | dark-size-min, dark-size-max, light-button-size-min, light-button-size-max |
| Knob 72/192 DIPs в обеих темах | light-knob-size-min/max, dark-knob-size-min/max |
| Выбор другого образца с сохранением предыдущего | dark-other-sample, light-size-comparison |
| View scale 75/150%, окно 800×740 | dark-view-75, dark-view-150, dark-narrow-75, light-narrow-75 |
| Увеличенные свежие участки | detail-button-dark-normal/held/disabled-3x, detail-button-light-normal/held-3x, detail-knob-dark-active/disabled-3x, detail-knob-light-active-3x |

Просмотрены whole-window frames, min/max размеров, pointer/keyboard hold и 3× nearest-neighbour
фрагменты. Неподвижная рама остаётся на месте при нажатии, боковая грань уменьшается; disabled
сохраняет указатель/ободок. Светлая зона кольца теперь сверху слева, cast shadow — вниз/вправо.
Жёсткий край затенения верхней стенки на промежуточном pressed-фрагменте исправлен вертикальным
плавным falloff; кадры после этого пересняты, актуальный detail-button-dark-held-3x просмотрен.
После исправления focus policy весь native проход повторён на актуальной Release сборке.
3× фрагменты пересозданы и просмотрены, включая detail-button-tab/pointer-focus-3x и
detail-knob-tab/pointer-focus-3x. Manifest обновлён хэшами renderer/controls/theme и PNG;
предыдущие оранжевые кадры не используются как evidence текущего результата.

## Оставшиеся ограничения

- Фиксированные толщины ободков оставляют у knob 72 DIP небольшую лицевую площадь; насечки на
  этом размере мелкие. Это остаётся предметом визуального review, не скрыто успешными тестами.
- Disabled различим по матовости/цвету, но часть насечек в нижней правой тени менее контрастна.
  Полноценный high-contrast/system accessibility theme не заявлен.
- Лица материалов всё ещё процедурные линейные градиенты; естественность эмали и пластики
  требует оценки владельца в живом окне. Дизайн не объявлен принятым.
- В узком окне/при 150% не все карточки видны одновременно; вертикальная прокрутка предусмотрена.
- Системный DPI Windows, внешняя screen-reader/UIA сессия и другие ОС остаются вне этого visual review.
  Hosted CI имеет отдельную историю в GitHub Actions.

Пакет: `artifacts/packages/Visuwhale.Skeuo.Avalonia.0.0.0-dev.2.nupkg`.
SHA-256: `d6f5e15779d8445fc49e04e33d5293561524bb88cfee08713b553ce9964da4b1`.
Индекс Git не изменялся: прежние staged .gitignore/slnx сохранены, остальное untracked.
Полный актуальный status — `artifacts/final-git-status.txt`; исходники — [inventory](file-inventory.md).
