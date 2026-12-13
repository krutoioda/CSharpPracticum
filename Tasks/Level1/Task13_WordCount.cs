using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 13: Счётчик слов.</summary>
[TaskInfo(1, 13, "Split, OrderByDescending")]
public class Task13_WordCount : ITask
{
    /// <inheritdoc/>
    public string Title => "Счётчик слов";

    /// <inheritdoc/>
    public string Description => "Посчитать вхождения слов в тексте.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Dictionary<string, int>", "Нижний регистр", "Сортировка по убыванию" };

    /// <inheritdoc/>
    public void Run()
    {
        string text = ConsoleHelper.ReadText("Текст: ");
        var counts = CountWords(text);
        if (counts.Count == 0)
            Console.WriteLine("Слов нет.");

        foreach (var pair in counts.OrderByDescending(p => p.Value))
            Console.WriteLine($"{pair.Key} → {pair.Value}");
    }

    private static Dictionary<string, int> CountWords(string text)
    {
        char[] separators = " \t.,!?;:()[]\"«»—–".ToCharArray();
        var counts = new Dictionary<string, int>();
        foreach (string word in text.ToLower().Split(separators, StringSplitOptions.RemoveEmptyEntries))
        {
            counts.TryGetValue(word, out int current);
            counts[word] = current + 1;
        }

        return counts;
    }
}
