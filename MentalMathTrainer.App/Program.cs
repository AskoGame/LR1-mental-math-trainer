using System.Runtime.InteropServices;
using MentalMathTrainer.Ordering;
using MentalMathTrainer.Session;
using MentalMathTrainer.Storage;
using MentalMathTrainer.Tasks;
using Spectre.Console;

Console.OutputEncoding = System.Text.Encoding.UTF8;

AnsiConsole.Write(new Rule("[bold]Тренажер усного рахунку[/]")
{
    Justification = Justify.Left
});
AnsiConsole.MarkupLineInterpolated($"[grey]Платформа: {RuntimeInformation.OSDescription}[/]");

var file = Path.Combine(AppContext.BaseDirectory, "data", "tasks.json");
var storage = new JsonTaskStorage(file);

try
{
    if (!File.Exists(storage.Path))
    {
        await storage.SaveAsync(SampleTaskStorage.Tasks());
        AnsiConsole.MarkupLineInterpolated($"[grey]Створено зразковий набір завдань: {storage.Path}[/]");
    }

    var session = new TrainerSession(storage, new ShuffleTaskOrder());
    var tasks = await session.TasksAsync();
    AnsiConsole.MarkupLineInterpolated($"Завдань: [bold]{tasks.Count}[/], порядок: {session.OrderName}.");

    for (var i = 0; i < tasks.Count; i++)
    {
        var task = tasks[i];
        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Panel(new Text(task.Prompt))
        {
            Header = new PanelHeader($"{i + 1} з {tasks.Count} · {Markup.Escape(task.Topic)}"),
            Border = BoxBorder.Rounded,
            Expand = true
        });

        if (task is FractionTask fraction && fraction.HintCount > 0)
            AnsiConsole.MarkupLineInterpolated($"  [grey]Підказка: {fraction[1]}[/]");

        var given = AskAnswer(task);
        if (session.Answer(task, given))
            AnsiConsole.MarkupLine("[green]Правильно.[/]");
        else
            AnsiConsole.MarkupLineInterpolated($"[red]Ні.[/] Правильна відповідь: [bold]{task.CorrectAnswer}[/]");
    }

    ShowSummary(session);
    return 0;
}
catch (TaskStorageException ex)
{
    AnsiConsole.MarkupLineInterpolated($"[red]{ex.Message}[/]");
    AnsiConsole.MarkupLine("Виправте або видаліть файл завдань і запустіть ще раз.");
    return 1;
}

string AskAnswer(MathTask task)
{
    var capabilities = AnsiConsole.Profile.Capabilities;
    var interactive = capabilities.Interactive && !Console.IsInputRedirected;

    if (!interactive || !capabilities.Ansi)
    {
        AnsiConsole.Markup($"{Markup.Escape(task.InputHint)}: ");
        return Console.ReadLine() ?? "";
    }

    var prompt = new TextPrompt<string>($"{Markup.Escape(task.InputHint)}:");
    return AnsiConsole.Prompt(prompt.AllowEmpty());
}

void ShowSummary(TrainerSession session)
{
    var result = session.Summary;
    AnsiConsole.WriteLine();
    AnsiConsole.Write(new Rule("[bold]Підсумок[/]")
    {
        Justification = Justify.Left
    });
    AnsiConsole.MarkupLineInterpolated($"[green]{result.Correct}[/] з {result.Asked} ({result.Percent:F0}%)");

    if (result.Wrong == 0)
        return;

    var mistakes = new Table { Border = TableBorder.Rounded };
    mistakes.AddColumn("Повторити варто");
    mistakes.AddColumn("Правильна відповідь");

    foreach (var task in session.Mistakes)
        mistakes.AddRow(new Text(task.Prompt), new Text(task.CorrectAnswer));

    AnsiConsole.WriteLine();
    AnsiConsole.Write(mistakes);
}