using System.Globalization;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 14: Возраст по дате рождения.</summary>
[TaskInfo(1, 14, "DateTime.TryParseExact, AddMonths")]
public class Task14_Age : ITask
{
    /// <inheritdoc/>
    public string Title => "Возраст по дате рождения";

    /// <inheritdoc/>
    public string Description => "Возраст в годах, месяцах и днях.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "TryParseExact", "Учесть, был ли день рождения", "Некорректная дата не роняет" };

    /// <inheritdoc/>
    public void Run()
    {
        string input = ConsoleHelper.ReadText("Дата рождения (дд.мм.гггг): ").Trim();
        bool parsed = DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime birth);

        if (!parsed || birth > DateTime.Today)
        {
            Console.WriteLine("Некорректная дата.");
            return;
        }

        var (years, months, days) = CalculateAge(birth, DateTime.Today);
        Console.WriteLine($"{years} лет, {months} месяцев, {days} дней");
    }

    private static (int Years, int Months, int Days) CalculateAge(DateTime birth, DateTime today)
    {
        int totalMonths = (today.Year - birth.Year) * 12 + today.Month - birth.Month;
        if (birth.AddMonths(totalMonths) > today)
            totalMonths--;

        int days = (today - birth.AddMonths(totalMonths)).Days;
        return (totalMonths / 12, totalMonths % 12, days);
    }
}
