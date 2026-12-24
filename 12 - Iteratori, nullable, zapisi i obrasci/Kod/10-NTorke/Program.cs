// 10-NTorke/Program.cs
var tacka = (3, 6);
var druga = (a: 3, b: 6);
Console.WriteLine($"tacka: {tacka.Item1} i {tacka.Item2}");
Console.WriteLine($"a je {druga.a}, b je {druga.b}.");

string ime = "Ajna";
double prosjek = 9.5;
var student = (ime, prosjek);
Console.WriteLine($"{student.ime}: {student.prosjek}");

int[] niz = [-9, 0, 67, 100];
var (minimum, maksimum) = PronadjiMinMax(niz);
Console.WriteLine($"Granice su {minimum} i {maksimum}");

var (i2, p2) = student;
Console.WriteLine($"{i2} {p2}");

int x = 1, y = 2;
(x, y) = (y, x);
Console.WriteLine($"x = {x}, y = {y}");

var par = new Par(2, 5);
var (prvi, drugi) = par;
Console.WriteLine($"{prvi} {drugi}");

static (int Min, int Max) PronadjiMinMax(int[] ulaz)
{
    if (ulaz.Length == 0) throw new ArgumentException("prazan niz");
    return (ulaz.Min(), ulaz.Max());
}

class Par
{
    public int A { get; }
    public int B { get; }

    public Par(int a, int b)
    {
        A = a;
        B = b;
    }

    public void Deconstruct(out int a, out int b)
    {
        a = A;
        b = B;
    }
}
