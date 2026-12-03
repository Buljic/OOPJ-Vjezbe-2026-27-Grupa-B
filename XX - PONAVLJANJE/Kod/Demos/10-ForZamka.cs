namespace Ponavljanje.Demos;

// 10 - for zamka: sve lambde dijele istu varijablu i
static class Demo10
{
    public static void Run()
    {
        var actions = new List<Action>();

        for (int i = 0; i < 3; i++)
            actions.Add(() => Console.Write(i + " "));

        Console.WriteLine("bez kopije:");
        foreach (var a in actions) a();
        Console.WriteLine();

        actions.Clear();

        // kopija unutar iteracije pravi novu varijablu za svaku lambdu
        for (int i = 0; i < 3; i++)
        {
            int copy = i;
            actions.Add(() => Console.Write(copy + " "));
        }

        Console.WriteLine("sa kopijom:");
        foreach (var a in actions) a();
        Console.WriteLine();
    }
}
