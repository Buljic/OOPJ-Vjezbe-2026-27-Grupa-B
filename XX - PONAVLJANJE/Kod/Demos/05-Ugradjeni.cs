namespace Ponavljanje.Demos;

// 05 - ugrađeni delegate tipovi
static class Demo05
{
    public static void Run()
    {
        // Action = "radnja": metoda nešto uradi, ne vraća rezultat.
        Action hello = () => Console.WriteLine("Action: zdravo");

        // Action<T> = ista radnja, samo prima jedan podatak tipa T.
        Action<string> greet = name => Console.WriteLine($"Action<string>: {name}");

        // Func = skraćeno od "function": prima ulaz i VRAĆA rezultat, kao u matematici.
        Func<int> number = () => 42;

        // Func<T, TResult>: prima T, vraća TResult. Zadnji tip je uvijek rezultat.
        Func<int, int> square = x => x * x;

        // Predicate = "predikat": pitanje o elementu na koje je odgovor tačno/netačno.
        Predicate<int> isEven = x => x % 2 == 0;

        // Comparison = "poređenje": poredi dva elementa i kaže koji je manji/veći.
        Comparison<int> bySize = (a, b) => a - b;

        hello();
        greet("Ajna");
        Console.WriteLine($"Func<int>: {number()}");
        Console.WriteLine($"Func<int, int>: {square(5)}");
        Console.WriteLine($"Predicate<int>: {isEven(4)}");

        var numbers = new List<int> { 3, 1, 2 };
        numbers.Sort(bySize);
        Console.WriteLine($"Comparison<int>: {string.Join(", ", numbers)}");
    }
}
