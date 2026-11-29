using MentalMathTrainer.Storage;
using MentalMathTrainer.Tasks;

namespace MentalMathTrainer.Tests;

public class JsonStorageTests
{
    [Fact]
    public async Task JsonTaskStorage_RoundTripsDifferentTaskKinds()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var filePath = Path.Combine(tempDir, "tasks.json");
        var storage = new JsonTaskStorage(filePath);

        var original = new List<MathTask>
        {
            new IntegerTask(1, "10 + 5", 15, "Цілі числа"),
            new FractionTask(2, "1/2", 1, 2, "Половина") { Topic = "Дроби" },
            new PercentTask(3, "50% від 20", 10, 0.01, "Відсотки")
        };

        try
        {
            await storage.SaveAsync(original);
            var loaded = await storage.LoadAsync();

            Assert.Equal(3, loaded.Count);
            Assert.IsType<IntegerTask>(loaded[0]);
            Assert.IsType<FractionTask>(loaded[1]);
            Assert.IsType<PercentTask>(loaded[2]);
            Assert.True(loaded[1].Check("0.5"));
            Assert.True(loaded[2].Check("10"));
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public async Task JsonTaskStorage_ThrowsTaskStorageException_OnCorruptedJson()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var filePath = Path.Combine(tempDir, "broken.json");
        Directory.CreateDirectory(tempDir);
        await File.WriteAllTextAsync(filePath, "{ invalid json");

        var storage = new JsonTaskStorage(filePath);

        try
        {
            await Assert.ThrowsAsync<TaskStorageException>(() => storage.LoadAsync());
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, recursive: true);
        }
    }
}