// Program.cs
// Svojstvo u interfejsu je zahtjev za getter i setter.
// Klasa mora napisati implementaciju.

interface IProduct
{
    string Name { get; set; }
    decimal Price { get; set; }
    string Describe();
}

class Book : IProduct
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }

    public string Describe()
        => $"{Name} ({Price} EUR)";
}

class Program
{
    static void Main()
    {
        IProduct p = new Book { Name = "Clean Code", Price = 30 };
        Console.WriteLine(p.Describe());

        p.Price = 25;
        Console.WriteLine(p.Describe());
    }
}
