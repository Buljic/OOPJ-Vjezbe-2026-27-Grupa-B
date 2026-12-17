// 12-Zadatak/Program.cs
var books = new List<Book> { new("OOP u C#", 5) };
var service = new StockService(books);

Probe(() => service.Izvuci("OOP u C#", 2));
Probe(() => service.Izvuci("OOP u C#", 10));
Probe(() => service.Izvuci("OOP u C#", 0));

static void Probe(Action action)
{
    try
    {
        action();
    }
    catch (InsufficientStockException ex)
    {
        Console.WriteLine($"Nedostaje: {ex.Missing}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Argument: {ex.GetType().Name}, {ex.ParamName}");
    }
    finally
    {
        Console.WriteLine("finally: operacija zavrsena");
    }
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

class StockService
{
    private readonly List<Book> _books;

    public StockService(List<Book> books)
    {
        _books = books;
    }

    public void Izvuci(string title, int quantity)
    {
        // TODO 1: Odbaci nulu i negativnu kolicinu pomocu ThrowIfNegativeOrZero.
        Book book = _books.First(book => book.Title == title);

        // TODO 2: Ako quantity > book.Stock, baci InsufficientStockException(quantity, book.Stock).
        // TODO 3: Smanji book.Stock i ispisi "Izvuceno: X, preostalo: Y".
        throw new NotImplementedException("TODO 1-3");
    }
}

class InsufficientStockException : Exception
{
    // TODO 4: Dopuni tri standardna konstruktora i konstruktor
    // (int requested, int available), pa popuni svojstva.
    public int Requested { get; }
    public int Available { get; }
    public int Missing => 0; // TODO: Requested - Available.
}
