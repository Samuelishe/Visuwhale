# Текущее состояние

Роль: короткая передача текущей работы. Подробности API/дизайна/истории принадлежат owner-документам.

- Development line 0.0.0, checkpoint candidate 0006; визуальная приёмка владельца открыта.
- Девять контролов: MechanicalButton, RotaryKnob, LensIndicator, LeverSwitch, RockerSwitch, FaderSlider, LevelMeter, IlluminatedButton и InstrumentNumericUpDown.
- Knob использует circular drag; линза сохраняет верхний блик и свечение без нижнего штриха.
- RAG: selective routes, budgets, coding/design owners, log rotation и tools/evals реализованы.
- Route `skeuo-materials` проходит; Button/Knob имеют индивидуальный MaterialColor без hover обводки.
- Последние исполненные команды и ограничения: [verification](verification.md).
- Срез 0004: Lever ToggleButton/neutral, Fader Slider/Track/Thumb в обеих ориентациях; финальные результаты — [срез](slice-004.md).
- Срез 0005: Rocker, LevelMeter, отделка Fader; [контракт](rocker-meter-controls.md). Hosted CI HEAD f0610fd прошёл 57/57 тестов и семишаблонный PackageConsumer.
- Срез 0006: IlluminatedButton, InstrumentNumericUpDown, проверка света Fader и потока automation Meter; [контракт](instrument-inputs.md), результаты — [verification](verification.md).
- Hosted run 48800612986: 60/63, три snapshot из-за культуры; локальное исправление прошло 68/68, нового hosted результата нет.
- Gallery: функциональный текст без слоганов, отдельный размер каждого образца, общий View scale.
- Клик/drag без focus outline; Tab/directional focus — тонкий чёрный контур.
- Визуальная приёмка владельца, системный DPI и внешняя screen-reader сессия остаются открытыми.
- Перед срезом 0006 дерево было чистым, HEAD f0610fd.
- Original content — 0BSD по решению владельца; зависимости/чужие референсы сохраняют свои лицензии.
