namespace Ponavljanje.Demos;

// 08 - lambda kao argument u List metodama
static class Demo08
{
    public static void Run()
    {
        var names = new List<string> { "Jasmina", "Ana", "Marko" };

        // FindAll prima Predicate<string>
        var shortNames = names.FindAll(n => n.Length < 5);
        Console.WriteLine($"kratka imena: {string.Join(", ", shortNames)}");

        // Sort prima Comparison<string>
        names.Sort((a, b) => a.Length - b.Length);
        Console.WriteLine($"sortirano: {string.Join(", ", names)}");

        // ForEach prima Action<string>
        Console.WriteLine("ispis:");
        names.ForEach(n => Console.WriteLine($"  {n}"));
    }
}
