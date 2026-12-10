var products = new List<Product>
{
    new Product(),
    new Book(),
    new Book()
};

foreach (Product p in products)
    p.Describe();
