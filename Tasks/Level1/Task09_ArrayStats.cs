using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 9: Массивы: min/max/sum/avg.</summary>
[TaskInfo(1, 9, "Random.Shared")]
public class Task09_ArrayStats : ITask
{
    /// <inheritdoc/>
    public string Title => "Массивы: min/max/sum/avg";

    /// <inheritdoc/>
    public string Description => "Найти минимум, максимум, сумму и среднее.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "20 случайных чисел 1-100", "Без LINQ", "4 метода, пустой массив не роняет" };

    /// <inheritdoc/>
    public void Run()
    {
        int[] numbers = new int[20];
        for (int i = 0; i < numbers.Length; i++)
            numbers[i] = Random.Shared.Next(1, 101);

        Console.WriteLine(string.Join(" ", numbers));
        Console.WriteLine($"Минимум: {Min(numbers)}");
        Console.WriteLine($"Максимум: {Max(numbers)}");
        Console.WriteLine($"Сумма: {Sum(numbers)}");
        Console.WriteLine($"Среднее: {Average(numbers):F2}");
    }

    private static int Min(int[] values)
    {
        if (values.Length == 0) return 0;
        int min = values[0];
        foreach (int v in values)
            if (v < min) min = v;
        return min;
    }

    private static int Max(int[] values)
    {
        if (values.Length == 0) return 0;
        int max = values[0];
        foreach (int v in values)
            if (v > max) max = v;
        return max;
    }

    private static int Sum(int[] values)
    {
        int sum = 0;
        foreach (int v in values)
            sum += v;
        return sum;
    }

    private static double Average(int[] values) =>
        values.Length == 0 ? 0 : (double)Sum(values) / values.Length;
}
