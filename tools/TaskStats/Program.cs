using MentalMathTrainer.Storage;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var file = args.Length > 0 ? args[0] : "tasks.json";
if (!File.Exists(file))
{
    Console.WriteLine($"Файлу завдань немає: {file}");
    return 1;
}

var tasks = await new JsonTaskStorage(file).LoadAsync();
Console.WriteLine($"Завдань у файлі: {tasks.Count}");

foreach (var group in tasks.GroupBy(t => t.Topic).OrderBy(g => g.Key))
    Console.WriteLine($"  {group.Key}: {group.Count()}");

return 0;