// 13-AtributiRefleksija/Program.cs
using System.Reflection;

var ispravan = new Student { Ime = "Ajna", Indeks = "PF-1234", Prosjek = 9.1 };
var los = new Student { Ime = "", Indeks = "12", Prosjek = 11 };

Console.WriteLine($"Ajna: {Validator.Provjeri(ispravan).Count} grešaka");
foreach (string g in Validator.Provjeri(los))
{
    Console.WriteLine($"  {g}");
}

Console.WriteLine();
Console.WriteLine("Svojstva klase Student:");
foreach (PropertyInfo p in typeof(Student).GetProperties())
{
    Console.WriteLine($" {p.Name} : {p.PropertyType.Name}");
}

object napravljen = Activator.CreateInstance(typeof(Student))!;
Console.WriteLine(napravljen.GetType().Name);

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public abstract class ValidacijaAttribute : Attribute
{
    public abstract string? Provjeri(object? vrijednost);
}

public class ObaveznoAttribute : ValidacijaAttribute
{
    public override string? Provjeri(object? v) =>
        v is null or "" ? "obavezno polje" : null;
}

public class RasponAttribute : ValidacijaAttribute
{
    private readonly double _min, _max;

    public RasponAttribute(double min, double max)
    { _min = min; _max = max; }

    public override string? Provjeri(object? v) =>
        v is double d && (d < _min || d > _max)
            ? $"mora biti između {_min} i {_max}" : null;
}

public class Student
{
    [Obavezno]
    public string Ime { get; set; } = "";

    [Obavezno]
    public string Indeks { get; set; } = "";

    [Raspon(6, 10)]
    public double Prosjek { get; set; }
}

public static class Validator
{
    public static List<string> Provjeri(object objekat)
    {
        var greske = new List<string>();
        var tip = objekat.GetType();
        foreach (PropertyInfo p in tip.GetProperties())
        {
            object? vrijednost = p.GetValue(objekat);
            var atributi = p.GetCustomAttributes<ValidacijaAttribute>();
            foreach (var a in atributi)
                if (a.Provjeri(vrijednost) is string poruka)
                    greske.Add($"{p.Name}: {poruka}");
        }
        return greske;
    }
}
