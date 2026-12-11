# Текущее состояние

Роль: короткая передача текущей работы. Подробности API/дизайна/истории принадлежат owner-документам.

- Development line 0.0.0, checkpoint candidate 0005; визуальная приёмка владельца открыта.
- Реальны семь контролов: MechanicalButton, RotaryKnob, LensIndicator, LeverSwitch, RockerSwitch, FaderSlider и LevelMeter.
- По замечанию владельца knob переведён на circular drag; seam/capture/read-only проверяются.
- Блик/свечение линзы сохранены; в 0003 удалён только нижний декоративный штрих по просьбе владельца.
- RAG: selective routes, budgets, coding/design owners, log rotation и tools/evals реализованы.
- Исправлен route `skeuo-materials` после отказа Actions 48760113891; локальный tooling проходит.
- Button/Knob получили индивидуальный MaterialColor; hover обводка Button удалена.
- Последние исполненные команды и ограничения: [verification](verification.md).
- Срез 0004: Lever ToggleButton/neutral, Fader Slider/Track/Thumb в обеих ориентациях; финальные результаты — [срез](slice-004.md).
- Срез 0005: Rocker ToggleButton, пассивный LevelMeter и индивидуальная отделка Fader; контракт — [Rocker/Meter](rocker-meter-controls.md), текущие результаты — [verification](verification.md).
- Gallery: функциональный текст без слоганов, отдельный размер каждого образца, общий View scale.
- Button/knob: сохранены свет, ход/тень клавиши и непрозрачный disabled из 0002.
- Клик/drag без focus outline; Tab/directional focus — тонкий чёрный контур, оранжевый удалён.
- Свежие native captures и оставшиеся visual limits: [review 0002](visual-review-002.md).
- Визуальная приёмка владельца, системный DPI и внешняя screen-reader сессия остаются открытыми.
- Перед срезом 0005 дерево было чистым, HEAD e141892.
- Original content — 0BSD по решению владельца; зависимости/чужие референсы сохраняют свои лицензии.
