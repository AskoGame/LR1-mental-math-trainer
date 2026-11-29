namespace MentalMathTrainer.Tasks;

public class MathTask
{
    public int Id { get; set; }
    public string Prompt { get; set; } = "";
    public string Answer { get; set; } = "";
    public string Topic { get; set; } = "Усний рахунок";

    public MathTask()
    {
    }

    public MathTask(int id, string prompt, string answer)
    {
        Id = id;
        Prompt = prompt;
        Answer = answer;
    }

    public bool Check(string given) =>
        string.Equals(given.Trim(), Answer.Trim(), StringComparison.CurrentCultureIgnoreCase);

    public override string ToString() => $"#{Id} [{Topic}] {Prompt}";
}