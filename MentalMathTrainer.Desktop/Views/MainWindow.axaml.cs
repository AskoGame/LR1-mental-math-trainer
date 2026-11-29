using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MentalMathTrainer.Ordering;
using MentalMathTrainer.Session;
using MentalMathTrainer.Storage;
using MentalMathTrainer.Tasks;

namespace MentalMathTrainer.Desktop.Views;

public partial class MainWindow : Window
{
    private readonly JsonTaskStorage storage;
    private TrainerSession? session;
    private List<MathTask> tasks = new();
    private int currentIndex;
    private bool answeredCurrent;

    public MainWindow()
    {
        InitializeComponent();
        var file = Path.Combine(AppContext.BaseDirectory, "data", "tasks.json");
        storage = new JsonTaskStorage(file);
        Opened += async (_, _) => await StartNewSessionAsync();
    }

    private async Task StartNewSessionAsync()
    {
        try
        {
            if (!File.Exists(storage.Path))
                await storage.SaveAsync(SampleTaskStorage.Tasks());

            session = new TrainerSession(storage, new ShuffleTaskOrder());
            tasks = await session.TasksAsync();
            currentIndex = 0;
            answeredCurrent = false;

            UpdateSummary();
            ShowCurrentTask();
        }
        catch (TaskStorageException ex)
        {
            PromptText.Text = ex.Message;
            HintText.Text = "Виправте або видаліть файл завдань і перезапустіть програму.";
            CheckButton.IsEnabled = false;
            NextButton.IsEnabled = false;
        }
    }

    private void ShowCurrentTask()
    {
        AnswerBox.Text = "";
        FeedbackText.Text = "";
        answeredCurrent = false;

        if (tasks.Count == 0 || currentIndex >= tasks.Count)
        {
            ProgressText.Text = "Сеанс завершено";
            PromptText.Text = "Усі завдання опрацьовано.";
            HintText.Text = "";
            InputHintText.Text = "";
            AnswerBox.IsEnabled = false;
            CheckButton.IsEnabled = false;
            NextButton.IsEnabled = false;
            return;
        }

        var task = tasks[currentIndex];
        ProgressText.Text = $"Завдання {currentIndex + 1} з {tasks.Count} · {task.Topic}";
        PromptText.Text = task.Prompt;
        HintText.Text = task is FractionTask fraction && fraction.HintCount > 0
            ? $"Підказка: {fraction[1]}"
            : "";
        InputHintText.Text = task.InputHint;
        AnswerBox.IsEnabled = true;
        CheckButton.IsEnabled = true;
        NextButton.IsEnabled = false;
        AnswerBox.Focus();
    }

    private void OnCheckClick(object? sender, RoutedEventArgs e)
    {
        if (session is null || answeredCurrent || currentIndex >= tasks.Count)
            return;

        var task = tasks[currentIndex];
        var given = AnswerBox.Text ?? "";
        var isCorrect = session.Answer(task, given);
        answeredCurrent = true;

        FeedbackText.Text = isCorrect
            ? "Правильно."
            : $"Ні. Правильна відповідь: {task.CorrectAnswer}";

        AnswerBox.IsEnabled = false;
        CheckButton.IsEnabled = false;
        NextButton.IsEnabled = currentIndex + 1 < tasks.Count;
        UpdateSummary();

        if (currentIndex + 1 >= tasks.Count)
            ShowCurrentTask();
    }

    private void OnNextClick(object? sender, RoutedEventArgs e)
    {
        if (!answeredCurrent || currentIndex + 1 >= tasks.Count)
            return;

        currentIndex++;
        ShowCurrentTask();
    }

    private async void OnRestartClick(object? sender, RoutedEventArgs e)
    {
        await StartNewSessionAsync();
    }

    private void UpdateSummary()
    {
        if (session is null)
            return;

        var summary = session.Summary;
        SummaryText.Text = $"Підсумок: {summary.Correct} з {summary.Asked} ({summary.Percent:F0}%)";

        if (summary.Wrong == 0)
        {
            MistakesText.Text = "";
            return;
        }

        var list = string.Join("; ", session.Mistakes.Select(t => t.Prompt));
        MistakesText.Text = $"Повторити варто: {list}";
    }
}