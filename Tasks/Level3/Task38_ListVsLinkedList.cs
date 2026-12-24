using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 38: List и LinkedList.</summary>
[TaskInfo(3, 38, "Insert, AddAfter")]
public class Task38_ListVsLinkedList : ITask
{
    /// <inheritdoc/>
    public string Title => "List и LinkedList";

    /// <inheritdoc/>
    public string Description => "Сравнить вставку в середину List и LinkedList.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "По 100 000 элементов", "1000 вставок в середину", "Stopwatch", "Вывод в комментарии" };

    private const int Size = 100_000;
    private const int Inserts = 1_000;

    /// <inheritdoc/>
    public void Run()
    {
        var list = new List<int>(Enumerable.Range(0, Size));
        var linked = new LinkedList<int>(Enumerable.Range(0, Size));

        var watch = Stopwatch.StartNew();
        for (int i = 0; i < Inserts; i++)
            list.Insert(list.Count / 2, -i);
        watch.Stop();
        Console.WriteLine($"List: вставка {Inserts} элементов в середину - {watch.Elapsed.TotalMilliseconds:F2} мс");

        watch.Restart();
        LinkedListNode<int> middle = linked.First!;
        for (int i = 0; i < Size / 2; i++)
            middle = middle.Next!;
        for (int i = 0; i < Inserts; i++)
            linked.AddAfter(middle, -i);
        watch.Stop();
        Console.WriteLine($"LinkedList: вставка {Inserts} элементов в середину - {watch.Elapsed.TotalMilliseconds:F2} мс");

        long sink = 0;
        watch.Restart();
        for (int i = 0; i < Inserts; i++)
            sink += list[list.Count / 2];
        watch.Stop();
        Console.WriteLine($"List: {Inserts} обращений по индексу - {watch.Elapsed.TotalMilliseconds:F2} мс");

        watch.Restart();
        for (int i = 0; i < Inserts; i++)
            sink += linked.ElementAt(linked.Count / 2);
        watch.Stop();
        Console.WriteLine($"LinkedList: {Inserts} обращений по индексу - {watch.Elapsed.TotalMilliseconds:F2} мс");
        GC.KeepAlive(sink);

        // List хранит элементы в массиве: при вставке в середину нужно сдвинуть всё, что правее,
        // это O(n). LinkedList вставляет за O(1), если уже есть ссылка на узел (мы нашли середину один раз).
        // Зато у LinkedList нет индексов: чтобы дойти до элемента, нужно идти по цепочке с начала, это O(n),
        // а у List доступ по индексу мгновенный. Итог: LinkedList выигрывает на вставках, проигрывает на поиске.
    }
}
