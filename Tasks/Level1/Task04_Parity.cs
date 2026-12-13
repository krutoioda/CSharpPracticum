using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 4: Чётность числа (два способа).</summary>
[TaskInfo(1, 4, "оператор %, ? :")]
public class Task04_Parity : ITask
{
    /// <inheritdoc/>
    public string Title => "Чётность числа (два способа)";

    /// <inheritdoc/>
    public string Description => "Определить, чётное ли число.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "% 2 == 0", "Тернарный оператор", "Два отдельных метода" };

    /// <inheritdoc/>
    public void Run()
    {
        int number = ConsoleHelper.ReadInt("Число: ");
        Console.WriteLine($"Способ 1: {(IsEvenByModulo(number) ? "чётное" : "нечётное")}");
        Console.WriteLine($"Способ 2: {DescribeByTernary(number)}");
    }

    private static bool IsEvenByModulo(int number) => number % 2 == 0;

    private static string DescribeByTernary(int number) => number % 2 == 0 ? "чётное" : "нечётное";
}
