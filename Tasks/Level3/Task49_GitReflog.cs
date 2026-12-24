using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 49: Git: восстановление через reflog.</summary>
[TaskInfo(3, 49, "git reflog, git reset --hard")]
public class Task49_GitReflog : ITask
{
    /// <inheritdoc/>
    public string Title => "Git: восстановление через reflog";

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
