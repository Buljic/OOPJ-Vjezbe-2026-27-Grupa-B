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
        // TODO 1: Prije trazenja knjige odbaci quantity <= 0 pomocu
        // ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity).
        Book book = _books.First(book => book.Title == title);

        // TODO 2: Ako je quantity veci od book.Stock, baci
        // InsufficientStockException(quantity, book.Stock); ne mijenjaj zalihu.
        // TODO 3: Ako su provjere prosle, smanji book.Stock za quantity,
        // ispisi "Izvuceno: X, preostalo: Y" i ukloni ovaj privremeni throw.
        throw new NotImplementedException("TODO 1-3");
    }
}

class InsufficientStockException : Exception
{
    // TODO 4: Dodaj konstruktore: bez parametara; (string message);
    // (string message, Exception innerException); i (int requested, int available).
    // Konstruktori s porukom prosljedjuju je u base; posljednji postavlja
    // Requested (trazeno) i Available (dostupno). Pogledaj ZADATAK.md.
    public int Requested { get; }
    public int Available { get; }
    public int Missing => 0; // TODO 4: zamijeni 0 sa Requested - Available.
}
