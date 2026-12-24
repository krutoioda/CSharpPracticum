using CSharpPracticum.Tasks.Level3;

namespace CSharpPracticum.Tests;

public class LibraryTests
{
    private static Book NewBook(string title = "Книга") => new(title, "Автор");

    [Fact]
    public void Borrow_AvailableBook_MarksUnavailableAndAddsToReader()
    {
        var library = new Library();
        var reader = new Reader("Аня");
        Book book = NewBook();

        library.Borrow(reader, book);

        Assert.False(book.IsAvailable);
        Assert.Contains(book, reader.BorrowedBooks);
    }

    [Fact]
    public void Borrow_AlreadyBorrowedBook_Throws()
    {
        var library = new Library();
        Book book = NewBook();
        library.Borrow(new Reader("Аня"), book);

        Assert.Throws<BookUnavailableException>(() => library.Borrow(new Reader("Борис"), book));
    }

    [Fact]
    public void Borrow_FourthBook_ThrowsLimitExceeded()
    {
        var library = new Library();
        var reader = new Reader("Аня");
        for (int i = 0; i < Library.MaxBooksPerReader; i++)
            library.Borrow(reader, NewBook($"Книга {i}"));

        Assert.Throws<BorrowLimitExceededException>(() => library.Borrow(reader, NewBook("Лишняя")));
        Assert.Equal(Library.MaxBooksPerReader, reader.BorrowedBooks.Count);
    }

    [Fact]
    public void Return_BorrowedBook_MakesItAvailableAgain()
    {
        var library = new Library();
        var reader = new Reader("Аня");
        Book book = NewBook();
        library.Borrow(reader, book);

        library.Return(reader, book);

        Assert.True(book.IsAvailable);
        Assert.Empty(reader.BorrowedBooks);
    }

    [Fact]
    public void Return_BookNotBorrowedByReader_Throws()
    {
        var library = new Library();

        Assert.Throws<InvalidOperationException>(() => library.Return(new Reader("Аня"), NewBook()));
    }

    [Fact]
    public void Borrow_AfterReturn_BookCanBeBorrowedByAnotherReader()
    {
        var library = new Library();
        var first = new Reader("Аня");
        var second = new Reader("Борис");
        Book book = NewBook();
        library.Borrow(first, book);
        library.Return(first, book);

        library.Borrow(second, book);

        Assert.Contains(book, second.BorrowedBooks);
    }

    [Fact]
    public void Borrow_NullReader_Throws()
    {
        var library = new Library();

        Assert.Throws<ArgumentNullException>(() => library.Borrow(null!, NewBook()));
    }
}
