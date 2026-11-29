using System.Globalization;

namespace MentalMathTrainer.Tasks;

public class FractionTask : MathTask
{
    private readonly List<string> hints = new();

    public int Numerator { get; set; }
    public int Denominator { get; set; } = 1;

    public string this[int index] => hints[index - 1];

    public int HintCount => hints.Count;

    public FractionTask()
    {
    }

    public FractionTask(int id, string prompt, int numerator, int denominator)
        : base(id, prompt)
    {
        Numerator = numerator;
        Denominator = denominator == 0 ? 1 : denominator;
    }

    public FractionTask(int id, string prompt, int numerator, int denominator, params string[] extraHints)
        : this(id, prompt, numerator, denominator)
    {
        hints.AddRange(extraHints);
    }

public override string Kind => "fraction";

    public override void WriteData(IDictionary<string, string> data)
    {
        data["numerator"] = Numerator.ToString(CultureInfo.InvariantCulture);
        data["denominator"] = Denominator.ToString(CultureInfo.InvariantCulture);

        foreach (var hint in hints)
        {
            if (hint.Contains(';'))
                throw new InvalidOperationException($"Підказка «{hint}» містить ';'.");
        }

        if (hints.Count > 0)
            data["hints"] = string.Join(';', hints);
    }

    public override void ReadData(IReadOnlyDictionary<string, string> data)
    {
        Numerator = ReadInt(data, "numerator");
        var den = ReadInt(data, "denominator");
        Denominator = den == 0 ? 1 : den;

        hints.Clear();
        if (data.TryGetValue("hints", out var rawHints))
            hints.AddRange(rawHints.Split(';', StringSplitOptions.RemoveEmptyEntries));
    }

    private static int ReadInt(IReadOnlyDictionary<string, string> data, string key) =>
        data.TryGetValue(key, out var text)
        && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number)
            ? number
            : 0;

    public override bool Check(string given)
    {
        var text = given.Trim();
        if (text.Contains('/'))
        {
            var parts = text.Split('/', StringSplitOptions.TrimEntries);
            if (parts.Length != 2)
                return false;

            if (!TryParseDouble(parts[0], out var num) || !TryParseDouble(parts[1], out var den))
                return false;

            if (Math.Abs(den) < 1e-9)
                return false;

            var givenValue = num / den;
            var expectedValue = (double)Numerator / Denominator;
            return Math.Abs(givenValue - expectedValue) < 1e-6;
        }

        if (TryParseDouble(text, out var decimalValue))
        {
            var expectedValue = (double)Numerator / Denominator;
            return Math.Abs(decimalValue - expectedValue) < 1e-6;
        }

        return false;
    }

    public override string CorrectAnswer => $"{Numerator}/{Denominator}";

    public override string InputHint => "Дріб (наприклад, 3/4)";

    private static bool TryParseDouble(string text, out double result) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out result)
        || double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
}