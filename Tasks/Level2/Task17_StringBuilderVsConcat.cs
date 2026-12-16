using System.Diagnostics;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 17: StringBuilder против конкатенации.</summary>
[TaskInfo(2, 17, "Stopwatch, StringBuilder")]
public class Task17_StringBuilderVsConcat : ITask
{
    /// <inheritdoc/>
    public string Title => "StringBuilder против конкатенации";

    /// <inheritdoc/>
    public string Description => "Сравнить скорость сборки строки через + и StringBuilder.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "10 000 чисел двумя способами", "Stopwatch", "Вывести оба времени и разницу", "Объяснение в комментарии" };

    private const int Count = 10_000;

    /// <inheritdoc/>
    public void Run()
    {
        var watch = Stopwatch.StartNew();
        string concatenated = string.Empty;
        for (int i = 0; i < Count; i++)
            concatenated += i;
        watch.Stop();
        double concatMs = watch.Elapsed.TotalMilliseconds;

        watch.Restart();
        var builder = new StringBuilder();
        for (int i = 0; i < Count; i++)
            builder.Append(i);
        string built = builder.ToString();
        watch.Stop();
        double builderMs = watch.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Конкатенация: {concatMs:F2} мс");
        Console.WriteLine($"StringBuilder: {builderMs:F2} мс");
        Console.WriteLine($"Разница: {concatMs - builderMs:F2} мс");
        Console.WriteLine($"Содержимое одинаковое: {(concatenated == built ? "да" : "нет")}");

        // Строки в C# неизменяемы: каждое += создаёт новую строку и копирует в неё всё старое
        // содержимое, поэтому время растёт квадратично. StringBuilder хранит изменяемый буфер
        // и дописывает в него без копирования всего текста, поэтому работает почти линейно.
    }
}
