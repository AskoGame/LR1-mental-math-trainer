using MentalMathTrainer.Tasks;

namespace MentalMathTrainer.Ordering;

public interface ITaskOrder
{
    string Name { get; }

    List<MathTask> Order(List<MathTask> tasks);
}