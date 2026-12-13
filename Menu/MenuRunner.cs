using System.Reflection;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Menu;

/// <summary>Главное меню и регистрация заданий.</summary>
public class MenuRunner
{
    private static readonly string[] Levels =
    {
        "Уровень 1: Базовый", "Уровень 2: Средний", "Уровень 3: Продвинутый"
    };

    /// <summary>Запускает главное меню.</summary>
    public void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (OperatingSystem.IsWindows() && !Console.IsInputRedirected)
            Console.InputEncoding = Encoding.Unicode;

        var tasks = FindTasks();

        while (true)
        {
            Console.WriteLine("\n=== Практикум по C# ===");
            Console.WriteLine("1. Уровень 1 — Базовый (задания 1–15)");
            Console.WriteLine("2. Уровень 2 — Средний (задания 16–35)");
            Console.WriteLine("3. Уровень 3 — Продвинутый (задания 36–50)");
            Console.WriteLine("4. Выход (также 0 или q)");

            string input = ConsoleHelper.ReadText("Выберите уровень: ").Trim();
            if (input is "4" or "0" or "q")
                return;

            if (!int.TryParse(input, out int level) || level < 1 || level > Levels.Length)
            {
                Console.WriteLine("Нет такого пункта.");
                continue;
            }

            var levelTasks = tasks.Where(t => t.Info.Level == level).ToList();
            new LevelMenu(Levels[level - 1], levelTasks).Show();
        }
    }

    // Задания находятся по атрибуту, поэтому новое задание не требует правки меню.
    private static List<(TaskInfoAttribute Info, ITask Task)> FindTasks()
    {
        var result = new List<(TaskInfoAttribute Info, ITask Task)>();
        foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
        {
            var info = type.GetCustomAttribute<TaskInfoAttribute>();
            if (info is not null && Activator.CreateInstance(type) is ITask task)
                result.Add((info, task));
        }

        return result.OrderBy(t => t.Info.Number).ToList();
    }
}
