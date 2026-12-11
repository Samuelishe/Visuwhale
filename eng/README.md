# Инструменты знаний

PowerShell 7; без внешнего сервиса/пакетов. Выполнять из корня. Tools вне runtime и NuGet.

```powershell
pwsh ./eng/repo-baseline.ps1
pwsh ./eng/context-plan.ps1 -Task UI -Path src/Visuwhale.Skeuo.Avalonia/Drawing/InstrumentSurface.cs -BudgetChars 30000
pwsh ./eng/context-plan.ps1 -Task Versioning -Path Version.props -Json
pwsh ./scripts/project-context.ps1 -Query 'PointerAngle capture' -Top 4
pwsh ./scripts/project-context.ps1 -Query 'old checkpoint' -IncludeArchive -Json
pwsh ./eng/context-index.ps1
pwsh ./eng/doc-check.ps1
pwsh ./eng/context-eval.ps1
pwsh ./eng/test-tooling.ps1
pwsh ./eng/test-version.ps1
pwsh ./eng/rotate-work-log.ps1
pwsh ./eng/work-log.ps1 -Id FIX-002 -Summary 'Краткое изменение' -Validation 'Команда, результат и ограничения'
```

Plan: обязательные startup/task/path owners, exact-route evidence, normalized character cost и
SHA-256 файлов. Малый budget — ошибка с требуемым минимумом, без вытеснения обязательных правил.
Query: whole-token TF/IDF ranking, camel-case splitting, детерминированный порядок, path/line/hash
citations. Подстрока rag в storage не считается совпадением. Нет stemming/semantic embeddings;
синонимы ищите отдельными запросами, owners берите из plan. Это не доказательство dependency graph.

Index: ignored artifacts/rag/index.json, SHA content, line ranges, normalized text, history flag.
Он не читается автоматически при поиске: query строит свежий индекс, stale cache не влияет на выдачу.
Gitignore + разрешённые расширения + явные exclusions + запрет junction/symlink защищают границы.
Предметные private roots не индексируются даже если случайно tracked. Не добавлять secrets в docs.

Doc-check проверяет owner/path existence, локальные Markdown target paths, budgets и archive hashes.
Fenced code, внешние URL и fragment IDs не проверяются; external links не скачиваются.
Context-eval проверяет семь task routes и три lexical queries. Test-tooling добавляет adversarial
path/budget/privacy fixtures, repeatability и byte-exact rotation в ignored artifacts с пробелами в пути.
Fixtures сохраняются для диагностики. CI вызывает checker/evals/tooling tests, не меняя документы.

Work-log append ротирует старый файл до превышения manifest budget; rotate без -Apply — dry-run.
Native Gallery review: `pwsh ./scripts/review-gallery.ps1 -ProcessId <id>` на уже запущенной
свежей Release Gallery. Это Windows coordinate driver текущей компоновки; сохраняет кадры в
artifacts/screenshots/review-002, не запускается в CI и не заменяет headless assertions/owner review.
Архивирование не выполняется при обычном query/check. Это последовательные developer tools,
не поддерживающие конкурентных писателей в один журнал. При прерывании проверяйте архив/индекс
перед повтором: исходник копируется до замены, существующий archive никогда не перезаписывается.
