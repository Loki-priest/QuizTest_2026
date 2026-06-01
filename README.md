Времени потрачено: 1.5ч:
-0.5ч - архитектура, скрипты, сцена
-0.5ч - промты, проверки, правки
-0.5ч - оформление тестового

1) ЗАПУСК
- сцена VariantB_EnergyDemo, нажать Play

2) КОД:
- `EnergyService.cs` — логика энергии и регенерации.
- `Reactive/*` — собственная минимальная реактивщина.
- `EnergyBarUIViewModel.cs` — обычный C# ViewModel.
- `EnergyBarUIView.cs` — Unity-ссылки и биндинги.
- `EnergyGameLifetimeScope.cs` — регистрация VContainer.
- `AppEntryPoint.cs` — запуск/остановка сервиса и UI.

3) ЧТО МОЖНО ДОДЕЛАТЬ ЗА 2ч:
- Добавить playmode-тесты на `TrySpend`, регенерацию и остановку сервиса.
- Вынести `SpendAmount` в отдельный UI settings/config, а не держать 10 в VM.
- Добавить отображение секунд в текстовом виде, а не только fill bar.
- Добавить сохранение энергии между сессиями и расчёт offline regeneration.
- Разделить demo-код и production-код через asmdef или отдельную папку Samples.
- Добавить обработку edge-case: изменение `MaxEnergy` в runtime.
