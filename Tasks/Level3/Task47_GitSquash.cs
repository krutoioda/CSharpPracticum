using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 47: Git: rebase -i (squash).</summary>
[TaskInfo(3, 47, "git rebase -i HEAD~4")]
public class Task47_GitSquash : ITask
{
    /// <inheritdoc/>
    public string Title => "Git: rebase -i (squash)";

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
