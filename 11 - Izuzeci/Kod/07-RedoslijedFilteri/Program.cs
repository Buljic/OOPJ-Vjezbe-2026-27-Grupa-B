// 07-RedoslijedFilteri/Program.cs
foreach (string input in new[] { "abc", "30" })
{
    try
    {
        Console.WriteLine($"Broj: {int.Parse(input)}");
    }
    catch (FormatException)
    {
        Console.WriteLine("FormatException: pogresan format");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Drugo: {ex.GetType().Name}");
    }
}

(string? Title, int Quantity)[] cases =
[
    (null, 2),
    ("OOP u C#", 0),
    ("OOP u C#", 1)
];

foreach (var item in cases)
{
    try
    {
        ValidateBook(item.Title, item.Quantity);
    }
    catch (ArgumentException ex) when (ex.ParamName == "title")
    {
        Console.WriteLine($"Filter title: {ex.GetType().Name}");
    }
    catch (ArgumentException ex) when (ex.ParamName == "quantity")
    {
        Console.WriteLine($"Filter quantity: {ex.GetType().Name}");
    }
}

static void ValidateBook(string? title, int quantity)
{
    if (title is null)
    {
        throw new ArgumentNullException(nameof(title));
    }

    if (quantity <= 0)
    {
        throw new ArgumentOutOfRangeException(
            nameof(quantity), "Kolicina mora biti pozitivna.");
    }

    Console.WriteLine($"Dodaj: {title}, {quantity}");
}
