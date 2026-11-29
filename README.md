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