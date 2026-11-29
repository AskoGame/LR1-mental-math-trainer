# MentalMathTrainer

Тема: Тренажер усного рахунку (варіант 3). Навчальний застосунок для тренування усного рахунку з цілими числами, звичайними дробами та відсотками.

## Карта назв

| Роль у кістяку | У прикладі | Зразок («Комунальні платежі») | Ваш варіант |
| :--- | :--- | :--- | :--- |
| Основний тип | Card | Meter | MathTask |
| Різновид 1 | OpenAnswerCard | SingleZoneMeter | IntegerTask |
| Різновид 2 | ChoiceCard | DualZoneMeter | FractionTask |
| Різновид 3 | NumericCard | StandingChargeMeter | PercentTask |
| Спільна дія | Check(given) | CalculateBill(reading) | Check(given) |
| Набір записів | List<Card> deck | List<Meter> meters | List<MathTask> tasks |
| Сховище | ICardStorage | IMeterStorage | ITaskStorage |
| Порядок перебору | IReviewStrategy | IBillingOrder | ITaskOrder |
| Підсумок | SessionSummary | MonthlySummary | SessionSummary |
| Різновид 4 (ЛР 8) | TrueFalseCard | ThreeZoneMeter | ChallengeTask |

## Публікація та запуск

Готові збірки застосунку `MentalMathTrainer.App` публікуються в каталог `publish/` (який виключено з Git):

- **Linux (`linux-x64`)**: `dotnet publish MentalMathTrainer.App -c Release -r linux-x64 -o ./publish/linux-x64` — запуск виконуваного файлу `./math-trainer` з каталогу публікації.
- **macOS (`osx-arm64`)**: `dotnet publish MentalMathTrainer.App -c Release -r osx-arm64 -o ./publish/osx-arm64` — запуск виконуваного файлу `./math-trainer` з каталогу публікації.
- **Windows (`win-x64`)**: `dotnet publish MentalMathTrainer.App -c Release -r win-x64 -o ./publish/win-x64` — запуск `.\math-trainer.exe` з каталогу публікації.