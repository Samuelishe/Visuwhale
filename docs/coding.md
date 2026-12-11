# Правила кодирования

Роль: качество C#/AXAML, тестов и инженерных скриптов. Читать перед изменением кода.
Конкретные публичные контракты принадлежат [controls.md](controls.md), границы — [architecture.md](architecture.md).

## Структура и читаемость

- Один ответственный тип/модуль на понятную область; отделять contract, input, drawing и host.
  Не создавать speculative abstractions/Core и не дублировать framework semantics.
- C# — nullable enabled, явные инварианты, понятные имена, guard clauses, bounded resources.
  Не использовать null-forgiving без установленного инварианта. Не подавлять предупреждения глобально.
- Применять .editorconfig; многострочные ветви/методы оформлять читаемо, не сжимать в одну строку.
  Комментарий объясняет причину/ограничение, не пересказывает операцию. Публичные свойства,
  исключения и нестандартные жесты документировать. Общение/новые предметные документы — по-русски;
  API, framework terms, идентификаторы и цитируемые имена файлов — на английском.
- Возвращать явные результаты там, где ошибка ожидаема. Не проглатывать исключения и не
  скрывать дефект широким catch. Диагностика не содержит секретов/локальных приватных данных.
- Async только там, где есть I/O/ожидание. Не блокировать UI thread, не запускать фоновые задачи
  без owner/cancellation. Не вводить service locator ради небольшого набора контролов.

## Avalonia и математика

- StyledProperty/DirectProperty по реальной модели; сохранять binding через SetCurrentValue
  при пользовательском вводе. Проверять TwoWay в обе стороны, bounds, NaN/Infinity и нулевой range.
- Настраиваемые публичные параметры проверять на конечность и допустимый диапазон. В геометрии
  учитывать маленькие/непрямоугольные размеры и DPI; не смешивать screen pixels и DIPs.
- Pointer capture освобождать при release/loss/disable/read-only/detach; не возобновлять старый
  жест после повторного enable. Центр углового жеста не должен создавать неопределённое направление.
- У подписок, bitmap, stream, timer и native handle есть явный owner и симметричное освобождение.
  Render не меняет модель и не выполняет I/O, не создаёт таймеры, не читает сеть.
- Command/Click у Button стандартные. Lens остаётся passive. Focus, automation role/state и
  keyboard semantics — часть контракта, не декоративная задача.
- Library не ссылается на Gallery. XAML темы/ассеты принадлежат пакету. Прямой Skia/native API —
  только после обоснования и проверки lifecycle; не ради обхода обычного DrawingContext.

## Тестирование и инструменты

- Проверять наблюдаемое поведение реальным headless input; не тестировать формулу её копией.
  Cover binding, lifecycle, focus, capture, boundaries и theme resolution. Фикстуры детерминированы.
- Снимки проверяют регрессии, не эстетическую приёмку. Baseline обновлять явно и просматривать.
  Для визуальных изменений нужны live/captured evidence; внешнюю UIA-проверку не подменять peer test.
- Сначала focused checks, затем один полный frozen-state build/test/package checkpoint.
  После финального изменения повторить затронутые проверки; не выдавать старую сборку за новую.
- PowerShell: strict mode, ErrorActionPreference=Stop, проверка LASTEXITCODE, literal paths,
  проверка containment перед файловыми операциями. Не использовать shell-string eval.
- RAG/build-tools вне runtime. Изменение tools требует fixtures: invalid paths, budget overflow,
  archive preservation, deterministic output, private/generated exclusions и expected retrieval.
- До передачи: diff/status, warnings, документированный API, точные команды и ограничения.
  Не увеличивать лимиты документации, не менять тест на бессодержательный ради зелёного результата.
