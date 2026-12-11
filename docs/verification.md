# Текущая проверка

Роль: evidence текущего непубликованного состояния, с точными командами и пределами проверки.
История предыдущих срезов сохранена в [архиве 0004](archive/verification-0004.md).
Визуальная приёмка владельца остаётся открытой.

## GitHub Actions 48760113891

[Windows job](https://github.com/Samuelishe/Visuwhale/actions/runs/48760113891):
`dotnet restore Visuwhale.slnx --locked-mode` PASS; `./eng/test-tooling.ps1` FAIL на
`skeuo-materials`: обязательный контекст 30 282 символа при бюджете 30 000. Steps version,
Release build/test и package были skipped; hosted результатов для них нет.

После уточнения маршрутов `Controls.cs` и Skeuo drawing owner локальный `skeuo-materials`
требует 28 979 символов; `knob-code-owner` сохраняет контракт старых контролов.
Новые expectations проверяют `Skeuo.axaml` и `LeverSurface.cs` отдельно.

## Текущий код и визуальная проверка

MechanicalButton и RotaryKnob имеют отдельные bindable `MaterialColor` (`Color?`). `null`
сохраняет исходные Light/Dark палитры. Gallery показывает исходный, синий и медный экземпляры
каждого контрола; смена цвета главного экземпляра через binding проверена в тесте отрисовки.
При наведении Button не рисует дополнительную обводку: в native Gallery область кнопки до и
после hover совпала по пикселям (0 различий), новый `light-hover` кадр просмотрен.
LensColor, рисунок Lens и FaderSlider не менялись. У LeverSwitch уменьшена перспективная
разница рукоятки (44×19 → 48×21 DIP в центре); риски теперь вертикальны во всём ходе.
В живой Gallery просмотрено по 9 кадров Light/Dark и крупный фрагмент край/центр/край:
`artifacts/screenshots/lever-review/final-*-9frames.png`, `final-dark-3x.png`.
Шесть mechanical baselines обновлены после просмотра с явным флагом.

Native captures: `artifacts/screenshots/material-colors/buttons-light-default.png`,
`buttons-dark-bound.png`, `knobs-dark-default.png` и `button-hover.png`.
Headless и PrintWindow кадры не означают визуальную приёмку владельцем. Системные DPI Windows,
другие ОС и внешний screen reader здесь не проверены.

## Локальный эквивалент CI — 2026-12-11

| Команда | Результат |
| --- | --- |
| `dotnet restore Visuwhale.slnx --locked-mode` | PASS |
| `pwsh ./eng/test-tooling.ps1` | PASS: 11 route cases, retrieval, adversarial и archive fixtures; `skeuo-materials` 28 979 / 30 000 |
| `pwsh ./eng/test-version.ps1` | PASS: package 0.0.0-dev.4, display 0.0.0.0004-dev |
| `dotnet build Visuwhale.slnx -c Release --no-restore` | PASS, 0 warnings/errors |
| `dotnet test tests/Visuwhale.Skeuo.Avalonia.Tests -c Release --no-build` | PASS 50/50, без baseline update flag |
| `pwsh ./scripts/test-package.ps1` | PASS: pack, isolated PackageReference consumer, пять templates, Skia frame |

`artifacts/package-metadata.json` прочитан после pack: nuspec Description перечисляет
MechanicalButton, RotaryKnob, LensIndicator, LeverSwitch и FaderSlider; package script проверяет
каждое имя. `light-hover` и шесть mechanical baselines обновлены только с явным
`VISUWHALE_UPDATE_BASELINES=1` после просмотра новых кадров; Release test повторён без флага.
Подготовленная CI конфигурация и локальные PASS не означают успешный GitHub run: на GitHub
после раннего отказа ещё не запускались build/test/package. Визуальный review цветов и рычага,
системные Windows DPI и внешний screen reader остаются открытыми.
