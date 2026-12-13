using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 7: Реверс строки без LINQ.</summary>
[TaskInfo(1, 7, "char[]")]
public class Task07_ReverseString : ITask
{
    /// <inheritdoc/>
    public string Title => "Реверс строки без LINQ";

    /// <inheritdoc/>
    public string Description => "Перевернуть строку.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Без Array.Reverse и LINQ", "Цикл или swap" };

    /// <inheritdoc/>
    public void Run()
    {
        string text = ConsoleHelper.ReadText("Строка: ");
        Console.WriteLine($"Результат: {Reverse(text)}");
    }

    private static string Reverse(string text)
    {
        char[] chars = text.ToCharArray();
        for (int i = 0, j = chars.Length - 1; i < j; i++, j--)
            (chars[i], chars[j]) = (chars[j], chars[i]);
        return new string(chars);
    }
}
