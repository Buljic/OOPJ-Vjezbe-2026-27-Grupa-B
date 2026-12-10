// Program.cs
// Cijeli program za lambde i delegate.
// Dvije dodatne Console.WriteLine linije ispisuju rezultat FindAll i sortiranu listu.

void Calculate(Func<int, int> operation)
{
    Console.WriteLine(operation(5));
}

Calculate((int x) =>
{
    int result = x * 2;
    return result;
});

Calculate(x => x * 2);

void Calcson(int number, Func<int, int> operation)
{
    Console.WriteLine(operation(number));
}

Calcson(6, x => x * 2);

var numbers = new List<int> { 8, 2, 10, 3, 6 };

var result = numbers.FindAll(x => x > 3);
Console.WriteLine(string.Join(", ", result));

numbers.ForEach(x =>
{
    Console.WriteLine(x);
});

numbers.Sort((a, b) =>
{
    return b.CompareTo(a);
});
Console.WriteLine(string.Join(", ", numbers));

Console.WriteLine("_________________________");

NasDelegat funkcija = x => x * 2;
Console.WriteLine(funkcija(5));

delegate int NasDelegat(int x);
