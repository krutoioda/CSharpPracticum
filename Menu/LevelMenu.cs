using CSharpPracticum.Common;

namespace CSharpPracticum.Menu;

/// <summary>Меню заданий одного уровня.</summary>
public class LevelMenu
{
    private readonly string _name;
    private readonly List<(TaskInfoAttribute Info, ITask Task)> _tasks;

    /// <summary>Создаёт меню уровня.</summary>
    public LevelMenu(string name, List<(TaskInfoAttribute Info, ITask Task)> tasks)
    {
        _name = name;
        _tasks = tasks;
    }

    /// <summary>Показывает меню до выбора «Назад».</summary>
    public void Show()
    {
        while (true)
        {
            Console.WriteLine($"\n--- {_name} ---");
            foreach (var (info, task) in _tasks)
                Console.WriteLine($"{info.Number}. {task.Title}");
            Console.WriteLine("0. Назад");

            string input = ConsoleHelper.ReadText("Выберите задание: ").Trim();
            if (input is "0" or "q")
                return;

            var item = _tasks.Find(t => t.Info.Number.ToString() == input);
            if (item.Task is null)
                Console.WriteLine("Такого задания нет.");
            else
                Launch(item.Info, item.Task);
        }
    }

    private static void Launch(TaskInfoAttribute info, ITask task)
    {
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($"Задание {info.Number}. {task.Title}");
        Console.WriteLine(new string('-', 50));
        Console.WriteLine($"Описание:\n  {task.Description}\nТребования:");
        foreach (string requirement in task.Requirements)
            Console.WriteLine($"  - {requirement}");
        Console.WriteLine($"Подсказка: {info.Hint}");
        Console.WriteLine(new string('-', 50));

        try
        {
            task.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        ConsoleHelper.ReadText("\nНажмите Enter для возврата в меню...");
    }
}
