using System.Globalization;

namespace MentalMathTrainer.Tasks;

public class PercentTask : MathTask
{
    public double ExpectedResult { get; set; }
    public double Tolerance { get; set; }

    public PercentTask()
    {
    }

    public PercentTask(int id, string prompt, double expectedResult, double tolerance = 0.01)
        : base(id, prompt)
    {
        ExpectedResult = expectedResult;
        Tolerance = tolerance;
    }

    public PercentTask(int id, string prompt, double expectedResult, double tolerance, string topic)
        : this(id, prompt, expectedResult, tolerance)
    {
        Topic = topic;
    }

    public override bool Check(string given)
    {
        var cleaned = given.Trim().TrimEnd('%').Trim();
        if (!TryParseNumber(cleaned, out var number))
            return false;

        return Math.Abs(number - ExpectedResult) <= Tolerance;
    }

    public override string CorrectAnswer
    {
        get
        {
            var formatted = ExpectedResult.ToString(CultureInfo.CurrentCulture);
            return Tolerance > 0
                ? $"{formatted} (допуск ±{Tolerance.ToString(CultureInfo.CurrentCulture)})"
                : formatted;
        }
    }

    public override string InputHint => "Число (можна з комою або крапкою)";

    private static bool TryParseNumber(string text, out double value) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)
        || double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
}