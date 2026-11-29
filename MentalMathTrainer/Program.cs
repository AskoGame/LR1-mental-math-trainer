using System.Runtime.InteropServices;
using System.Text;
using MentalMathTrainer.Session;
using MentalMathTrainer.Tasks;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Тренажер усного рахунку");
Console.WriteLine($"Платформа: {RuntimeInformation.OSDescription}");

var tasks = new List<MathTask>
{
    new IntegerTask(1, "Скільки буде 24 + 38?", 62, "Цілі числа"),
    new FractionTask(2, "Скільки буде 1/2 + 1/4?", 3, 4, "Зведи до спільного знаменника 4") { Topic = "Звичайні дроби" },
    new PercentTask(3, "Скільки становить 20% від 150?", 30, 0.01, "Відсотки"),
    new PercentTask(4, "Скільки становить 15% від 80?", 12, 0.1, "Відсотки")
};

Console.WriteLine($"Завдань у наборі: {tasks.Count}.");

var catalog = new StringBuilder();
foreach (var task in tasks)
{
    catalog.AppendLine($"  {task}");
}
Console.Write(catalog.ToString());

var summary = new SessionSummary(0, 0);

foreach (var task in tasks)
{
    Console.WriteLine();
    Console.WriteLine(task.Prompt);
    if (task is FractionTask fraction && fraction.HintCount > 0)
        Console.WriteLine($"  Підказка: {fraction[1]}");

    Console.Write($"{task.InputHint}: ");
    var given = Console.ReadLine() ?? "";
    var isCorrect = task.Check(given);
    summary += isCorrect;

    Console.WriteLine(isCorrect
        ? "Правильно."
        : $"Ні. Правильна відповідь: {task.CorrectAnswer}");
}

Console.WriteLine();
Console.WriteLine($"Підсумок: {summary.Correct} з {summary.Asked} ({summary.Percent:F0}%). Помилок: {summary.Wrong}.");