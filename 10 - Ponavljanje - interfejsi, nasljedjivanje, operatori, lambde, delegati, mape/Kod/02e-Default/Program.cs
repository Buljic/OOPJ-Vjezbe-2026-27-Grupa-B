// Program.cs
// Default implementacija interfejsa je dostupna preko interface reference,
// ali nije clan konkretne klase.

interface IProduct
{
    void Describe()
        => Console.WriteLine("Product");
}

class Book : IProduct { }

class Program
{
    static void Main()
    {
        IProduct a = new Book();
        a.Describe();

        var b = new Book();
        ((IProduct)b).Describe();

        // Book c = new Book();
        // c.Describe(); // compile error: Book nema Describe
    }
}
