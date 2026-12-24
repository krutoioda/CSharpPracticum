using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 50: Git: симуляция bisect.</summary>
[TaskInfo(3, 50, "git bisect start, good, bad")]
public class Task50_GitBisect : ITask
{
    /// <inheritdoc/>
    public string Title => "Git: симуляция bisect";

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
