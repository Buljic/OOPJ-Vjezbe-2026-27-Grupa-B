// Program.cs
// Ugradjeni delegati i vlastiti delegat.

Func<int, int> operation = x => x * 2;
Console.WriteLine(operation(5));

Action<int> print = x => Console.WriteLine(x);
print(5);

Predicate<int> check = x => x > 5;
Console.WriteLine(check(10));

Comparison<int> compare = (a, b) => a.CompareTo(b);
Console.WriteLine(compare(5, 10));

Predicate<int> predicate = x => x > 5;
Func<int, bool> func = x => x > 5;
Console.WriteLine(predicate(10));
Console.WriteLine(func(10));

Func<int, string> describe = x => $"{x}";
Console.WriteLine(describe(5));

NasDelegat funkcija = x => x * 2;
Console.WriteLine(funkcija(5));

delegate int NasDelegat(int x);
