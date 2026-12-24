using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 45: Мини-проект Библиотека и тесты.</summary>
[TaskInfo(3, 45, "xUnit, Assert.Throws")]
public class Task45_LibraryProject : ITask
{
    /// <inheritdoc/>
    public string Title => "Мини-проект Библиотека и тесты";

    /// <inheritdoc/>
    public string Description => "Классы библиотеки с выдачей, возвратом и лимитом.";

    /// <inheritdoc/>
    public string[] Requirements => new[] { "Book, Reader, Library", "Не больше 3 книг на читателя", "Исключения при ошибках", "Тесты xUnit: dotnet test" };

    /// <inheritdoc/>
    public void Run()
    {
        var library = new Library();
        var reader = new Reader("Ярослав");
        var books = new[]
        {
            new Book("Война и мир", "Толстой"), new Book("Идиот", "Достоевский"),
            new Book("Мастер и Маргарита", "Булгаков"), new Book("Отцы и дети", "Тургенев")
        };

        foreach (Book book in books)
        {
            try
            {
                library.Borrow(reader, book);
                Console.WriteLine($"Выдано: {book.Title}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        library.Return(reader, books[0]);
        Console.WriteLine($"Возвращено: {books[0].Title}, доступна: {books[0].IsAvailable}");
        Console.WriteLine("Тесты запускаются командой: dotnet test CSharpPracticum.Tests/CSharpPracticum.Tests.csproj");
    }
}

/// <summary>Книга.</summary>
public class Book
{
    /// <summary>Создаёт книгу, по умолчанию доступную.</summary>
    public Book(string title, string author)
    {
        Title = title;
        Author = author;
    }

    /// <summary>Название.</summary>
    public string Title { get; }

    /// <summary>Автор.</summary>
    public string Author { get; }

    /// <summary>Свободна ли книга.</summary>
    public bool IsAvailable { get; internal set; } = true;
}

/// <summary>Читатель.</summary>
public class Reader
{
    private readonly List<Book> _borrowed = new();

    /// <summary>Создаёт читателя.</summary>
    public Reader(string name) => Name = name;

    /// <summary>Имя читателя.</summary>
    public string Name { get; }

    /// <summary>Книги на руках.</summary>
    public IReadOnlyList<Book> BorrowedBooks => _borrowed;

    internal void AddBook(Book book) => _borrowed.Add(book);

    internal void RemoveBook(Book book) => _borrowed.Remove(book);
}

/// <summary>Книга уже выдана.</summary>
public class BookUnavailableException : InvalidOperationException
{
    /// <summary>Создаёт исключение для книги.</summary>
    public BookUnavailableException(string title) : base($"Книга '{title}' уже выдана.")
    {
    }
}

/// <summary>Превышен лимит книг на читателя.</summary>
public class BorrowLimitExceededException : InvalidOperationException
{
    /// <summary>Создаёт исключение для читателя.</summary>
    public BorrowLimitExceededException(string readerName)
        : base($"Читатель {readerName} уже взял максимум книг ({Library.MaxBooksPerReader}).")
    {
    }
}

/// <summary>Библиотека: выдача и возврат книг.</summary>
public class Library
{
    /// <summary>Максимум книг на одного читателя.</summary>
    public const int MaxBooksPerReader = 3;

    /// <summary>Выдаёт книгу читателю.</summary>
    public void Borrow(Reader reader, Book book)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(book);

        if (!book.IsAvailable)
            throw new BookUnavailableException(book.Title);
        if (reader.BorrowedBooks.Count >= MaxBooksPerReader)
            throw new BorrowLimitExceededException(reader.Name);

        book.IsAvailable = false;
        reader.AddBook(book);
    }

    /// <summary>Принимает книгу обратно.</summary>
    public void Return(Reader reader, Book book)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(book);

        if (!reader.BorrowedBooks.Contains(book))
            throw new InvalidOperationException("Читатель не брал эту книгу.");

        reader.RemoveBook(book);
        book.IsAvailable = true;
    }
}
