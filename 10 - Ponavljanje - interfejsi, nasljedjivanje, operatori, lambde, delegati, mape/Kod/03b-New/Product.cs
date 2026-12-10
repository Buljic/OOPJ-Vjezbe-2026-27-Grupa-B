class Product
{
    public void Describe()
        => Console.WriteLine("Product");
}

class Book : Product
{
    public new void Describe()
        => Console.WriteLine("Book");
}
