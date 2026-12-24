// 14-Zadatak/Program.cs
// Zadatak: izvjestaj o ispitima (record + nullable + obrasci + iterator + prosirenje)
var ispiti = new List<Ispit>
{
    new("Matematika 1", 85),
    new("Programiranje 1", 47),
    new("Fizika", null),
    new("Engleski", 63),
};

foreach (Ispit ispit in ispiti)
{
    Console.WriteLine(Opis(ispit));
}

Console.WriteLine("Polozeni:");
foreach (Ispit ispit in Polozeni(ispiti))
{
    Console.WriteLine($" - {ispit.Predmet} ({ispit.Bodovi})");
}

double? prosjek = ispiti.Prosjek();
string opis = prosjek is null
    ? "nema ocijenjenih"
    : prosjek.Value.ToString("F2");
Console.WriteLine($"Prosjek: {opis}");

// TODO 1: switch izrazom sa obrascima vrati opis ispita:
//   85   -> "Matematika 1: položen (85)"
//   47   -> "Programiranje 1: pao (47)"
//   null -> "Fizika: nije ocijenjen"
static string Opis(Ispit ispit) => throw new NotImplementedException("TODO 1");

// TODO 2: iterator Polozeni vraca (yield return) samo ispite sa Bodovi >= 50.
static IEnumerable<Ispit> Polozeni(IEnumerable<Ispit> ispiti)
{
    throw new NotImplementedException("TODO 2");
}

static class IspitProsirenja
{
    // TODO 3: prosirenje Prosjek(this IEnumerable<Ispit>) vraca double?:
    //   prosjek samo ocijenjenih ispita, a null ako nema nijedne ocjene.
    public static double? Prosjek(this IEnumerable<Ispit> ispiti)
    {
        throw new NotImplementedException("TODO 3");
    }
}

record Ispit(string Predmet, int? Bodovi);
