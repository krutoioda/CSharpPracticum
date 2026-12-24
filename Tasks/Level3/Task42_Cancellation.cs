using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 42: CancellationToken.</summary>
[TaskInfo(3, 42, "CancellationTokenSource, CancelAfter")]
public class Task42_Cancellation : ITask
{
    /// <inheritdoc/>
    public string Title => "CancellationToken";

    /// <inheritdoc/>
    public string Description => "Долгая операция с отменой через 2 секунды.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Цикл Task.Delay(500, token) 10 раз", "CancellationTokenSource, отмена через 2 с", "Обработка OperationCanceledException" };

    /// <inheritdoc/>
    public void Run() => DemoAsync().GetAwaiter().GetResult();

    private static async Task DemoAsync()
    {
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromSeconds(2));

        try
        {
            await LongOperationAsync(cts.Token);
            Console.WriteLine("Операция завершена.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("операция отменена");
        }
    }

    private static async Task LongOperationAsync(CancellationToken token)
    {
        for (int step = 1; step <= 10; step++)
        {
            await Task.Delay(500, token);
            Console.WriteLine($"шаг {step} из 10");
        }
    }
}
