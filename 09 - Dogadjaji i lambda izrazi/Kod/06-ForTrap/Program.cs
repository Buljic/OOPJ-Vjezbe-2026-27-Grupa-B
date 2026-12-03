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

Func<int, bool> greaterThanFive = static x => x > 5;
Console.WriteLine($"greaterThanFive(7) = {greaterThanFive(7)}");
