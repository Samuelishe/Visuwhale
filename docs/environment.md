# Environment and repository hygiene

Required: .NET SDK 10.0.405 (global.json, rollForward disabled), PowerShell 7 for scripts.
Native target: Windows 11. All projects target net10.0. Avalonia family is centrally pinned at
12.2.1, including Headless and Skia. Avalonia 12 Headless.XUnit depends on xunit.v3 3.2.2;
the tests use that version, VS runner 3.1.4 and Microsoft.NET.Test.Sdk 17.14.1.
Main-project packages.lock.json files pin transitive dependencies; CI uses --locked-mode.
The local consumer deliberately has no lock file because its development package is rebuilt in
place during development. Never publish two different packages with the same released version.

NuGet.Config explicitly selects nuget.org for normal restore. Package test generates its own
ignored configuration: Visuwhale.* mapped to the local feed, other dependencies to nuget.org.
Fresh per-run repository-local caches prevent stale Visuwhale packages from hiding defects.
Only already-restored third-party packages are copied into that cache to avoid redownloading
native backends. The Visuwhale package is never copied from any previous cache.
Network is required for restore only. Runtime assets are embedded in the library.

Ignored: IDE state, bin/obj, artifacts, packages, package caches, test logs, coverage and local
credentials. Versioned: .editorconfig, SDK/central package configuration, source, docs,
procedural design source and intentional reference PNG baselines. .gitattributes normalizes
source text to LF and marks image/package files as binary. No Git hooks or global Git settings
are changed. .gitignore does not remove already tracked files: inspect `git ls-files` too.

Before adding files:

```powershell
git status --short
git ls-files
git status --short --untracked-files=all
git check-ignore -v artifacts/example.png src/Visuwhale.Skeuo.Avalonia/bin/example.dll .idea/workspace.xml .env
```

CI is Windows-only, read-only contents permissions, restore/build/test/pack/consumer verification,
no package publishing and no secrets. Workflow upload is limited to packages, screenshots and
content listing. Samuelishe/Visuwhale is intentionally public; the owner controls commit/push
and publication. Original content uses 0BSD; third-party dependency licenses are unchanged.
