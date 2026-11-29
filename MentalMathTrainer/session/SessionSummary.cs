namespace MentalMathTrainer.Session;

public record SessionSummary(int Asked, int Correct)
{
    public int Wrong => Asked - Correct;

    public double Percent => Asked == 0 ? 0 : 100.0 * Correct / Asked;

    public static SessionSummary operator +(SessionSummary summary, bool isCorrect) =>
        new(summary.Asked + 1, summary.Correct + (isCorrect ? 1 : 0));
}