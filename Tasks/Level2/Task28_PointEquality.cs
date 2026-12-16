using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 28: Equals и GetHashCode для Point.</summary>
[TaskInfo(2, 28, "IEquatable<T>, HashCode.Combine")]
public class Task28_PointEquality : ITask
{
    /// <inheritdoc/>
    public string Title => "Equals и GetHashCode для Point";

    /// <inheritdoc/>
    public string Description => "Переопределить Equals и GetHashCode для Point.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Equals(object) и GetHashCode", "IEquatable<Point>", "Одинаковые координаты равны", "HashSet не берёт дубликаты" };

    /// <inheritdoc/>
    public void Run()
    {
        var a = new Point(1, 2);
        var b = new Point(1, 2);
        var c = new Point(3, 4);
        Console.WriteLine($"{a} равна {b}: {a.Equals(b)}");
        Console.WriteLine($"{a} равна {c}: {a.Equals(c)}");

        var set = new HashSet<Point> { a, b, c };
        Console.WriteLine($"В HashSet после добавления трёх точек (одна дубликат): {set.Count}");
    }
}

/// <summary>Точка на плоскости.</summary>
public class Point : IEquatable<Point>
{
    /// <summary>Создаёт точку.</summary>
    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    /// <summary>Координата X.</summary>
    public int X { get; }

    /// <summary>Координата Y.</summary>
    public int Y { get; }

    /// <inheritdoc/>
    public bool Equals(Point? other) => other is not null && X == other.X && Y == other.Y;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as Point);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(X, Y);

    /// <inheritdoc/>
    public override string ToString() => $"({X}; {Y})";
}
