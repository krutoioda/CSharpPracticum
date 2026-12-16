using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 16: Методы расширения для string.</summary>
[TaskInfo(2, 16, "this string, static class")]
public class Task16_StringExtensions : ITask
{
    /// <inheritdoc/>
    public string Title => "Методы расширения для string";

    /// <inheritdoc/>
    public string Description => "Написать extension-методы IsPalindrome, WordCount, ReverseString.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Статический класс StringExtensions", "public static и this string", "Демонстрация на 2-3 строках" };

    /// <inheritdoc/>
    public void Run()
    {
        foreach (string text in new[] { "abc", "А роза упала на лапу Азора", "раз два три" })
            Console.WriteLine($"'{text}': палиндром={text.IsPalindrome()}, слов={text.WordCount()}, реверс={text.ReverseString()}");
    }
}

/// <summary>Методы расширения для строк.</summary>
public static class StringExtensions
{
    /// <summary>Проверяет палиндром без учёта регистра, пробелов и знаков препинания.</summary>
    public static bool IsPalindrome(this string text)
    {
        int left = 0;
        int right = text.Length - 1;
        while (left < right)
        {
            if (!char.IsLetterOrDigit(text[left])) left++;
            else if (!char.IsLetterOrDigit(text[right])) right--;
            else if (char.ToLower(text[left++]) != char.ToLower(text[right--])) return false;
        }

        return true;
    }

    /// <summary>Считает слова, разделённые пробельными символами.</summary>
    public static int WordCount(this string text) =>
        text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

    /// <summary>Переворачивает строку.</summary>
    public static string ReverseString(this string text)
    {
        char[] chars = text.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }
}
