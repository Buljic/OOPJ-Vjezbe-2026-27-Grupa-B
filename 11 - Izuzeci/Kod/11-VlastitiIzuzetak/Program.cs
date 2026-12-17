// 11-VlastitiIzuzetak/Program.cs
var catalog = new BookCatalog();
catalog.Withdraw("OOP u C#", 2);

try
{
    catalog.Withdraw("OOP u C#", 10);
}
catch (InsufficientStockException ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine($"Nedostaje: {ex.Missing}");
}

class Book
{
    public string Title { get; }
    public int Stock { get; set; }

    public Book(string title, int stock)
    {
        Title = title;
        Stock = stock;
    }
}

class BookCatalog
{
    private readonly List<Book> _books =
    [
        new("OOP u C#", 5)
    ];

    public void Withdraw(string title, int quantity)
    {
        Book book = _books.First(book => book.Title == title);

        if (quantity > book.Stock)
        {
            throw new InsufficientStockException(quantity, book.Stock);
        }

        book.Stock -= quantity;
        Console.WriteLine($"Izvuceno: {quantity}, preostalo: {book.Stock}");
    }
}

class InsufficientStockException : Exception
{
    public InsufficientStockException() { }

    public InsufficientStockException(string message)
        : base(message) { }

    public InsufficientStockException(string message, Exception innerException)
        : base(message, innerException) { }

    public InsufficientStockException(int requested, int available)
        : base($"Trazeno {requested}, raspolozivo {available}.")
    {
        Requested = requested;
        Available = available;
    }

    public int Requested { get; }
    public int Available { get; }
    public int Missing => Requested - Available;
}
