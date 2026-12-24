// 01-ForeachObrazac/Program.cs
var semestar = new Semestar();
foreach (int sedmica in semestar)
{
    Console.Write($"{sedmica} ");
}
Console.WriteLine();

// Isti posao, rucno preveden u while petlju:
var e = semestar.GetEnumerator();
while (e.MoveNext())
{
    Console.Write($"{e.Current} ");
}
Console.WriteLine();

class Semestar
{
    public SemestarEnumerator GetEnumerator() => new();
}

class SemestarEnumerator
{
    private int _trenutna;

    public int Current => _trenutna;

    public bool MoveNext()
    {
        _trenutna++;
        return _trenutna <= 15;
    }
}
