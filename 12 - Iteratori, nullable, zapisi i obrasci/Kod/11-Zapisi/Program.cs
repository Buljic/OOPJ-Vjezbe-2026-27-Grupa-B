// 11-Zapisi/Program.cs
var s1 = new Student("Ajna", "Hodzic", "PF-1234");
var s2 = new Student("Ajna", "Hodzic", "PF-1234");

Console.WriteLine(s1);
Console.WriteLine(s1 == s2);
Console.WriteLine(ReferenceEquals(s1, s2));

var (ime, _, indeks) = s1;
Console.WriteLine($"{ime}, {indeks}");

var ajna = new StudentOcjene("Ajna", 2, [8, 9]);
var starija = ajna with { Godina = 3 };

Console.WriteLine(ajna.Godina);
Console.WriteLine(starija.Godina);

// Plitka kopija: lista je zajednicka za oba zapisa.
starija.Ocjene.Add(10);
Console.WriteLine(string.Join(", ", ajna.Ocjene));
Console.WriteLine(ReferenceEquals(ajna.Ocjene, starija.Ocjene));

var nova = ajna with { Ocjene = [.. ajna.Ocjene] };
nova.Ocjene.Add(7);
Console.WriteLine($"{ajna.Ocjene.Count} {nova.Ocjene.Count}");

var t1 = new TackaStruct(3, 4);
var t2 = new TackaStruct(3, 4);
Console.WriteLine(t1);
Console.WriteLine(t1 == t2);

public record Student(string Ime, string Prezime, string Indeks);

public record StudentOcjene(string Ime, int Godina, List<int> Ocjene);

public readonly record struct TackaStruct(int X, int Y);
