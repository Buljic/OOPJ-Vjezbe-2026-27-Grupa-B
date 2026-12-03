Func<int, int> square = x => x * x;
Func<int, int, bool> equal = (x, y) => x == y;
Action<string> greet = name => Console.WriteLine($"Hello, {name}!");

Console.WriteLine($"square(5) = {square(5)}");
Console.WriteLine($"equal(3, 4) = {equal(3, 4)}");
greet("Ajna");

int[] numbers = [4, 7, 10, 13, 16];
Console.WriteLine(string.Join(", ", Filter(numbers, x => x % 2 == 0)));
Console.WriteLine(string.Join(", ", Filter(numbers, x => x > 10)));

var shorterThan = (int x, string s) => s.Length < x;
Console.WriteLine($"natural type: {shorterThan.GetType()}");

EventHandler handler = (_, _) => Console.WriteLine("Event!");
handler(null, EventArgs.Empty);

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
