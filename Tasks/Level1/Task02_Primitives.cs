using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 2: Переменные примитивных типов.</summary>
[TaskInfo(1, 2, "GetType().Name")]
public class Task02_Primitives : ITask
{
    /// <inheritdoc/>
    public string Title => "Переменные примитивных типов";

    /// <inheritdoc/>
    public string Description => "Объявить переменные и вывести значения и типы.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "int, long, double, float, decimal, bool, char, string", "Значение и GetType().Name", "Суффиксы m и f" };

    /// <inheritdoc/>
    public void Run()
    {
        int intValue = 42;
        long longValue = 9_000_000_000L;
        double doubleValue = 3.14;
        float floatValue = 2.5f;
        decimal decimalValue = 19.99m;
        bool boolValue = true;
        char charValue = 'Я';
        string stringValue = "Привет";

        Print(nameof(intValue), intValue);
        Print(nameof(longValue), longValue);
        Print(nameof(doubleValue), doubleValue);
        Print(nameof(floatValue), floatValue);
        Print(nameof(decimalValue), decimalValue);
        Print(nameof(boolValue), boolValue);
        Print(nameof(charValue), charValue);
        Print(nameof(stringValue), stringValue);
    }

    private static void Print(string name, object value) =>
        Console.WriteLine($"{name} = {value} ({value.GetType().Name})");
}
