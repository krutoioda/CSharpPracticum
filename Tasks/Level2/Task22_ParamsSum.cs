using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 22: params и перегрузка.</summary>
[TaskInfo(2, 22, "params, перегрузка методов")]
public class Task22_ParamsSum : ITask
{
    /// <inheritdoc/>
    public string Title => "params и перегрузка";

    /// <inheritdoc/>
    public string Description => "Метод суммы с params и его перегрузка.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Sum(params int[])", "Перегрузка для коллекции", "Вызовы Sum(1, 2, 3), Sum(массив), Sum()", "Пустой вызов даёт 0" };

    /// <inheritdoc/>
    public void Run()
    {
        Console.WriteLine($"Sum(1, 2, 3) = {Sum(1, 2, 3)}");
        Console.WriteLine($"Sum(new[] {{1, 2, 3}}) = {Sum(new[] { 1, 2, 3 })}");
        Console.WriteLine($"Sum() = {Sum()}");
        Console.WriteLine($"Sum(List) = {Sum(new List<int> { 1, 2, 3 })}");
    }

    // Две перегрузки Sum(params int[]) и Sum(int[]) в одном классе C# не позволяет:
    // params не входит в сигнатуру метода, это была бы одна и та же сигнатура.
    // Поэтому перегрузка принимает IEnumerable<int>: массив уходит в params-версию,
    // а списки и другие коллекции - в эту.
    private static int Sum(params int[] numbers)
    {
        int total = 0;
        foreach (int number in numbers)
            total += number;
        return total;
    }

    private static int Sum(IEnumerable<int> numbers)
    {
        int total = 0;
        foreach (int number in numbers)
            total += number;
        return total;
    }
}
