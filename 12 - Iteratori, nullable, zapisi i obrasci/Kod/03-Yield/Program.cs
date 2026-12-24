// 03-Yield/Program.cs
using System.Collections;

var ocjene = new IndeksOcjena([8, 9, 10, 7]);
foreach (int o in ocjene)
{
    Console.Write($"{o} ");
}
Console.WriteLine();
Console.WriteLine($"Prosjek: {ocjene.Average():F2}");

class IndeksOcjena : IEnumerable<int>
{
    private readonly int[] ocjene;

    public IndeksOcjena(int[] ocjene) => this.ocjene = ocjene;

    public IEnumerator<int> GetEnumerator()
    {
        foreach (int o in ocjene)
        {
            yield return o;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
