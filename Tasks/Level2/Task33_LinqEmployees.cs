using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 33: LINQ: сотрудники.</summary>
[TaskInfo(2, 33, "OrderByDescending, GroupBy, Where")]
public class Task33_LinqEmployees : ITask
{
    /// <inheritdoc/>
    public string Title => "LINQ: сотрудники";

    /// <inheritdoc/>
    public string Description => "LINQ-запросы по списку сотрудников.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "10+ сотрудников", "Топ-3 по зарплате", "Средняя зарплата по отделам (GroupBy и Average)", "Старше 30 (Where)" };

    /// <inheritdoc/>
    public void Run()
    {
        var employees = new List<Employee>
        {
            new("Иван", 34, 120000m, "IT"), new("Мария", 28, 95000m, "IT"),
            new("Пётр", 45, 150000m, "Финансы"), new("Ольга", 31, 110000m, "Финансы"),
            new("Сергей", 25, 70000m, "Продажи"), new("Анна", 38, 130000m, "Продажи"),
            new("Дмитрий", 29, 85000m, "IT"), new("Елена", 52, 160000m, "Руководство"),
            new("Алексей", 30, 90000m, "Продажи"), new("Наталья", 41, 105000m, "Финансы"),
            new("Кирилл", 23, 60000m, "IT")
        };

        Console.WriteLine("Топ-3 по зарплате:");
        foreach (Employee e in employees.OrderByDescending(e => e.Salary).Take(3))
            Console.WriteLine($"  {e.Name}: {e.Salary}");

        Console.WriteLine("Средняя зарплата по отделам:");
        foreach (var group in employees.GroupBy(e => e.Department))
            Console.WriteLine($"  {group.Key}: {group.Average(e => e.Salary):F0}");

        Console.WriteLine("Старше 30 лет:");
        foreach (Employee e in employees.Where(e => e.Age > 30))
            Console.WriteLine($"  {e.Name}, {e.Age}");
    }
}

/// <summary>Сотрудник.</summary>
public class Employee
{
    /// <summary>Создаёт сотрудника.</summary>
    public Employee(string name, int age, decimal salary, string department)
    {
        Name = name;
        Age = age;
        Salary = salary;
        Department = department;
    }

    /// <summary>Имя.</summary>
    public string Name { get; }

    /// <summary>Возраст.</summary>
    public int Age { get; }

    /// <summary>Зарплата.</summary>
    public decimal Salary { get; }

    /// <summary>Отдел.</summary>
    public string Department { get; }
}
