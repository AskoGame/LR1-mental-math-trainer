namespace MentalMathTrainer.Tasks;

public abstract class MathTask
{
    public int Id { get; set; }
    public string Prompt { get; set; } = "";
    public string Topic { get; set; } = "Усний рахунок";

    protected MathTask()
    {
    }

    protected MathTask(int id, string prompt)
    {
        Id = id;
        Prompt = prompt;
    }

    public abstract bool Check(string given);

    public abstract string CorrectAnswer { get; }

    public virtual string InputHint => "Ваша відповідь";

    public override string ToString() => $"#{Id} [{Topic}] {Prompt}";
}