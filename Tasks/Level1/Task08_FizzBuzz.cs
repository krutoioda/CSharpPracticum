using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 8: FizzBuzz 1–100.</summary>
[TaskInfo(1, 8, "for, %")]
public class Task08_FizzBuzz : ITask
{
    /// <inheritdoc/>
    public string Title => "FizzBuzz 1–100";

    /// <inheritdoc/>
    public string Description => "Числа от 1 до 100 с заменами.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "3 - Fizz, 5 - Buzz, 15 - FizzBuzz", "Сначала проверять 15" };

    /// <inheritdoc/>
    public void Run()
    {
        for (int i = 1; i <= 100; i++)
            Console.WriteLine(Convert(i));
    }

    private static string Convert(int number)
    {
        if (number % 15 == 0) return "FizzBuzz";
        if (number % 3 == 0) return "Fizz";
        if (number % 5 == 0) return "Buzz";
        return number.ToString();
    }
}
