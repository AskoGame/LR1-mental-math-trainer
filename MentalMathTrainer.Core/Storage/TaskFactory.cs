using MentalMathTrainer.Tasks;

namespace MentalMathTrainer.Storage;

internal static class TaskFactory
{
    public static MathTask? Create(string kind) => kind switch
    {
        "integer" => new IntegerTask(),
        "fraction" => new FractionTask(),
        "percent" => new PercentTask(),
        _ => null
    };

    public static MathTask? FromRecord(TaskRecord record)
    {
        var task = Create(record.Kind);
        if (task is null)
            return null;

        task.Id = record.Id;
        task.Prompt = record.Prompt;
        task.Topic = record.Topic;
        task.ReadData(record.Data);
        return task;
    }

    public static TaskRecord ToRecord(MathTask task)
    {
        var record = new TaskRecord
        {
            Id = task.Id,
            Kind = task.Kind,
            Prompt = task.Prompt,
            Topic = task.Topic
        };
        task.WriteData(record.Data);
        return record;
    }
}