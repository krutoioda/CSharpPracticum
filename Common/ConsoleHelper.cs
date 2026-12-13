namespace CSharpPracticum.Common;

/// <summary>Безопасный ввод из консоли.</summary>
public static class ConsoleHelper
{
    /// <summary>Читает строку; при конце ввода возвращает пустую.</summary>
    public static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    /// <summary>Запрашивает целое число в диапазоне, пока ввод не станет корректным.</summary>
    public static int ReadInt(string prompt, int min = int.MinValue + 1, int max = int.MaxValue)
    {
        while (true)
        {
            if (int.TryParse(ReadText(prompt), out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"Введите целое число от {min} до {max}.");
        }
    }

    /// <summary>Запрашивает вещественное число, пока ввод не станет корректным.</summary>
    public static double ReadDouble(string prompt)
    {
        while (true)
        {
            if (double.TryParse(ReadText(prompt), out double value))
                return value;
            Console.WriteLine("Это не число, попробуйте ещё раз.");
        }
    }
}
