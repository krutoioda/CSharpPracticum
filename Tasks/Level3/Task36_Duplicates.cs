using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 36: Дубликаты в списке.</summary>
[TaskInfo(3, 36, "HashSet, GroupBy")]
public class Task36_Duplicates : ITask
{
    /// <inheritdoc/>
    public string Title => "Дубликаты в списке";

    /// <inheritdoc/>
    public string Description => "Найти дубликаты двумя способами.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "HashSet с проверкой Contains", "LINQ GroupBy и Where", "Два отдельных метода" };

    /// <inheritdoc/>
    public void Run()
    {
        var numbers = new List<int> { 1, 2, 3, 2, 4, 5, 1, 6, 2, 7, 7 };
        List<int> first = FindWithHashSet(numbers);
        List<int> second = FindWithLinq(numbers);

        Console.WriteLine($"Исходный список: {string.Join(", ", numbers)}");
        Console.WriteLine($"HashSet: {string.Join(", ", first)}");
        Console.WriteLine($"LINQ: {string.Join(", ", second)}");
        Console.WriteLine($"Результаты совпадают: {(first.SequenceEqual(second) ? "да" : "нет")}");
    }

    private static List<int> FindWithHashSet(List<int> numbers)
    {
        var seen = new HashSet<int>();
        var duplicates = new HashSet<int>();
        foreach (int number in numbers)
        {
            if (seen.Contains(number))
                duplicates.Add(number);
            else
                seen.Add(number);
        }

        return duplicates.OrderBy(x => x).ToList();
    }

    private static List<int> FindWithLinq(List<int> numbers) =>
        numbers.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).OrderBy(x => x).ToList();
}
