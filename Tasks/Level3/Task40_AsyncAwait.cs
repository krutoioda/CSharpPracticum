using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 40: async/await и исключения.</summary>
[TaskInfo(3, 40, "async Task, await, try/catch")]
public class Task40_AsyncAwait : ITask
{
    /// <inheritdoc/>
    public string Title => "async/await и исключения";

    /// <inheritdoc/>
    public string Description => "Асинхронное скачивание с обработкой ошибок.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "DownloadAsync с Task.Delay(1000)", "ArgumentException для пустого url", "await в try/catch", "Успешный и ошибочный вызов" };

    /// <inheritdoc/>
    public void Run() => DemoAsync().GetAwaiter().GetResult();

    private static async Task DemoAsync()
    {
        try
        {
            string result = await DownloadAsync("https://example.com");
            Console.WriteLine($"Успех: {result}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        try
        {
            string result = await DownloadAsync("");
            Console.WriteLine($"Успех: {result}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка поймана, программа не упала: {ex.Message}");
        }
    }

    private static async Task<string> DownloadAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL не может быть пустым.", nameof(url));

        Console.WriteLine($"Скачиваю {url}...");
        await Task.Delay(1000);
        return $"получено {url.Length * 100} байт";
    }
}
