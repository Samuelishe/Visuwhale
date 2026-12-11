# Приборные контролы — срез 0004

Состояние: реализация готовится к финальной проверке. Визуальная приёмка владельца открыта.

## Реализовано

LeverSwitch : ToggleButton сохраняет IsChecked TwoWay, цикл IsThreeState, Click/Command и
IToggleProvider. Off/On/null соответствуют нижнему/верхнему/центральному положениям. Оригинальные
гнездо, ось, шток, рукоятка и тень отрисовываются отдельным LeverSurface.

FaderSlider : Slider использует реальные Track/Thumb/track buttons. Поддержаны обе ориентации,
reverse, snapping, range, keyboard, capture и inherited Slider automation. Отдельные Channel/Cap
отрисовывают направляющую, тени и подвижную геометрию. Lifecycle adapter закрывает stale drag при
отмене track-button capture в Avalonia 12.2.1. [Контракт](mechanical-controls.md).

Новые ControlThemes находятся в Themes/Mechanical.axaml, подключённом из Skeuo.axaml.
Старый InstrumentSurface.cs не изменён: блик/свечение/форма LensIndicator и отсутствие нижнего
штриха сохранены. Новые поверхности не добавлены в switch старого renderer.

Gallery показывает 16 отдельных экземпляров в пяти категориях. Lever editor управляет шириной,
fader editor — длиной при поперечнике 92 DIP. Новый контент редактора привязан к своему sample;
смена диапазона не переносит coerced size на другой экземпляр. View scale независим.
PackageConsumer содержит пять настоящих классов и проверяет наличие шаблонов и Thumb из nupkg.

## 0BSD и публичный репозиторий

Samuelishe/Visuwhale намеренно публичный; это подтверждено read-only GitHub metadata. Настройки
репозитория, remote, commit/push и публикация пакетов не изменялись. Статусы hosted CI следует
читать в [Actions](https://github.com/Samuelishe/Visuwhale/actions), не выводить из локальной сборки.

LICENSE совпадает с [SPDX 0BSD](https://spdx.org/licenses/0BSD.html) после разрешённой замены
copyright на `Copyright (c) 2026 Samuelishe`; юридическая редакция не добавлялась.
PackageLicenseExpression=0BSD, без PackageLicenseFile/PackageLicenseUrl. Лицензии Avalonia и других
зависимостей сохранены; внешние референсные изображения не включены и не перелицензированы.

## Knowledge tooling

Doc-check не разрешает относительные ссылки внутри immutable work-log копий из их нового
каталога. Их байты не меняются; проверяются SHA, наличие и полнота индекса. Current docs и
archive README продолжают проходить link checks. Fixture реально ротирует журнал с guide.md
ссылкой; negative cases сохраняют отказы для current broken link, tampered archive и missing index.

## Проверки и визуальное review

Итоговые команды, результаты, свежие native captures и ограничения добавляются после финального прохода.
