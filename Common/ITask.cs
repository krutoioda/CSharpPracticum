namespace CSharpPracticum.Common;

/// <summary>Контракт задания практикума.</summary>
public interface ITask
{
    /// <summary>Название задания.</summary>
    string Title { get; }

    /// <summary>Что нужно сделать.</summary>
    string Description { get; }

    /// <summary>Требования к решению.</summary>
    string[] Requirements { get; }

    /// <summary>Запускает решение.</summary>
    void Run();
}
