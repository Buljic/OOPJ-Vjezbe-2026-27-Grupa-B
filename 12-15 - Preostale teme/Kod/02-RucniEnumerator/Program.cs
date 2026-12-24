// 02-RucniEnumerator/Program.cs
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
    private readonly int[] _ocjene;

    public IndeksOcjena(int[] ocjene) => _ocjene = ocjene;

    public IEnumerator<int> GetEnumerator() => new OcjenaEnumerator(_ocjene);
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

class OcjenaEnumerator : IEnumerator<int>
{
    private readonly int[] _ocjene;
    private int _indeks = -1;

    public OcjenaEnumerator(int[] ocjene) => _ocjene = ocjene;

    public int Current
    {
        get
        {
            if (_indeks < 0 || _indeks >= _ocjene.Length)
            {
                throw new InvalidOperationException("Current van opsega.");
            }
            return _ocjene[_indeks];
        }
    }

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        _indeks++;
        return _indeks < _ocjene.Length;
    }

    public void Reset() => throw new NotSupportedException();

    public void Dispose() { }
}
