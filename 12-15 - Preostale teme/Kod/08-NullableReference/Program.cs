// 08-NullableReference/Program.cs
string ime = "Ajna";
Console.WriteLine($"Duzina imena: {ime.Length}");

string? grad = NadjiGrad(ime);
if (grad is not null)
{
    Console.WriteLine(grad.ToUpper());
}
Ispisi(grad ?? "nepoznato");

var s = new Student { Indeks = "PF-1234" };
Console.WriteLine(s.Indeks);

var studenti = new Dictionary<string, string>
{
    ["PF-1234"] = "Ajna",
    ["PF-2001"] = "Tarik",
};

string ime2 = Pronadji(studenti, "PF-1234")!;
Console.WriteLine(ime2.ToUpper());

string pogresno = Pronadji(studenti, "PF-9999")!;
try
{
    Console.WriteLine(pogresno.Length);
}
catch (NullReferenceException)
{
    Console.WriteLine("NullReferenceException: ! nije pomogao.");
}

Student? aktivan = new() { Ime = "Emina", Indeks = "PF-2001" };
Student? nema = null;

aktivan.Napomene ??= [];
aktivan.Napomene.Add("apsolvent");
aktivan?.Grad = "Zenica";
nema?.Grad = DobaviGrad();
aktivan?.Bodovi += 10;
Console.WriteLine($"{aktivan?.Ime}: {aktivan?.Grad}, {aktivan?.Bodovi} bodova");

static string? NadjiGrad(string ime) => ime == "Ajna" ? "Zenica" : null;

static void Ispisi(string tekst) => Console.WriteLine(tekst.Length);

static string? Pronadji(Dictionary<string, string> d, string k) =>
    d.TryGetValue(k, out var v) ? v : null;

static string DobaviGrad()
{
    Console.WriteLine("DobaviGrad() je pozvan");
    return "Kakanj";
}

class Student
{
    public string Ime { get; set; } = "";
    public string? Grad { get; set; }
    public int Bodovi { get; set; }
    public List<string>? Napomene { get; set; }
    public required string Indeks { get; set; }
}
