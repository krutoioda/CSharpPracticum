using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 12: Палиндром.</summary>
[TaskInfo(1, 12, "char.IsLetterOrDigit, char.ToLower")]
public class Task12_Palindrome : ITask
{
    /// <inheritdoc/>
    public string Title => "Палиндром";

    /// <inheritdoc/>
    public string Description => "Проверить, палиндром ли строка.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Без учёта регистра, пробелов и знаков", "Без LINQ Reverse" };

    /// <inheritdoc/>
    public void Run()
    {
        string text = ConsoleHelper.ReadText("Строка: ");
        Console.WriteLine(IsPalindrome(text) ? "true" : "false");
    }

    private static bool IsPalindrome(string text)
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
}
