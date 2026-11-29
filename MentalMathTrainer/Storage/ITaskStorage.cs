using MentalMathTrainer.Tasks;

namespace MentalMathTrainer.Storage;

public interface ITaskStorage
{
    Task<List<MathTask>> LoadAsync();

    Task SaveAsync(List<MathTask> tasks);
}