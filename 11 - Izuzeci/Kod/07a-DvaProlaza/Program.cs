// 07a-DvaProlaza/Program.cs
try
{
    Nivo1();
}
catch (Exception ex) when (Zabiljezi("filter u Main", ex))
{
    Console.WriteLine("4. catch u Main");
}

static bool Zabiljezi(string gdje, Exception ex)
{
    Console.WriteLine($"2. {gdje} ispituje {ex.GetType().Name}");
    return true;
}

static void Nivo1()
{
    try
    {
        Nivo2();
    }
    finally
    {
        Console.WriteLine("3. finally u Nivo1");
    }
}

static void Nivo2()
{
    Console.WriteLine("1. Nivo2 baca izuzetak");
    throw new InvalidOperationException("Greška u Nivo2");
}
