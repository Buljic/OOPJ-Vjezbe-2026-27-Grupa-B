// 08-Aritmetika/Program.cs
int max = int.MaxValue;
Console.WriteLine($"Bez checked: {max + 1}");

try
{
    int result = checked(max + 1);
    Console.WriteLine(result);
}
catch (OverflowException ex)
{
    Console.WriteLine($"checked: {ex.GetType().Name}");
}

int zero = 0;
try
{
    Console.WriteLine(10 / zero);
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"int / 0: {ex.GetType().Name}");
}

double value = 10.0 / zero;
Console.WriteLine($"double / 0 beskonacno: {double.IsInfinity(value)}");
