using System.Runtime.InteropServices;
using System.Text;
using MentalMathTrainer.Tasks;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Тренажер усного рахунку");
Console.WriteLine($"Платформа: {RuntimeInformation.OSDescription}");

var tasks = new List<MathTask>
{
    new MathTask(1, "Скільки буде 18 + 27?", "45") { Topic = "Цілі числа" },
    new MathTask(2, "Скільки буде 100 - 34?", "66") { Topic = "Цілі числа" },
    new MathTask(3, "Скільки буде 1/2 + 1/4?", "3/4") { Topic = "Звичайні дроби" },
    new MathTask(4, "Скільки буде 25% від 200?", "50") { Topic = "Відсотки" }
};

Console.WriteLine($"Завдань у наборі: {tasks.Count}.");

var catalogText = new StringBuilder();
foreach (var task in tasks)
{
    catalogText.AppendLine($"  {task}");
}

Console.Write(catalogText.ToString());

foreach (var task in tasks)
{
    Console.WriteLine();
    Console.WriteLine(task.Prompt);
    Console.Write("Ваша відповідь: ");
    var given = Console.ReadLine() ?? "";
    var isCorrect = task.Check(given);
    Console.WriteLine(isCorrect
        ? "Правильно."
        : $"Ні. Правильна відповідь: {task.Answer}");
}