using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 5: Таблица умножения 10×10.</summary>
[TaskInfo(1, 5, "выравнивание {value,4}")]
public class Task05_MultiplicationTable : ITask
{
    /// <inheritdoc/>
    public string Title => "Таблица умножения 10×10";

    /// <inheritdoc/>
    public string Description => "Вывести таблицу умножения.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Вложенные for", "Ровные столбцы" };

    private const int Size = 10;

    /// <inheritdoc/>
    public void Run()
    {
        Console.Write("    ");
        for (int col = 1; col <= Size; col++)
            Console.Write($"{col,4}");
        Console.WriteLine();

        for (int row = 1; row <= Size; row++)
        {
            Console.Write($"{row,4}");
            for (int col = 1; col <= Size; col++)
                Console.Write($"{row * col,4}");
            Console.WriteLine();
        }
    }
}
