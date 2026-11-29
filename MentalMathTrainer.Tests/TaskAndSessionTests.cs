using MentalMathTrainer.Ordering;
using MentalMathTrainer.Session;
using MentalMathTrainer.Storage;
using MentalMathTrainer.Tasks;

namespace MentalMathTrainer.Tests;

public class TaskAndSessionTests
{
    [Fact]
    public void IntegerTask_ChecksExactAndTrimmedInput()
    {
        var task = new IntegerTask(1, "24 + 38", 62);

        Assert.True(task.Check("62"));
        Assert.True(task.Check("  62  "));
        Assert.False(task.Check("61"));
        Assert.False(task.Check("abc"));
    }

    [Theory]
    [InlineData("3/4", true)]
    [InlineData("0.75", true)]
    [InlineData("1/2", false)]
    public void FractionTask_ChecksFractionAndDecimal(string input, bool expected)
    {
        var task = new FractionTask(2, "1/2 + 1/4", 3, 4);

        Assert.Equal(expected, task.Check(input));
    }

    [Fact]
    public void PercentTask_RespectsTolerance()
    {
        var task = new PercentTask(3, "20% від 150", 30, 0.5);

        Assert.True(task.Check("30.4"));
        Assert.False(task.Check("31.0"));
    }

    [Fact]
    public void SequentialOrder_PreservesOriginalSequence()
    {
        var tasks = new List<MathTask>
        {
            new IntegerTask(1, "1 + 1", 2),
            new IntegerTask(2, "2 + 2", 4)
        };
        var order = new SequentialTaskOrder();

        var ordered = order.Order(tasks);

        Assert.Equal(2, ordered.Count);
        Assert.Equal(1, ordered[0].Id);
        Assert.Equal(2, ordered[1].Id);
    }

    [Fact]
    public async Task TrainerSession_AccumulatesSummaryAndMistakes()
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json");
        var storage = new JsonTaskStorage(tempFile);
        await storage.SaveAsync(new List<MathTask>
        {
            new IntegerTask(1, "2 + 2", 4, "Цілі числа"),
            new IntegerTask(2, "3 + 3", 6, "Цілі числа")
        });

        try
        {
            var session = new TrainerSession(storage, new SequentialTaskOrder());
            var tasks = await session.TasksAsync();

            Assert.True(session.Answer(tasks[0], "4"));
            Assert.False(session.Answer(tasks[1], "999"));

            Assert.Equal(2, session.Summary.Asked);
            Assert.Equal(1, session.Summary.Correct);
            Assert.Equal(1, session.Summary.Wrong);
            Assert.Single(session.Mistakes);
            Assert.Equal(2, session.Mistakes[0].Id);
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }
}