using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 43: Порядок catch.</summary>
[TaskInfo(3, 43, "catch, finally")]
public class Task43_ExceptionOrder : ITask
{
    /// <inheritdoc/>
    public string Title => "Порядок catch";

    /// <inheritdoc/>
    public string Description => "Несколько типов исключений и порядок catch.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "FormatException, DivideByZeroException, CustomException", "catch от частного к общему", "Три сценария", "finally с выводом завершено" };

    /// <inheritdoc/>
    public void Run()
    {
        foreach (string scenario in new[] { "format", "zero", "custom" })
            Handle(scenario);
    }

    // Блоки catch проверяются сверху вниз, срабатывает первый подходящий.
    // Если поставить catch (Exception) выше частных, он перехватит всё, а частные блоки
    // станут недостижимыми: компилятор в этом случае выдаёт ошибку CS0160.
    private static void Handle(string scenario)
    {
        try
        {
            Console.WriteLine($"Результат: {Process(scenario)}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"[{scenario}] FormatException: {ex.Message}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"[{scenario}] DivideByZeroException: {ex.Message}");
        }
        catch (CustomException ex)
        {
            Console.WriteLine($"[{scenario}] CustomException: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{scenario}] Другая ошибка: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("завершено");
        }
    }

    private static int Process(string scenario) => scenario switch
    {
        "format" => int.Parse("abc"),
        "zero" => Divide(10, 0),
        _ => throw new CustomException("Своя ошибка приложения.")
    };

    private static int Divide(int a, int b) => a / b;
}

/// <summary>Своё исключение для демонстрации.</summary>
public class CustomException : Exception
{
    /// <summary>Создаёт исключение с сообщением.</summary>
    public CustomException(string message) : base(message)
    {
    }
}
