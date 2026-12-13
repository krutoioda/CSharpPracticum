using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 3: Калькулятор с делением на ноль.</summary>
[TaskInfo(1, 3, "double.TryParse, switch")]
public class Task03_Calculator : ITask
{
    /// <inheritdoc/>
    public string Title => "Калькулятор с делением на ноль";

    /// <inheritdoc/>
    public string Description => "Два числа и оператор, вывести результат.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "switch для оператора", "Деление на ноль не роняет приложение", "Неизвестная операция" };

    /// <inheritdoc/>
    public void Run()
    {
        double a = ConsoleHelper.ReadDouble("Первое число: ");
        string op = ConsoleHelper.ReadText("Оператор (+ - * /): ").Trim();
        double b = ConsoleHelper.ReadDouble("Второе число: ");

        switch (op)
        {
            case "+":
                Console.WriteLine($"Результат: {a + b}");
                break;
            case "-":
                Console.WriteLine($"Результат: {a - b}");
                break;
            case "*":
                Console.WriteLine($"Результат: {a * b}");
                break;
            case "/":
                Console.WriteLine(b == 0 ? "Ошибка: деление на ноль." : $"Результат: {a / b}");
                break;
            default:
                Console.WriteLine("Неизвестная операция");
                break;
        }
    }
}
