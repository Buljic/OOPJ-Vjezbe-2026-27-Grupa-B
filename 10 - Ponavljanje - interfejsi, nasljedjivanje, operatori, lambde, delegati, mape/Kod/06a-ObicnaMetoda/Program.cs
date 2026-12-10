// Program.cs
// Ista metoda u tri zapisa: imenovana metoda, blok lambda, kratka lambda.
// x u lambdi je deklaracija parametra, ne postoja varijabla.

int DoubleNumber(int x)
{
    return x * 2;
}

Console.WriteLine(DoubleNumber(5));

Func<int, int> block = (int x) =>
{
    return x * 2;
};
Console.WriteLine(block(5));

Func<int, int> shortForm = x => x * 2;
Console.WriteLine(shortForm(5));
