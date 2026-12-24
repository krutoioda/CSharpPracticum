using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 48: Git: теги.</summary>
[TaskInfo(3, 48, "git tag -a v1.0.0")]
public class Task48_GitTags : ITask
{
    /// <inheritdoc/>
    public string Title => "Git: теги";

    /// <inheritdoc/>
    public string Description => "Git-сценарий выполняется в терминале, результат в git-notes.md.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Команды и вывод сохранены в git-notes.md" };

    /// <inheritdoc/>
    public void Run()
    {
        Console.WriteLine("Задание выполняется в терминале, команды и вывод записаны в git-notes.md.");
    }
}
