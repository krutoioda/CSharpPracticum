using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 11: Диагональ матрицы N×N.</summary>
[TaskInfo(1, 11, "int[,]")]
public class Task11_Diagonal : ITask
{
    /// <inheritdoc/>
    public string Title => "Диагональ матрицы N×N";

    /// <inheritdoc/>
    public string Description => "Сумма элементов главной диагонали.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "N вводится, минимум 2", "Без LINQ, один цикл for" };

    /// <inheritdoc/>
    public void Run()
    {
        int n = ConsoleHelper.ReadInt("N (2-20): ", 2, 20);
        int[,] matrix = CreateMatrix(n);

        int sum = 0;
        for (int i = 0; i < n; i++)
            sum += matrix[i, i];

        Console.WriteLine($"Сумма диагонали: {sum}");
    }

    private static int[,] CreateMatrix(int n)
    {
        var matrix = new int[n, n];
        for (int row = 0; row < n; row++)
        {
            for (int col = 0; col < n; col++)
            {
                matrix[row, col] = Random.Shared.Next(1, 100);
                Console.Write($"{matrix[row, col],4}");
            }

            Console.WriteLine();
        }

        return matrix;
    }
}
