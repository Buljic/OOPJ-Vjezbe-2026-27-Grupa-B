// 02-StablaIzraza/Program.cs
using System.Linq.Expressions;

Book[] books =
[
    new("Clean Code", 30, "Knjiga", 2008),
    new("ThinkPad", 900, "Laptop", 2024),
    new("OOP u C#", 25, "Knjiga", 2024)
];

Func<Book, bool> predicate = b => b.Price < 50;
Expression<Func<Book, bool>> tree = b => b.Price < 50;

Console.WriteLine("PREDIKAT");
Console.WriteLine(predicate(books[0]));
Console.WriteLine();

Console.WriteLine("STABLO");
Console.WriteLine(tree);
Console.WriteLine($"Vrsta čvora: {tree.Body.NodeType}");
var binary = (BinaryExpression)tree.Body;
Console.WriteLine($"Lijeva grana: {binary.Left} ({binary.Left.NodeType})");
Console.WriteLine($"Desna grana: {binary.Right} ({binary.Right.NodeType})");
Console.WriteLine();

Console.WriteLine("COMPILE");
var compiled = tree.Compile();
Console.WriteLine(compiled(books[2]));
Console.WriteLine();

Console.WriteLine("LINQ");
Console.WriteLine(string.Join(", ", books.Where(predicate).Select(b => b.Title)));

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
