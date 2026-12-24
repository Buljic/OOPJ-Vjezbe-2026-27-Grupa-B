// 05-YieldBreakFinally/Program.cs
Console.WriteLine("Prva tri:");
foreach (int x in Brojevi())
{
    Console.Write($"{x} ");
    if (x == 3) break;
}
Console.WriteLine();
Console.WriteLine("Kraj");

Console.WriteLine();
Console.WriteLine("Kasna provjera:");
var kasno = PonoviKasno("", -1);
Console.WriteLine("Poziv je prosao, tijelo jos nije.");
try
{
    foreach (string s in kasno)
    {
        Console.Write(s);
    }
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"Izuzetak tek pri prolasku: {e.ParamName}");
}

Console.WriteLine();
Console.WriteLine("Rana provjera:");
try
{
    var rano = PonoviRano("", -1);
    foreach (string s in rano)
    {
        Console.Write(s);
    }
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"Izuzetak vec pri pozivu: {e.ParamName}");
}

static IEnumerable<int> Brojevi()
{
    try
    {
        yield return 1;
        yield return 2;
        yield return 3;
        yield return 4;
    }
    finally
    {
        Console.WriteLine("finally: zatvaranje");
    }
}

static IEnumerable<string> PonoviKasno(string tekst, int puta)
{
    ArgumentOutOfRangeException.ThrowIfNegative(puta);
    for (int i = 0; i < puta; i++) yield return tekst;
}

static IEnumerable<string> PonoviRano(string tekst, int puta)
{
    ArgumentOutOfRangeException.ThrowIfNegative(puta);
    return PonoviLokalno(tekst, puta);

    static IEnumerable<string> PonoviLokalno(string tekst, int puta)
    {
        for (int i = 0; i < puta; i++) yield return tekst;
    }
}
