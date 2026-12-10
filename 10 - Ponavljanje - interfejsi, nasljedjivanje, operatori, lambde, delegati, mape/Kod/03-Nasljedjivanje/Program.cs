// Program.cs
// Zajednicki dio ide u baznu klasu Product. Book i Laptop dodaju svoje i mijenjaju opis.

class Product
{
    public string Name { get; }
    public decimal Price { get; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public virtual string Describe()
        => $"{Name} ({Price} EUR)";
}

class Book : Product
{
    public string Author { get; }

    public Book(string name, decimal price, string author)
        : base(name, price)
    {
        Author = author;
    }

    public override string Describe()
        => $"{base.Describe()} - autor: {Author}";
}

class Laptop : Product
{
    public int RamGb { get; }

    public Laptop(string name, decimal price, int ramGb)
        : base(name, price)
    {
        RamGb = ramGb;
    }

    public override string Describe()
        => $"{base.Describe()} - {RamGb} GB RAM";
}

class Program
{
    static void Main()
    {
        var catalog = new List<Product>
        {
            new Book("Clean Code", 30, "Robert Martin"),
            new Laptop("ThinkPad", 900, 16),
            new Book("OOP u C#", 25, "Dzelihodzic")
        };

        foreach (Product p in catalog)
            Console.WriteLine(p.Describe());
    }
}
