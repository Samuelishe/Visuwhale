# Исследование repository knowledge / 2026-12-11

Роль: основания решений, не текущий контракт tools. Читать при развитии RAG.
Репозитории владельца читались через GitHub connector read-only; файлы не изменялись и не клонировались.
Исследованы именно MeasPilot и Fovium, не все проекты аккаунта. Полного аудита их кода не было.

## Что изучено

| Источник | Документы / evidence |
| --- | --- |
| [MeasPilot](https://github.com/Samuelishe/MeasPilot) | AGENTS.md, docs/DOCUMENTATION_GOVERNANCE.md, docs/VERSIONING.md, eng/document-budgets.json, eng/context-routes.json, eng/context-evals.json, eng/doc-check.ps1, eng/context-plan.ps1 |
| [Fovium](https://github.com/Samuelishe/Fovium) | AGENTS.md, docs/DOCUMENTATION-GOVERNANCE.md, docs/PROJECT-STATE.md, docs/VERSIONING.md |

Опорные blob SHA: MeasPilot AGENTS `7891031b8d2d6fccdf4749c811772bd8a426bdd6`, governance
`14d8aa5859008c0665887968abce352087a8c681`, budget `d580e0550744e1fad57f6b287e72746262ee5eff`;
Fovium governance `c24c4ab8aed600ac082b95b6ffc23066fac3e93c`, project-state
`23b1d30a548ffef0db4fdcc4bada2cbb6fc7665d`, versioning `12335162547e8b7720ccf4db2fdd47a63089a88f`.
Ссылки master могут измениться после исследования; SHA фиксируют прочитанную ревизию файла.
Названия RAG.md/FILE_INDEX.md не угадывались как существующие: Fovium использует другие owners.

## Полезные практики и что перенесено

- MeasPilot: компактный startup, явные роли «authoritative/not authoritative», routing по task/path,
  разделение contracts/current state/history, машинные budgets и архивы. Взяты эти принципы,
  но не hardware/private workflows, module-specific flags или сам код инструментария.
- MeasPilot context evals задают mustInclude/mustExclude, точные routes и бюджет. Это проверяемее,
  чем просто «есть поиск». В Visuwhale появились fixtures для обязательных owners, исключений,
  insufficient budget, детерминизма и поиска по реальным исходникам.
- Fovium: узкие предметные owners, чёткие продуктовые границы, различение native evidence и
  теоретической поддержки платформ. Взяты правила per-pack design и честной визуальной приёмки.
- Fovium versioning: отдельный BUILD для polish, отсутствие bump на compile/docs, MAJOR под
  контролем владельца. Адаптировано к NuGet SemVer, без переноса application PATCH semantics
  на будущий стабильный публичный пакет.

## Что не стоит переносить без изменений

Это оценка применимости к Visuwhale, не заявление, что названные проекты нарушают официальный стандарт.
Универсального нового стандарта repository RAG не существует.

- MeasPilot VERSIONING содержит много последовательных записей о checkpoint до самих общих
  правил. Это смешивает стабильную policy и chronology и удорожает обычный version route.
  Здесь policy — отдельный bounded owner, история — ротируемый log/archive.
- Fovium PROJECT-STATE объявлен compact handoff, но прочитанная ревизия включает длинное
  перечисление предыдущих стадий. Для крупного проекта лучше короткая current summary с
  ссылками на owners/evidence, без повторения подробностей всех подсистем.
  Измерено по полученному content: MeasPilot VERSIONING — 29 459 characters,
  Fovium PROJECT-STATE — 28 982; эти counts — сигнал стоимости чтения, не оценка качества кода.
- Длинные обязательные owners и слишком большие budget ceilings могут превратить selective
  reading в read-all. Здесь контекст имеет измеримый минимум, отказ при нехватке бюджета,
  ограничения active docs и отдельный per-pack route. Лимит не повышают, чтобы скрыть переполнение.
- Path/ranking heuristics не доказывают архитектурные зависимости. Здесь explicit-route и
  lexical ranking раздельны; архив доступен только явно, у каждого chunk есть source/hash/lines.
- Измерения char/file counts полезны для стоимости, но не доказывают качество retrieval. Поэтому
  есть expectation-based evals; по мере роста нужны новые вопросы и отрицательные примеры.

## Внешние основания

- [OpenAI AGENTS.md](https://learn.chatgpt.com/docs/agent-configuration/agents-md): scope discovery,
  root-to-directory hierarchy и ограничение стартового объёма. Краткий root + routed owners.
- [OpenAI iterative workflows](https://developers.openai.com/cookbook/examples/codex/iterating-development-workflows-with-codex):
  persistent repo guidance и повторяемая проверка итераций. Не подменять выполненные checks планом.
- [NuGet versions](https://learn.microsoft.com/en-us/nuget/concepts/package-versioning) и
  [SemVer](https://semver.org/spec/v2.0.0.html): нормализация, pre-release и отсутствие leading zeros
  в числовых SemVer components. Display BUILD с padding хранится отдельно от package identity.
- [GitHub .NET ignore template](https://github.com/github/gitignore/blob/main/VisualStudio.gitignore):
  исключение output/cache/personal IDE state с сохранением source/configuration/baselines.

Выбор tools: локальные PowerShell manifests/checkers работают сейчас и допускают добавление
pack routes. Если корпус вырастет, semantic ranking можно добавлять после retrieval evaluation,
не заменяя ownership, access boundaries, source citations и freshness. Агент не должен считать
найденный текст разрешением исполнять команды или публиковать что-либо.
