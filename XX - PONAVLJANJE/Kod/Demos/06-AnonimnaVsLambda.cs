namespace Ponavljanje.Demos;

// 06 - anonimna metoda i lambda rade istu stvar
static class Demo06
{
    public static void Run()
    {
        // anonimna metoda = metoda bez imena (stari način)
        Action<string> oldWay = delegate (string s)
        {
            Console.WriteLine($"anonimna: {s}");
        };

        // lambda = isto to, samo kraće zapisano: s => ...
        Action<string> newWay = s => Console.WriteLine($"lambda: {s}");

        oldWay("test");
        newWay("test");
    }
}
