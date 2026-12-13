using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 15: Git: локальный репозиторий.</summary>
[TaskInfo(1, 15, "git init, branch, merge, log")]
public class Task15_GitBasics : ITask
{
    /// <inheritdoc/>
    public string Title => "Git: локальный репозиторий";

    /// <inheritdoc/>
    public string Description => "Репозиторий, ветка, merge, разрешение конфликта.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "2-3 коммита", "Ветка feature/git-basics", "Конфликт в README.md", "git log в git-notes.md" };

    /// <inheritdoc/>
    public void Run()
    {
        Console.WriteLine("Задание выполняется в терминале, вывод сохранён в git-notes.md.");
        Console.WriteLine("Проверка: git log --graph --oneline --all");
    }
}
