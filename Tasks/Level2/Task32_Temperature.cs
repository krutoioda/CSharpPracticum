using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 32: Свойства с валидацией (Temperature).</summary>
[TaskInfo(2, 32, "property set, ArgumentOutOfRangeException")]
public class Task32_Temperature : ITask
{
    /// <inheritdoc/>
    public string Title => "Свойства с валидацией (Temperature)";

    /// <inheritdoc/>
    public string Description => "Класс Temperature с проверкой значения в set.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Celsius не ниже -273.15", "ArgumentOutOfRangeException при ошибке", "Fahrenheit только для чтения" };

    /// <inheritdoc/>
    public void Run()
    {
        var temperature = new Temperature(25);
        Console.WriteLine($"{temperature.Celsius} C = {temperature.Fahrenheit} F");

        temperature.Celsius = 100;
        Console.WriteLine($"{temperature.Celsius} C = {temperature.Fahrenheit} F");

        try
        {
            temperature.Celsius = -300;
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Ошибка: -300 C ниже абсолютного нуля, значение отклонено.");
        }
    }
}

/// <summary>Температура с проверкой допустимых значений.</summary>
public class Temperature
{
    private const double AbsoluteZero = -273.15;
    private double _celsius;

    /// <summary>Создаёт температуру в градусах Цельсия.</summary>
    public Temperature(double celsius) => Celsius = celsius;

    /// <summary>Градусы Цельсия (не ниже абсолютного нуля).</summary>
    public double Celsius
    {
        get => _celsius;
        set
        {
            if (value < AbsoluteZero)
                throw new ArgumentOutOfRangeException(nameof(value), value, "Температура ниже абсолютного нуля.");
            _celsius = value;
        }
    }

    /// <summary>Градусы Фаренгейта.</summary>
    public double Fahrenheit => Celsius * 9 / 5 + 32;
}
