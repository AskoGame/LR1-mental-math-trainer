using MentalMathTrainer.Tasks;

namespace MentalMathTrainer.Storage;

public class SampleTaskStorage : ITaskStorage
{
    public List<MathTask> Load() => Tasks();

    public static List<MathTask> Tasks() => new()
    {
        new IntegerTask(1, "Скільки буде 24 + 38?", 62, "Цілі числа"),
        new FractionTask(2, "Скільки буде 1/2 + 1/4?", 3, 4, "Зведи до спільного знаменника 4") { Topic = "Звичайні дроби" },
        new PercentTask(3, "Скільки становить 20% від 150?", 30, 0.01, "Відсотки"),
        new PercentTask(4, "Скільки становить 15% від 80?", 12, 0.1, "Відсотки")
    };
}