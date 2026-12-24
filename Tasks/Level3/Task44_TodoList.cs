using System.Text.Encodings.Web;
using System.Text.Json;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 44: Мини-проект Todo List.</summary>
[TaskInfo(3, 44, "System.Text.Json, CRUD")]
public class Task44_TodoList : ITask
{
    /// <inheritdoc/>
    public string Title => "Мини-проект Todo List";

    /// <inheritdoc/>
    public string Description => "Консольный список задач с сохранением в JSON.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "TaskItem, TaskRepository, TaskService", "Добавить, показать, выполнить, удалить", "System.Text.Json и файл tasks.json", "Меню и обработка ошибок" };

    /// <inheritdoc/>
    public void Run()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "tasks.json");
        var service = new TaskService(new TaskRepository(path));

        while (true)
        {
            Console.WriteLine("\n1. Добавить  2. Показать все  3. Отметить выполненной  4. Удалить  0. Назад");
            string choice = ConsoleHelper.ReadText("Действие: ").Trim();
            try
            {
                switch (choice)
                {
                    case "1":
                        service.Add(ConsoleHelper.ReadText("Название задачи: "));
                        Console.WriteLine("Задача добавлена.");
                        break;
                    case "2":
                        PrintAll(service);
                        break;
                    case "3":
                        Console.WriteLine(service.MarkDone(ConsoleHelper.ReadInt("Номер задачи: ", 1)) ? "Готово." : "Такой задачи нет.");
                        break;
                    case "4":
                        Console.WriteLine(service.Remove(ConsoleHelper.ReadInt("Номер задачи: ", 1)) ? "Удалено." : "Такой задачи нет.");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Нет такого пункта.");
                        break;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    private static void PrintAll(TaskService service)
    {
        var items = service.GetAll();
        if (items.Count == 0)
        {
            Console.WriteLine("Список пуст.");
            return;
        }

        foreach (TaskItem item in items)
            Console.WriteLine($"{item.Id}. [{(item.IsDone ? "x" : " ")}] {item.Title}");
    }
}

/// <summary>Задача из списка.</summary>
public class TaskItem
{
    /// <summary>Номер задачи.</summary>
    public int Id { get; set; }

    /// <summary>Название.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Выполнена ли задача.</summary>
    public bool IsDone { get; set; }
}

/// <summary>Хранилище задач в JSON-файле.</summary>
public class TaskRepository
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string _path;
    private List<TaskItem> _items = new();

    /// <summary>Открывает хранилище и загружает задачи из файла.</summary>
    public TaskRepository(string path)
    {
        _path = path;
        Load();
    }

    /// <summary>Все задачи.</summary>
    public IReadOnlyList<TaskItem> GetAll() => _items;

    /// <summary>Ищет задачу по номеру.</summary>
    public TaskItem? Find(int id) => _items.Find(t => t.Id == id);

    /// <summary>Следующий свободный номер.</summary>
    public int NextId() => _items.Count == 0 ? 1 : _items.Max(t => t.Id) + 1;

    /// <summary>Добавляет задачу и сохраняет файл.</summary>
    public void Add(TaskItem item)
    {
        _items.Add(item);
        Save();
    }

    /// <summary>Удаляет задачу; false, если её нет.</summary>
    public bool Remove(int id)
    {
        bool removed = _items.RemoveAll(t => t.Id == id) > 0;
        if (removed) Save();
        return removed;
    }

    /// <summary>Сохраняет все задачи в файл.</summary>
    public void Save() => File.WriteAllText(_path, JsonSerializer.Serialize(_items, Options));

    private void Load()
    {
        if (!File.Exists(_path)) return;

        try
        {
            _items = JsonSerializer.Deserialize<List<TaskItem>>(File.ReadAllText(_path)) ?? new List<TaskItem>();
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            Console.WriteLine($"Не удалось прочитать {_path}: {ex.Message}. Начинаем с пустого списка.");
            _items = new List<TaskItem>();
        }
    }
}

/// <summary>Бизнес-логика списка задач.</summary>
public class TaskService
{
    private readonly TaskRepository _repository;

    /// <summary>Создаёт сервис поверх хранилища.</summary>
    public TaskService(TaskRepository repository) => _repository = repository;

    /// <summary>Все задачи.</summary>
    public IReadOnlyList<TaskItem> GetAll() => _repository.GetAll();

    /// <summary>Добавляет задачу с проверкой названия.</summary>
    public void Add(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Название не может быть пустым.");
        _repository.Add(new TaskItem { Id = _repository.NextId(), Title = title.Trim() });
    }

    /// <summary>Отмечает задачу выполненной.</summary>
    public bool MarkDone(int id)
    {
        TaskItem? item = _repository.Find(id);
        if (item is null) return false;
        item.IsDone = true;
        _repository.Save();
        return true;
    }

    /// <summary>Удаляет задачу.</summary>
    public bool Remove(int id) => _repository.Remove(id);
}
