namespace Oopj.V09;

public static class Lambdas
{
    public static void Basics()
    {
        Console.WriteLine("== 4. Lambda basics ==");
        Func<int, int> square = x => x * x;
        Func<int, int, bool> equal = (x, y) => x == y;
        Action<string> greet = name =>
        {
            Console.WriteLine($"  Hello, {name}!");
        };

        Console.WriteLine($"  square(5) = {square(5)}");
        Console.WriteLine($"  equal(3, 4) = {equal(3, 4)}");
        greet("Ajna");

        Console.WriteLine();
        Console.WriteLine("  Lambda as an argument:");
        int[] numbers = [4, 7, 10, 13, 16];
        Console.WriteLine("  " + string.Join(", ", Filter(numbers, x => x % 2 == 0)));
        Console.WriteLine("  " + string.Join(", ", Filter(numbers, x => x > 10)));

        Console.WriteLine();
        Console.WriteLine("  Natural type and discard:");
        var shorterThan = (int x, string s) => s.Length < x;
        Console.WriteLine($"  type: {shorterThan.GetType()}");
        EventHandler handler = (_, _) => Console.WriteLine("  Event!");
        handler(null, EventArgs.Empty);

        // var broken = x => x * x;   // does not compile: no target type

        static List<int> Filter(IEnumerable<int> numbers, Func<int, bool> predicate)
        {
            var result = new List<int>();
            foreach (int number in numbers)
            {
                if (predicate(number))
                {
                    result.Add(number);
                }
            }
            return result;
        }
    }

    public static void Closure()
    {
        Console.WriteLine("== 5. Closure ==");
        int factor = 2;
        Func<int, int> multiply = n => n * factor;
        Console.WriteLine($"  multiply(3) = {multiply(3)}");
        factor = 10;
        Console.WriteLine($"  after changing factor: {multiply(3)}");

        Func<int> counterA = MakeCounter();
        Func<int> counterB = MakeCounter();
        Console.WriteLine($"  A: {counterA()} {counterA()} {counterA()}");
        Console.WriteLine($"  B: {counterB()}");

        static Func<int> MakeCounter()
        {
            int count = 0;
            return () => ++count;
        }
    }

    public static void ForTrap()
    {
        Console.WriteLine("== 6. for loop trap ==");
        var actions = new List<Action>();

        for (int i = 0; i < 3; i++)
        {
            actions.Add(() => Console.Write($"{i} "));
        }
        foreach (var action in actions) action();
        Console.WriteLine("<- no copy");

        actions.Clear();
        for (int i = 0; i < 3; i++)
        {
            int copy = i;
            actions.Add(() => Console.Write($"{copy} "));
        }
        foreach (var action in actions) action();
        Console.WriteLine("<- copy");

        actions.Clear();
        foreach (int number in new[] { 0, 1, 2 })
        {
            actions.Add(() => Console.Write($"{number} "));
        }
        foreach (var action in actions) action();
        Console.WriteLine("<- foreach");

        Console.WriteLine();
        Console.WriteLine("  static lambda cannot capture:");
        Func<int, bool> greaterThanFive = static x => x > 5;
        Console.WriteLine($"  greaterThanFive(7) = {greaterThanFive(7)}");
    }
}
