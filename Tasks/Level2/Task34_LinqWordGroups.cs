using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 34: LINQ: группировка слов.</summary>
[TaskInfo(2, 34, "GroupBy, OrderBy")]
public class Task34_LinqWordGroups : ITask
{
    /// <inheritdoc/>
    public string Title => "LINQ: группировка слов";

    /// <inheritdoc/>
    public string Description => "Сгруппировать слова по первой букве.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "10+ слов", "GroupBy по первой букве", "Группы и слова по алфавиту", "Формат Буква: слово1, слово2" };

    /// <inheritdoc/>
    public void Run()
    {
        string[] words =
        {
            "яблоко", "арбуз", "банан", "виноград", "апельсин", "груша",
            "вишня", "абрикос", "черешня", "брусника", "груздь", "ананас"
        };

        var groups = words
            .GroupBy(w => char.ToUpper(w[0]))
            .OrderBy(g => g.Key);

        foreach (var group in groups)
            Console.WriteLine($"{group.Key}: {string.Join(", ", group.OrderBy(w => w))}");
    }
}
