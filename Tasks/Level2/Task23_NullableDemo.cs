using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 23: Nullable, ?? и ?..</summary>
[TaskInfo(2, 23, "int?, ??, ?.")]
public class Task23_NullableDemo : ITask
{
    /// <inheritdoc/>
    public string Title => "Nullable, ?? и ?.";

    /// <inheritdoc/>
    public string Description => "Показать работу с nullable-типами и операторами ?? и ?.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "int? FindValue(string key)", "Оператор ??", "Оператор ?.", "HasValue и Value" };

    private static readonly Dictionary<string, int> Storage = new() { ["age"] = 18, ["year"] = 2026 };

    /// <inheritdoc/>
    public void Run()
    {
        int? found = FindValue("age");
        int? missing = FindValue("height");

        Console.WriteLine($"?? : найден={found ?? -1}, не найден={missing ?? -1}");

        if (found.HasValue)
            Console.WriteLine($"HasValue: найденное значение {found.Value}");
        if (!missing.HasValue)
            Console.WriteLine("HasValue: ключа нет, Value не читаем");

        Person? user = new Person { Name = "Ярослав" };
        Person? nobody = null;
        string userName = user?.Name ?? "нет данных";
        string nobodyName = nobody?.Name ?? "нет данных";
        Console.WriteLine($"?. : user={userName}, nobody={nobodyName}");
    }

    private static int? FindValue(string key) =>
        Storage.TryGetValue(key, out int value) ? (int?)value : null;
}

/// <summary>Пример объекта, который может быть null.</summary>
public class Person
{
    /// <summary>Имя (может быть не задано).</summary>
    public string? Name { get; set; }
}
