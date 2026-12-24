using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 39: Генератор через yield return.</summary>
[TaskInfo(3, 39, "yield return, IEnumerable")]
public class Task39_YieldReturn : ITask
{
    /// <inheritdoc/>
    public string Title => "Генератор через yield return";

    /// <inheritdoc/>
    public string Description => "Генератор чётных чисел с ленивым выполнением.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "GetEvenNumbers(int max)", "yield return без списка", "Демонстрация в foreach", "Сообщение внутри генератора" };

    /// <inheritdoc/>
    public void Run()
    {
        Console.WriteLine("Все чётные числа до 10:");
        foreach (int number in GetEvenNumbers(10))
            Console.WriteLine($"получено: {number}");

        Console.WriteLine("Берём только первые 3 из 1000 (видно, что остальные не считаются):");
        int taken = 0;
        foreach (int number in GetEvenNumbers(1000))
        {
            Console.WriteLine($"получено: {number}");
            if (++taken == 3) break;
        }
    }

    private static IEnumerable<int> GetEvenNumbers(int max)
    {
        for (int i = 2; i <= max; i += 2)
        {
            Console.WriteLine($"  [генератор] считаю {i}");
            yield return i;
        }
    }
}
