namespace CSharpPracticum.Common;

/// <summary>Метаданные задания: уровень, номер и подсказка.</summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class TaskInfoAttribute : Attribute
{
    /// <summary>Создаёт описание задания.</summary>
    public TaskInfoAttribute(int level, int number, string hint)
    {
        Level = level;
        Number = number;
        Hint = hint;
    }

    /// <summary>Уровень сложности.</summary>
    public int Level { get; }

    /// <summary>Номер задания.</summary>
    public int Number { get; }

    /// <summary>Какие классы и методы использовать.</summary>
    public string Hint { get; }
}
