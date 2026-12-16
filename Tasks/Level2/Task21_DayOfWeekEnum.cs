using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 21: enum дни недели.</summary>
[TaskInfo(2, 21, "enum, switch expression")]
public class Task21_DayOfWeekEnum : ITask
{
    /// <inheritdoc/>
    public string Title => "enum дни недели";

    /// <inheritdoc/>
    public string Description => "Описать дни недели через enum и определить тип дня.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "enum DayOfWeek Monday-Sunday", "IsWeekend", "GetRussianName", "Все 7 дней" };

    /// <inheritdoc/>
    public void Run()
    {
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
            Console.WriteLine($"{day,-10} {GetRussianName(day),-12} выходной: {(IsWeekend(day) ? "да" : "нет")}");
    }

    private static bool IsWeekend(DayOfWeek day) => day is DayOfWeek.Saturday or DayOfWeek.Sunday;

    private static string GetRussianName(DayOfWeek day) => day switch
    {
        DayOfWeek.Monday => "Понедельник",
        DayOfWeek.Tuesday => "Вторник",
        DayOfWeek.Wednesday => "Среда",
        DayOfWeek.Thursday => "Четверг",
        DayOfWeek.Friday => "Пятница",
        DayOfWeek.Saturday => "Суббота",
        DayOfWeek.Sunday => "Воскресенье",
        _ => "?"
    };
}

/// <summary>Дни недели (свой enum, понедельник первый).</summary>
public enum DayOfWeek
{
    /// <summary>Понедельник.</summary>
    Monday,
    /// <summary>Вторник.</summary>
    Tuesday,
    /// <summary>Среда.</summary>
    Wednesday,
    /// <summary>Четверг.</summary>
    Thursday,
    /// <summary>Пятница.</summary>
    Friday,
    /// <summary>Суббота.</summary>
    Saturday,
    /// <summary>Воскресенье.</summary>
    Sunday
}
