// Program.cs
// Dictionary cuva par kljuc -> vrijednost. Trazenje po kljucu ne prolazi kroz sve elemente.

class Product
{
    public string Name { get; }
    public decimal Price { get; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public override string ToString()
        => $"{Name} ({Price} EUR)";
}

class Program
{
    static void Main()
    {
        var byCode = new Dictionary<string, Product>();
        // B-1 je kljuc (sifra), Product je vrijednost
        byCode["B-1"] = new Product("Knjiga", 30);
        byCode["L-1"] = new Product("Laptop", 900);
        byCode["M-1"] = new Product("Mis", 15);

        Console.WriteLine(byCode["L-1"]);          // Laptop (900 EUR)

        if (byCode.TryGetValue("B-1", out var found))
            Console.WriteLine($"Nadjeno: {found}");
        else
            Console.WriteLine("Nema proizvoda");

        Console.WriteLine(byCode.ContainsKey("X-9")); // False

        foreach (KeyValuePair<string, Product> pair in byCode)
            Console.WriteLine($"{pair.Key}: {pair.Value.Name}");
    }
}
