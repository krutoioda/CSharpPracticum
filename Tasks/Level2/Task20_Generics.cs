using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 20: Обобщения: Swap и Max.</summary>
[TaskInfo(2, 20, "where T : IComparable<T>")]
public class Task20_Generics : ITask
{
    /// <inheritdoc/>
    public string Title => "Обобщения: Swap и Max";

    /// <inheritdoc/>
    public string Description => "Написать обобщённые методы Swap и Max.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Swap без ограничений", "Max с ограничением IComparable", "Демонстрация на int, string, double" };

    /// <inheritdoc/>
    public void Run()
    {
        int a = 1, b = 2;
        Swap(ref a, ref b);
        Console.WriteLine($"int: a={a}, b={b}, Max={Max(a, b)}");

        string s1 = "яблоко", s2 = "арбуз";
        Swap(ref s1, ref s2);
        Console.WriteLine($"string: s1={s1}, s2={s2}, Max={Max(s1, s2)}");

        double x = 1.5, y = -3.2;
        Swap(ref x, ref y);
        Console.WriteLine($"double: x={x}, y={y}, Max={Max(x, y)}");
    }

    private static void Swap<T>(ref T a, ref T b) => (a, b) = (b, a);

    private static T Max<T>(T a, T b) where T : IComparable<T> =>
        a.CompareTo(b) >= 0 ? a : b;
}
