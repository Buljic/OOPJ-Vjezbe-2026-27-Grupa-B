// 09-Prosirenja/Program.cs
Console.WriteLine("Zenica".PocinjeVelikimSlovom());
Console.WriteLine("zenica".PocinjeVelikimSlovom());
Console.WriteLine("Ajna Hodzic".Inicijali());
Console.WriteLine(StringProsirenja.PocinjeVelikimSlovom("Tekst"));

List<int> ocjene = [8, 10, 7];

Console.WriteLine($"Prosjek: {ocjene.Prosjek():F2}");
ocjene.Ispisi("Ocjene");
new[] { "Zenica", "Tuzla" }.Ispisi("Gradovi");

// C# 14 blok extension: svojstvo i metoda
Console.WriteLine("Zenica".PocinjeVelikim);
Console.WriteLine("zenica".JePrazna());

static class StringProsirenja
{
    public static bool PocinjeVelikimSlovom(this string s) =>
        !string.IsNullOrEmpty(s) && char.IsUpper(s[0]);

    public static string Inicijali(this string punoIme) =>
        string.Concat(punoIme
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(dio => $"{dio[0]}."));
}

static class Prosirenja
{
    public static double Prosjek(this IEnumerable<int> brojevi) =>
        brojevi.Average();

    public static void Ispisi<T>(this IEnumerable<T> izvor, string naslov)
    {
        Console.WriteLine($"{naslov}:");
        foreach (T x in izvor)
        {
            Console.WriteLine($" - {x}");
        }
    }
}

static class NovaProsirenja
{
    extension(string s)
    {
        public bool PocinjeVelikim => s.Length > 0 && char.IsUpper(s[0]);
        public bool JePrazna() => s.Length == 0;
    }
}
