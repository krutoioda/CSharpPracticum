using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 6: Сумма цифр числа.</summary>
[TaskInfo(1, 6, "ToString, int.Parse, Math.Abs")]
public class Task06_DigitSum : ITask
{
    /// <inheritdoc/>
    public string Title => "Сумма цифр числа";

    /// <inheritdoc/>
    public string Description => "Найти сумму цифр числа двумя способами.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Через строку", "Через % и /", "Отрицательные по модулю" };

    /// <inheritdoc/>
    public void Run()
    {
        int number = ConsoleHelper.ReadInt("Целое число: ");
        Console.WriteLine($"Через строку: {SumByString(number)}");
        Console.WriteLine($"Арифметикой: {SumByMath(number)}");
    }

    private static int SumByString(int number)
    {
        int sum = 0;
        foreach (char digit in Math.Abs(number).ToString())
            sum += int.Parse(digit.ToString());
        return sum;
    }

    private static int SumByMath(int number)
    {
        int sum = 0;
        int n = Math.Abs(number);
        while (n > 0)
        {
            sum += n % 10;
            n /= 10;
        }
        return sum;
    }
}
