namespace MentalMathTrainer.Storage;

internal class TaskRecord
{
    public int Id { get; set; }
    public string Kind { get; set; } = "";
    public string Prompt { get; set; } = "";
    public string Topic { get; set; } = "Усний рахунок";
    public Dictionary<string, string> Data { get; set; } = new();
}