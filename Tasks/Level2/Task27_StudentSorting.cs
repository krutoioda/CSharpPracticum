using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 27: IComparable и IComparer для Student.</summary>
[TaskInfo(2, 27, "IComparable<T>, IComparer<T>")]
public class Task27_StudentSorting : ITask
{
    /// <inheritdoc/>
    public string Title => "IComparable и IComparer для Student";

    /// <inheritdoc/>
    public string Description => "Научить Student сортироваться двумя способами.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "IComparable по среднему баллу по убыванию", "ByNameComparer по имени", "Обе сортировки на List<Student>" };

    /// <inheritdoc/>
    public void Run()
    {
        var students = new List<Student>
        {
            new("Мария", 4.5), new("Алексей", 3.8), new("Борис", 4.9), new("Анна", 4.1)
        };

        students.Sort();
        Print("По среднему баллу (убывание):", students);

        students.Sort(new ByNameComparer());
        Print("По имени:", students);
    }

    private static void Print(string title, List<Student> students)
    {
        Console.WriteLine(title);
        foreach (Student student in students)
            Console.WriteLine($"  {student.Name,-8} {student.AverageGrade:F1}");
    }
}

/// <summary>Студент.</summary>
public class Student : IComparable<Student>
{
    /// <summary>Создаёт студента.</summary>
    public Student(string name, double averageGrade)
    {
        Name = name;
        AverageGrade = averageGrade;
    }

    /// <summary>Имя.</summary>
    public string Name { get; }

    /// <summary>Средний балл.</summary>
    public double AverageGrade { get; }

    /// <inheritdoc/>
    public int CompareTo(Student? other)
    {
        if (other is null) return 1;
        return other.AverageGrade.CompareTo(AverageGrade);
    }
}

/// <summary>Сравнение студентов по имени.</summary>
public class ByNameComparer : IComparer<Student>
{
    /// <inheritdoc/>
    public int Compare(Student? x, Student? y) =>
        string.Compare(x?.Name, y?.Name, StringComparison.CurrentCulture);
}
