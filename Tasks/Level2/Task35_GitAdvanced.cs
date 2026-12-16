using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 35: Git: PR, Conventional Commits, rebase.</summary>
[TaskInfo(2, 35, "git branch, push, rebase -i")]
public class Task35_GitAdvanced : ITask
{
    /// <inheritdoc/>
    public string Title => "Git: PR, Conventional Commits, rebase";

    /// <inheritdoc/>
    public string Description => "Продвинутый git-сценарий: ветка, Pull Request, rebase.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { ".gitignore и .editorconfig", "Ветка feature/task-35 и Pull Request", "Squash-merge", "git rebase -i HEAD~3", "git log --oneline в git-notes.md" };

    /// <inheritdoc/>
    public void Run()
    {
        Console.WriteLine("Задание выполняется в терминале и на GitHub.");
        Console.WriteLine("Команды и результат записаны в git-notes.md (раздел Task 35).");
    }
}
