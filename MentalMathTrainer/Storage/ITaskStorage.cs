using MentalMathTrainer.Tasks;

namespace MentalMathTrainer.Storage;

public interface ITaskStorage
{
    List<MathTask> Load();
}