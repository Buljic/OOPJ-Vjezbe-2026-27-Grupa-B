class Product
{
    public virtual void Describe()
        => Console.WriteLine("Product");
}

class Book : Product
{
    public override void Describe()
        => Console.WriteLine("Book");
}
