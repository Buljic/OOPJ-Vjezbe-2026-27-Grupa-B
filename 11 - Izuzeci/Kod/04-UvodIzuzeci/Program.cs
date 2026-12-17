// 04-UvodIzuzeci/Program.cs
string?[] inputs = ["30", "abc", "99999999999", null];

foreach (string? input in inputs)
{
    try
    {
        int price = int.Parse(input!);
        Console.WriteLine($"Cijena: {price}");
    }
    catch (FormatException)
    {
        Console.WriteLine($"'{input}' nije cijeli broj.");
    }
    catch (OverflowException)
    {
        Console.WriteLine($"'{input}' je izvan opsega tipa int.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Nepredvidjeno: {ex.GetType().Name}");
    }
    finally
    {
        Console.WriteLine("finally: kraj obrade");
    }
}

if (!int.TryParse("abc", out int invalidPrice))
{
    Console.WriteLine("TryParse: unos nije broj");
}

bool valid = int.TryParse("30", out int price30);
Console.WriteLine($"TryParse: {valid}, {price30}");
