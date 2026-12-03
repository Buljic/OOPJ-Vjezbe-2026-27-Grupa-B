namespace Ponavljanje.Demos;

// 09 - closure: lambda pamti varijablu izvana
static class Demo09
{
    public static void Run()
    {
        int min = 100;

        // closure = lambda se "zatvori" oko varijable izvana i nosi je sa sobom.
        Func<int, bool> isBig = x => x >= min;

        Console.WriteLine(isBig(150)); // True
        min = 200;
        Console.WriteLine(isBig(150)); // False: ista varijabla, ne kopija

        Func<int> counter = MakeCounter();
        Console.WriteLine(counter()); // 1
        Console.WriteLine(counter()); // 2
    }

    // svaki poziv pravi novo n
    static Func<int> MakeCounter()
    {
        int n = 0;
        return () => ++n;
    }
}
