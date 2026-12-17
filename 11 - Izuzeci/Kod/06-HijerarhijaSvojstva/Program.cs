// 06-HijerarhijaSvojstva/Program.cs
Exception[] examples =
[
    new ArgumentNullException("title"),
    new ArgumentOutOfRangeException("stock"),
    new FormatException("bad"),
    new InvalidOperationException("state")
];

foreach (Exception ex in examples)
{
    Console.WriteLine($"{ex.GetType().Name} -> ArgumentException: {ex is ArgumentException}");
}

try
{
    decimal price = LoadPrice("30 EUR");
    Console.WriteLine($"Cijena: {price}");
}
catch (InvalidDataException ex)
{
    Console.WriteLine($"Tip: {ex.GetType().Name}");
    Console.WriteLine($"Message: {ex.Message}");
    Console.WriteLine($"InnerException: {ex.InnerException?.GetType().Name}");
    Console.WriteLine($"Data[ulaz]: {ex.Data["ulaz"]}");
    Console.WriteLine($"Ima StackTrace: {ex.StackTrace is not null}");
}

static decimal LoadPrice(string text)
{
    try
    {
        return decimal.Parse(text);
    }
    catch (FormatException inner)
    {
        var wrapped = new InvalidDataException(
            "Cijenu nije moguce ucitati.", inner);
        wrapped.Data["ulaz"] = text;
        throw wrapped;
    }
}
