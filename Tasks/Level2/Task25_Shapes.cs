using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 25: IShape и сортировка фигур.</summary>
[TaskInfo(2, 25, "interface, List.Sort")]
public class Task25_Shapes : ITask
{
    /// <inheritdoc/>
    public string Title => "IShape и сортировка фигур";

    /// <inheritdoc/>
    public string Description => "Реализовать фигуры и отсортировать их по площади.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "IShape: Area и Perimeter", "Circle, Rectangle, Triangle", "5+ фигур в List<IShape>", "Сортировка по площади, вывод до и после" };

    /// <inheritdoc/>
    public void Run()
    {
        var shapes = new List<IShape>
        {
            new Circle(3), new Rectangle(4, 5), new Triangle(3, 4, 5),
            new Circle(1), new Rectangle(2, 2), new Triangle(6, 6, 6)
        };

        Print("До сортировки:", shapes);
        shapes.Sort((a, b) => a.Area().CompareTo(b.Area()));
        Print("После сортировки по площади:", shapes);
    }

    private static void Print(string title, List<IShape> shapes)
    {
        Console.WriteLine(title);
        foreach (IShape shape in shapes)
            Console.WriteLine($"  {shape.GetType().Name,-10} площадь={shape.Area():F2}, периметр={shape.Perimeter():F2}");
    }
}

/// <summary>Геометрическая фигура.</summary>
public interface IShape
{
    /// <summary>Площадь.</summary>
    double Area();

    /// <summary>Периметр.</summary>
    double Perimeter();
}

/// <summary>Круг.</summary>
public class Circle : IShape
{
    private readonly double _radius;

    /// <summary>Создаёт круг.</summary>
    public Circle(double radius) => _radius = radius;

    /// <inheritdoc/>
    public double Area() => Math.PI * _radius * _radius;

    /// <inheritdoc/>
    public double Perimeter() => 2 * Math.PI * _radius;
}

/// <summary>Прямоугольник.</summary>
public class Rectangle : IShape
{
    private readonly double _width;
    private readonly double _height;

    /// <summary>Создаёт прямоугольник.</summary>
    public Rectangle(double width, double height)
    {
        _width = width;
        _height = height;
    }

    /// <inheritdoc/>
    public double Area() => _width * _height;

    /// <inheritdoc/>
    public double Perimeter() => 2 * (_width + _height);
}

/// <summary>Треугольник по трём сторонам.</summary>
public class Triangle : IShape
{
    private readonly double _a;
    private readonly double _b;
    private readonly double _c;

    /// <summary>Создаёт треугольник.</summary>
    public Triangle(double a, double b, double c)
    {
        _a = a;
        _b = b;
        _c = c;
    }

    /// <inheritdoc/>
    public double Area()
    {
        double p = Perimeter() / 2;
        return Math.Sqrt(p * (p - _a) * (p - _b) * (p - _c));
    }

    /// <inheritdoc/>
    public double Perimeter() => _a + _b + _c;
}
