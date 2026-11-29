using System.Globalization;

namespace MentalMathTrainer.Tasks;

public class IntegerTask : MathTask
{
    public int ExpectedValue { get; set; }

    public IntegerTask()
    {
    }

    public IntegerTask(int id, string prompt, int expectedValue)
        : base(id, prompt)
    {
        ExpectedValue = expectedValue;
    }

    public IntegerTask(int id, string prompt, int expectedValue, string topic)
        : this(id, prompt, expectedValue)
    {
        Topic = topic;
    }

    public override bool Check(string given)
    {
        var text = given.Trim();
        if (int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var value))
            return value == ExpectedValue;

        if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            return value == ExpectedValue;

        return false;
    }

    public override string CorrectAnswer => ExpectedValue.ToString(CultureInfo.CurrentCulture);

    public override string InputHint => "Ціле число";
}