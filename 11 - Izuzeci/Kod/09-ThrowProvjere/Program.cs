// 09-ThrowProvjere/Program.cs
var good = new Book("OOP u C#", 30);
Console.WriteLine($"Knjiga: {good.Title}, {good.Price}");

Probe(() => _ = new Book(null, 30));
Probe(() => _ = new Book("Bez cijene", 0));
Probe(() => ValidateStock(null, 2));
Probe(() => ValidateStock(" ", 2));
Probe(() => ValidateStock("OOP u C#", 0));
Probe(() => ValidateStock("OOP u C#", 2));

static void Probe(Action action)
{
    try
    {
        action();
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"{ex.GetType().Name}: {ex.ParamName}");
    }
}

static void ValidateStock(string? title, int quantity)
{
    ArgumentNullException.ThrowIfNull(title);
    ArgumentException.ThrowIfNullOrWhiteSpace(title);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
    Console.WriteLine($"Validno: {title}, {quantity}");
}

class Book
{
    public string Title { get; }
    public decimal Price { get; }

    public Book(string? title, decimal price)
    {
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Price = price > 0
            ? price
            : throw new ArgumentOutOfRangeException(
                nameof(price), "Cijena mora biti pozitivna.");
    }
}
