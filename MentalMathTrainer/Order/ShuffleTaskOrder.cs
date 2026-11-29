using MentalMathTrainer.Tasks;

namespace MentalMathTrainer.Ordering;

public class ShuffleTaskOrder : ITaskOrder
{
    private readonly Random random;

    public ShuffleTaskOrder() : this(Random.Shared)
    {
    }

    public ShuffleTaskOrder(Random random) => this.random = random;

    public string Name => "перемішано";

    public List<MathTask> Order(List<MathTask> tasks)
    {
        var copy = new List<MathTask>(tasks);
        for (var i = copy.Count - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (copy[i], copy[j]) = (copy[j], copy[i]);
        }
        return copy;
    }
}