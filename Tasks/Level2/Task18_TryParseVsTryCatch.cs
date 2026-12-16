using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 18: TryParse и try/catch.</summary>
[TaskInfo(2, 18, "int.TryParse, FormatException")]
public class Task18_TryParseVsTryCatch : ITask
{
    /// <inheritdoc/>
    public string Title => "TryParse и try/catch";

    /// <inheritdoc/>
    public string Description => "Сравнить два способа обработки некорректного ввода числа.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "int.TryParse с out", "int.Parse в try/catch (FormatException)", "Два отдельных метода", "Корректный и некорректный ввод" };

    /// <inheritdoc/>
    public void Run()
    {
        foreach (string input in new[] { "123", "abc" })
        {
            bool ok1 = ParseWithTryParse(input, out int value1);
            bool ok2 = ParseWithTryCatch(input, out int value2);
            Console.WriteLine($"'{input}': TryParse -> {ok1}, {value1}; try/catch -> {ok2}, {value2}");
        }
    }

    private static bool ParseWithTryParse(string input, out int value) =>
        int.TryParse(input, out value);

    private static bool ParseWithTryCatch(string input, out int value)
    {
        try
        {
            value = int.Parse(input);
            return true;
        }
        catch (FormatException)
        {
            value = 0;
            return false;
        }
    }
}
