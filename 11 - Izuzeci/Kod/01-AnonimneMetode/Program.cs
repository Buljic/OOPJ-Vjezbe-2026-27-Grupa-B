// 01-AnonimneMetode/Program.cs
Func<int, bool> older = delegate (int x)
{
    return x % 2 == 0;
};

Func<int, bool> modern = x => x % 2 == 0;

Console.WriteLine($"Anonimna metoda: {older(8)}");
Console.WriteLine($"Lambda: {modern(8)}");
Console.WriteLine($"Ukupno: {new[] { 2, 3, 4, 5 }.Count(older)}");
