using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 10: Сортировка пузырьком и вставками.</summary>
[TaskInfo(1, 10, "System.Diagnostics.Stopwatch")]
public class Task10_Sorting : ITask
{
    /// <inheritdoc/>
    public string Title => "Сортировка пузырьком и вставками";

    /// <inheritdoc/>
    public string Description => "Отсортировать массив двумя алгоритмами.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Без LINQ и Array.Sort", "Stopwatch, 10 000 элементов" };

    /// <inheritdoc/>
    public void Run()
    {
        int[] first = new int[10_000];
        for (int i = 0; i < first.Length; i++)
            first[i] = Random.Shared.Next(100_000);
        int[] second = (int[])first.Clone();

        Measure("Пузырёк", first, BubbleSort);
        Measure("Вставки", second, InsertionSort);
        Console.WriteLine($"Результаты совпадают: {(AreEqual(first, second) ? "да" : "нет")}");
    }

    private static void Measure(string name, int[] data, Action<int[]> sort)
    {
        var watch = Stopwatch.StartNew();
        sort(data);
        watch.Stop();
        Console.WriteLine($"{name}: {watch.Elapsed.TotalMilliseconds:F1} мс");
    }

    private static void BubbleSort(int[] a)
    {
        for (int pass = 0; pass < a.Length - 1; pass++)
        {
            bool swapped = false;
            for (int i = 0; i < a.Length - 1 - pass; i++)
            {
                if (a[i] <= a[i + 1]) continue;
                (a[i], a[i + 1]) = (a[i + 1], a[i]);
                swapped = true;
            }

            if (!swapped) return;
        }
    }

    private static void InsertionSort(int[] a)
    {
        for (int i = 1; i < a.Length; i++)
        {
            int current = a[i];
            int j = i - 1;
            while (j >= 0 && a[j] > current)
            {
                a[j + 1] = a[j];
                j--;
            }

            a[j + 1] = current;
        }
    }

    private static bool AreEqual(int[] a, int[] b)
    {
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
            if (a[i] != b[i]) return false;
        return true;
    }
}
