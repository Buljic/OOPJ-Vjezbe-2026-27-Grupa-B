int factor = 2;
Func<int, int> multiply = n => n * factor;
Console.WriteLine($"multiply(3) = {multiply(3)}");

factor = 10;
Console.WriteLine($"after factor change: {multiply(3)}");

Func<int> counterA = MakeCounter();
Func<int> counterB = MakeCounter();
Console.WriteLine($"A: {counterA()} {counterA()} {counterA()}");
Console.WriteLine($"B: {counterB()}");

static Func<int> MakeCounter()
{
    int count = 0;
    return () => ++count;
}
