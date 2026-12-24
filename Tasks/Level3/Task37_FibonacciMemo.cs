using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 37: Мемоизация Фибоначчи.</summary>
[TaskInfo(3, 37, "Dictionary, Stopwatch")]
public class Task37_FibonacciMemo : ITask
{
    /// <inheritdoc/>
    public string Title => "Мемоизация Фибоначчи";

    /// <inheritdoc/>
    public string Description => "Сравнить рекурсивный Фибоначчи и версию с кэшем.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Простая рекурсия", "Dictionary<int, long> как кэш", "Stopwatch на N = 35", "Вывести оба времени и разницу" };

    private const int N = 35;

    /// <inheritdoc/>
    public void Run()
    {
        Console.WriteLine($"Проверка на малом N=10: {FibRecursive(10)} и {FibMemo(10, new Dictionary<int, long>())}");

        var watch = Stopwatch.StartNew();
        long plain = FibRecursive(N);
        watch.Stop();
        double plainMs = watch.Elapsed.TotalMilliseconds;

        watch.Restart();
        long memo = FibMemo(N, new Dictionary<int, long>());
        watch.Stop();
        double memoMs = watch.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Рекурсия: {plain} за {plainMs:F3} мс");
        Console.WriteLine($"Мемоизация: {memo} за {memoMs:F3} мс");
        Console.WriteLine($"Разница: {plainMs - memoMs:F3} мс, результаты совпадают: {(plain == memo ? "да" : "нет")}");
    }

    private static long FibRecursive(int n) => n < 2 ? n : FibRecursive(n - 1) + FibRecursive(n - 2);

    private static long FibMemo(int n, Dictionary<int, long> cache)
    {
        if (n < 2) return n;
        if (cache.TryGetValue(n, out long cached)) return cached;

        long result = FibMemo(n - 1, cache) + FibMemo(n - 2, cache);
        cache[n] = result;
        return result;
    }
}
