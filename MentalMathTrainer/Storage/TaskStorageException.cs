namespace MentalMathTrainer.Storage;

public class TaskStorageException : Exception
{
    public TaskStorageException(string message, Exception inner)
        : base(message, inner)
    {
    }
}