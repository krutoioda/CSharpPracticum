using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 46: Git: stash и stash pop.</summary>
[TaskInfo(3, 46, "git stash, git stash list, git stash pop")]
public class Task46_GitStash : ITask
{
    /// <inheritdoc/>
    public string Title => "Git: stash и stash pop";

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
