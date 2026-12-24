// 12-Obrasci/Program.cs
object?[] vrijednosti = [42, "Zenica", 3.14, new Student("Ajna", 9.1), null, 'x'];
foreach (object? v in vrijednosti)
{
    Console.WriteLine(Opisi(v));
}

Console.WriteLine();
double[] mjerenja = [-41.5, -10.0, 0.0, 12.5, double.NaN];
foreach (double m in mjerenja)
{
    Console.WriteLine($"{m}: {Klasifikuj(m)}");
}

Console.WriteLine();
string[] adrese =
[
    "https://unze.ba:443/",
    "http://localhost:5000/",
    "ftp://arhiva.unze.ba/",
    "http://unze.ba:8080/",
];
foreach (string a in adrese)
{
    Console.WriteLine($"{a,-28} {DozvolitiPristup(new Uri(a))}");
}

Console.WriteLine();
Console.WriteLine(Kvadrant(new Tacka(-3, 4)));
Console.WriteLine(Kvadrant(new Tacka(0, 7)));

Console.WriteLine();
string[][] komande =
[
    ["upisi", "Ajna", "Hodzic"],
    ["ocjena", "PF-1234", "9"],
    ["brisi"],
    ["pomoc", "sve", "komande"],
    [],
];
foreach (string[] k in komande)
{
    Console.WriteLine(Izvrsi(k));
}

static string Opisi(object? o) => o switch
{
    int broj => $"cijeli broj {broj}",
    string { Length: > 3 } s => $"string {s}",
    double => "neki double",
    Student st => $"student {st.Ime}",
    null => "null",
    _ => $"nesto drugo ({o?.GetType().Name})",
};

static string Klasifikuj(double m) => m switch
{
    < -40.0 => "Preslabo",
    >= -40.0 and < 0.0 => "Nisko",
    0.0 => "Nula",
    > 0.0 => "Pozitivno",
    _ when double.IsNaN(m) => "NaN",
    _ => "Nepoznato",
};

static bool DozvolitiPristup(Uri uri) => uri switch
{
    { Scheme: "http", Port: 80 } => true,
    { Scheme: "https", Port: 443 } => true,
    { Scheme: "ftp", Port: 21 } => true,
    { IsLoopback: true } => true,
    _ => false,
};

static string Kvadrant(Tacka t) => t switch
{
    (0, _) or (_, 0) => "na osi",
    (> 0, > 0) => "I",
    (< 0, > 0) => "II",
    (< 0, < 0) => "III",
    _ => "IV",
};

static string Izvrsi(string[] args) => args switch
{
    ["upisi", var ime, var prezime] => $"Upisan: {ime} {prezime}",
    ["ocjena", var indeks, var o] when int.TryParse(o, out int n) && n is >= 5 and <= 10
        => $"{indeks} dobio ocjenu {n}",
    ["brisi", ..] => "Brisanje zahtijeva broj indeksa.",
    ["pomoc", .. var ostalo] => $"Pomoc za: {string.Join(' ', ostalo)}",
    [] => "Prazna komanda.",
    _ => "Nepoznata komanda.",
};

record Student(string Ime, double Prosjek);
record Tacka(int X, int Y);
