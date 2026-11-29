using MentalMathTrainer.Tasks;

namespace MentalMathTrainer.Ordering;

public class SequentialTaskOrder : ITaskOrder
{
    public string Name => "послідовно";

    public List<MathTask> Order(List<MathTask> tasks) => new(tasks);
}