// 03-AnonimniTipovi/Program.cs
Book[] books =
[
    new("Clean Code", 30, "Knjiga", 2008),
    new("ThinkPad", 900, "Laptop", 2024),
    new("OOP u C#", 25, "Knjiga", 2024)
];

var row = new { books[0].Title, books[0].Price, Jeftina = books[0].Price < 50 };
Console.WriteLine(row);
Console.WriteLine($"{row.Title}: {row.Price}");

var a = new { Title = "Clean Code", Price = 30 };
var b = new { Title = "Clean Code", Price = 30 };
Console.WriteLine($"a.Equals(b): {a.Equals(b)}");
Console.WriteLine($"a == b: {a == b}");

var c = a with { Price = 35 };
Console.WriteLine($"Novo: {c}");
Console.WriteLine($"Original: {a}");

var projection = books
    .Where(book => book.Price < 50)
    .Select(book => new { book.Title, book.Price });

foreach (var item in projection)
{
    Console.WriteLine($"Projekcija: {item.Title} ({item.Price})");
}

class Book
{
    public string Title { get; }
    public decimal Price { get; }
    public string Category { get; }
    public int Year { get; }

    public Book(string title, decimal price, string category, int year)
    {
        Title = title;
        Price = price;
        Category = category;
        Year = year;
    }
}
