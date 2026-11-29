using MentalMathTrainer.Ordering;
using MentalMathTrainer.Storage;
using MentalMathTrainer.Tasks;

namespace MentalMathTrainer.Session;

public class TrainerSession
{
    private readonly ITaskStorage storage;
    private readonly ITaskOrder order;
    private readonly List<MathTask> mistakes = new();
    private SessionSummary summary = new(0, 0);

    public TrainerSession(ITaskStorage storage, ITaskOrder order)
    {
        this.storage = storage;
        this.order = order;
    }

    public string OrderName => order.Name;

    public async Task<List<MathTask>> TasksAsync() =>
        order.Order(await storage.LoadAsync());

    public bool Answer(MathTask task, string given)
    {
        var isCorrect = task.Check(given);
        summary += isCorrect;
        if (!isCorrect)
            mistakes.Add(task);

        return isCorrect;
    }

    public IReadOnlyList<MathTask> Mistakes => mistakes;

    public SessionSummary Summary => summary;
}