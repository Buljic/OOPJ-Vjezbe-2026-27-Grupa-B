// 06-Beskonacna/Program.cs
Console.WriteLine(string.Join(" ", Fibonacci().Take(12)));
Console.WriteLine(string.Join(" ",
    Fibonacci().SkipWhile(f => f < 100).Take(3)));

int[] bodovi = [45, 72, 88, 51, 93];
var prolaz = Pomnozi(Filtriraj(bodovi, 55), 10);
foreach (int b in prolaz)
{
    Console.WriteLine($" ispis: {b}");
}

static IEnumerable<long> Fibonacci()
{
    long a = 0, b = 1;
    while (true)
    {
        yield return a;
        long sljedeci = a + b;
        a = b;
        b = sljedeci;
    }
}

static IEnumerable<int> Filtriraj(IEnumerable<int> izvor, int min)
{
    foreach (int x in izvor)
    {
        Console.WriteLine($"filter provjerava {x}");
        if (x >= min)
        {
            yield return x;
        }
    }
}

static IEnumerable<int> Pomnozi(IEnumerable<int> izvor, int k)
{
    foreach (int x in izvor)
    {
        Console.WriteLine($" mnozenje {x} * {k}");
        yield return x * k;
    }
}
