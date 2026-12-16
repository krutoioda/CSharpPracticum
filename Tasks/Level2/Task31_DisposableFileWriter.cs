using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 31: IDisposable и using.</summary>
[TaskInfo(2, 31, "IDisposable, using, StreamWriter")]
public class Task31_DisposableFileWriter : ITask
{
    /// <inheritdoc/>
    public string Title => "IDisposable и using";

    /// <inheritdoc/>
    public string Description => "Класс для записи в файл с IDisposable.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "FileWriter с StreamWriter", "Dispose закрывает файл", "using-блок", "using var (C# 8+)" };

    /// <inheritdoc/>
    public void Run()
    {
        string path = Path.Combine(Path.GetTempPath(), "practicum_task31.txt");

        var writer = new FileWriter(path);
        using (writer)
        {
            writer.WriteLine("Строка из блока using");
        }

        bool written = writer.WriteLine("Запись после закрытия");
        Console.WriteLine($"Запись после using: {(written ? "прошла" : "пропущена, файл закрыт")}");
        writer.Dispose();
        Console.WriteLine("Повторный Dispose прошёл без ошибки.");

        DemoUsingDeclaration(path + ".2");
        Console.WriteLine($"Содержимое файла: {File.ReadAllText(path).Trim()}");
    }

    private static void DemoUsingDeclaration(string path)
    {
        using var writer = new FileWriter(path);
        writer.WriteLine("Строка из using var");
        Console.WriteLine("Метод закончится, и файл закроется автоматически.");
    }
}

/// <summary>Запись строк в файл с освобождением ресурсов.</summary>
public sealed class FileWriter : IDisposable
{
    private readonly StreamWriter _writer;
    private bool _disposed;

    /// <summary>Открывает файл для записи.</summary>
    public FileWriter(string path) => _writer = new StreamWriter(path, false);

    /// <summary>Пишет строку; после закрытия возвращает false и ничего не делает.</summary>
    public bool WriteLine(string text)
    {
        if (_disposed) return false;
        _writer.WriteLine(text);
        return true;
    }

    /// <summary>Закрывает файл (повторный вызов безопасен).</summary>
    public void Dispose()
    {
        if (_disposed) return;
        _writer.Dispose();
        _disposed = true;
    }
}
