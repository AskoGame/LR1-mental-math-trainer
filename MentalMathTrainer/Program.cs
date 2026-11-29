using System.Runtime.InteropServices;
using MentalMathTrainer.Ordering;
using MentalMathTrainer.Session;
using MentalMathTrainer.Storage;
using MentalMathTrainer.Tasks;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Тренажер усного рахунку");
Console.WriteLine($"Платформа: {RuntimeInformation.OSDescription}");

var file = Path.Combine(AppContext.BaseDirectory, "data", "tasks.json");
var storage = new JsonTaskStorage(file);

try
{
    if (!File.Exists(storage.Path))
    {
        await storage.SaveAsync(SampleTaskStorage.Tasks());
        Console.WriteLine($"Створено зразковий набір завдань: {storage.Path}");
    }

    var session = new TrainerSession(storage, new ShuffleTaskOrder());
    var tasks = await session.TasksAsync();
    Console.WriteLine($"Завдань: {tasks.Count}, порядок: {session.OrderName}.");

    foreach (var task in tasks)
    {
        Console.WriteLine();
        Console.WriteLine(task.Prompt);
        if (task is FractionTask fraction && fraction.HintCount > 0)
            Console.WriteLine($"  Підказка: {fraction[1]}");

        Console.Write($"{task.InputHint}: ");
        var given = Console.ReadLine() ?? "";
        Console.WriteLine(session.Answer(task, given)
            ? "Правильно."
            : $"Ні. Правильна відповідь: {task.CorrectAnswer}");
    }

    var summary = session.Summary;
    Console.WriteLine();
    Console.WriteLine($"Підсумок: {summary.Correct} з {summary.Asked} ({summary.Percent:F0}%).");

    if (summary.Wrong > 0)
    {
        Console.WriteLine("Повторити варто:");
        foreach (var task in session.Mistakes)
            Console.WriteLine($"  {task.Prompt}");
    }
}
catch (TaskStorageException ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine("Виправте або видаліть файл завдань і запустіть ще раз.");
}