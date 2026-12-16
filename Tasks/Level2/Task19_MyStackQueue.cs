using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 19: Свой стек и очередь на массиве.</summary>
[TaskInfo(2, 19, "T[], Array.Resize")]
public class Task19_MyStackQueue : ITask
{
    /// <inheritdoc/>
    public string Title => "Свой стек и очередь на массиве";

    /// <inheritdoc/>
    public string Description => "Реализовать MyStack и MyQueue на массиве.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Стек: Push, Pop, Peek, Count, IsEmpty", "Очередь: Enqueue, Dequeue, Peek, Count, IsEmpty", "Удвоение массива при переполнении", "InvalidOperationException на пустой коллекции" };

    /// <inheritdoc/>
    public void Run()
    {
        var stack = new MyStack<int>();
        for (int i = 1; i <= 6; i++)
            stack.Push(i);
        Console.WriteLine($"Стек: Peek={stack.Peek()}, Count={stack.Count}");
        Console.WriteLine($"Pop: {stack.Pop()}, {stack.Pop()}; Count={stack.Count}");

        var queue = new MyQueue<string>();
        foreach (string s in new[] { "a", "b", "c", "d", "e", "f" })
            queue.Enqueue(s);
        Console.WriteLine($"Очередь: Peek={queue.Peek()}, Count={queue.Count}");
        Console.WriteLine($"Dequeue: {queue.Dequeue()}, {queue.Dequeue()}; Count={queue.Count}");

        var empty = new MyStack<int>();
        try
        {
            empty.Pop();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Пустой стек: {ex.Message}");
        }

        var emptyQueue = new MyQueue<int>();
        try
        {
            emptyQueue.Dequeue();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Пустая очередь: {ex.Message}");
        }
    }
}

/// <summary>Стек на массиве.</summary>
public class MyStack<T>
{
    private T[] _items = new T[4];

    /// <summary>Количество элементов.</summary>
    public int Count { get; private set; }

    /// <summary>Пуст ли стек.</summary>
    public bool IsEmpty => Count == 0;

    /// <summary>Кладёт элемент на вершину.</summary>
    public void Push(T item)
    {
        if (Count == _items.Length)
            Array.Resize(ref _items, _items.Length * 2);
        _items[Count++] = item;
    }

    /// <summary>Снимает элемент с вершины.</summary>
    public T Pop()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек пуст.");
        T item = _items[--Count];
        _items[Count] = default!;
        return item;
    }

    /// <summary>Возвращает вершину без удаления.</summary>
    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек пуст.");
        return _items[Count - 1];
    }
}

/// <summary>Очередь на кольцевом массиве.</summary>
public class MyQueue<T>
{
    private T[] _items = new T[4];
    private int _head;

    /// <summary>Количество элементов.</summary>
    public int Count { get; private set; }

    /// <summary>Пуста ли очередь.</summary>
    public bool IsEmpty => Count == 0;

    /// <summary>Добавляет элемент в конец.</summary>
    public void Enqueue(T item)
    {
        if (Count == _items.Length)
            Grow();
        _items[(_head + Count) % _items.Length] = item;
        Count++;
    }

    /// <summary>Забирает элемент из начала.</summary>
    public T Dequeue()
    {
        if (IsEmpty) throw new InvalidOperationException("Очередь пуста.");
        T item = _items[_head];
        _items[_head] = default!;
        _head = (_head + 1) % _items.Length;
        Count--;
        return item;
    }

    /// <summary>Возвращает первый элемент без удаления.</summary>
    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Очередь пуста.");
        return _items[_head];
    }

    private void Grow()
    {
        var bigger = new T[_items.Length * 2];
        for (int i = 0; i < Count; i++)
            bigger[i] = _items[(_head + i) % _items.Length];
        _items = bigger;
        _head = 0;
    }
}
