namespace Ponavljanje.Demos;

// 07 - sintaksa lambde
static class Demo07
{
    public static void Run()
    {
        Func<int> noParams = () => 7;
        Func<int, int> oneParam = x => x + 1;
        Func<int, int, int> twoParams = (a, b) => a + b;

        // statement lambda ima vitičaste zagrade i return
        Func<int, int> statement = x =>
        {
            var y = x * 2;
            return y;
        };

        // _ znači "parametar mi ne treba"
        Action<string, string> discard = (_, _) => Console.WriteLine("discard");

        Console.WriteLine($"bez parametara: {noParams()}");
        Console.WriteLine($"jedan parametar: {oneParam(1)}");
        Console.WriteLine($"dva parametra: {twoParams(2, 3)}");
        Console.WriteLine($"statement: {statement(4)}");
        discard("a", "b");

        // var f = x => x; ne radi: lambda nema tip bez delegate lijevo
    }
}
