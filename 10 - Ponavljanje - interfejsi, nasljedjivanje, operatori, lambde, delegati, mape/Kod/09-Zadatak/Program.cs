// Program.cs
// ZADATAK: prodji kroz TODO 1-5 i primijeni koncepte iz danasnje vjezbe.
// Kod se kompajlira i radi, ali radi "na starinski nacin".

class Product
{
    public string Name { get; }
    public decimal Price { get; }
    public string Code { get; }

    public Product(string name, decimal price, string code)
    {
        Name = name;
        Price = price;
        Code = code;
    }

    public virtual string Describe()
        => $"{Name} ({Price} EUR)";
}

class Book : Product
{
    public string Author { get; }

    public Book(string name, decimal price, string code, string author)
        : base(name, price, code)
    {
        Author = author;
    }

    // TODO 1: Zamijeni new sa override. Koristi base.Describe() i dodaj autora.
    // Provjeri ispis knjiga u katalogu kroz List<Product>.
    public new string Describe()
        => $"{Name} ({Price} EUR) - autor: {Author}";
}

class Laptop : Product
{
    public int RamGb { get; }

    public Laptop(string name, decimal price, string code, int ramGb)
        : base(name, price, code)
    {
        RamGb = ramGb;
    }

    public override string Describe()
        => $"{base.Describe()} - {RamGb} GB RAM";
}

class Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public Money Add(Money other)
        => new Money(Amount + other.Amount, Currency);

    // TODO 2: Zamijeni Add operatorom +; dodaj ==, !=, Equals i GetHashCode.
    // Poredi iznos i valutu. U Main koristi + i provjeri ukupno 955 EUR.
}

class CardPayment
{
    public void Pay(decimal amount)
        => Console.WriteLine($"Kartica: {amount} EUR");
}

class CashPayment
{
    public void Pay(decimal amount)
        => Console.WriteLine($"Gotovina: {amount} EUR");
}

class Program
{
    static void Main()
    {
        var catalog = new List<Product>
        {
            new Book("Clean Code", 30, "B-1", "Robert Martin"),
            new Laptop("ThinkPad", 900, "L-1", 16),
            new Book("OOP u C#", 25, "B-2", "Dzelihodzic")
        };

        Console.WriteLine("KATALOG");
        foreach (var p in catalog)
            Console.WriteLine(p.Describe());

        var total = new Money(0, "EUR");
        foreach (var p in catalog)
            total = total.Add(new Money(p.Price, "EUR"));
        Console.WriteLine($"Ukupno: {total.Amount} {total.Currency}");

        Console.WriteLine("PLACANJE");
        Pay("card", 900);

        Console.WriteLine("FILTER do 50 EUR");
        foreach (var p in FindProducts(catalog, 50))
            Console.WriteLine(p.Describe());

        Console.WriteLine("PO SIFRI");
        var product = FindByCode(catalog, "L-1");
        Console.WriteLine(product is null ? "Nema" : product.Describe());

        Console.WriteLine("NOTIFIKACIJA");
        Log("Nova narudzba");
    }

    // TODO 3: Napravi IPayment sa Pay(decimal amount), implementiraj ga u
    // CardPayment i CashPayment. Zamijeni ovu metodu sa
    // Checkout(IPayment payment, decimal amount) i prilagodi poziv u Main.
    static void Pay(string type, decimal amount)
    {
        if (type == "card")
            new CardPayment().Pay(amount);
        else
            new CashPayment().Pay(amount);
    }

    // TODO 4: Umjesto maxPrice primi Func<Product, bool> filter i u petlji
    // pozovi filter(p). U Main proslijedi p => p.Price <= 50.
    static List<Product> FindProducts(List<Product> items, decimal maxPrice)
    {
        var result = new List<Product>();
        foreach (var p in items)
            if (p.Price <= maxPrice)
                result.Add(p);
        return result;
    }

    // TODO 5: Napravi Dictionary<string, Product> od kataloga (Code je kljuc).
    // U Main potrazi "L-1" pomocu TryGetValue i ispisi proizvod ili "Nema".
    // Zamijeni poziv ove metode i ukloni je ako ti vise nije potrebna.
    static Product? FindByCode(List<Product> items, string code)
    {
        foreach (var p in items)
            if (p.Code == code)
                return p;
        return null;
    }

    // TODO 4 (nastavak): U Main napravi Action<string> notify, dodaj mu
    // Log i Email, pa ga jednom pozovi s porukom "Nova narudzba".
    static void Log(string message) => Console.WriteLine($"LOG: {message}");
    static void Email(string message) => Console.WriteLine($"EMAIL: {message}");
}
