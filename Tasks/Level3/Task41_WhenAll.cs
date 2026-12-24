using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 41: Task.WhenAll: 10 задач.</summary>
[TaskInfo(3, 41, "Task.WhenAll, Stopwatch")]
public class Task41_WhenAll : ITask
{
    /// <inheritdoc/>
    public string Title => "Task.WhenAll: 10 задач";

    /// <inheritdoc/>
    public string Description => "Сравнить последовательный и параллельный запуск.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "WorkAsync с Task.Delay(500)", "Последовательно через await в цикле", "Параллельно через Task.WhenAll", "Stopwatch и объяснение" };

    /// <inheritdoc/>
    public void Run() => DemoAsync().GetAwaiter().GetResult();

    private static async Task DemoAsync()
    {
        var watch = Stopwatch.StartNew();
        var sequential = new List<int>();
        for (int id = 1; id <= 10; id++)
            sequential.Add(await WorkAsync(id));
        watch.Stop();
        double sequentialMs = watch.Elapsed.TotalMilliseconds;

        watch.Restart();
        int[] parallel = await Task.WhenAll(Enumerable.Range(1, 10).Select(WorkAsync));
        watch.Stop();
        double parallelMs = watch.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Последовательно: {sequentialMs:F0} мс");
        Console.WriteLine($"Параллельно: {parallelMs:F0} мс");
        Console.WriteLine($"Результаты одинаковые: {(sequential.SequenceEqual(parallel) ? "да" : "нет")}");

        // В цикле каждая задача ждёт завершения предыдущей: 10 x 500 мс = около 5 секунд.
        // WhenAll запускает все задачи сразу, они ждут одновременно, и общее время равно самой долгой задаче, около 500 мс.
    }

    private static async Task<int> WorkAsync(int id)
    {
        await Task.Delay(500);
        return id;
    }
}
