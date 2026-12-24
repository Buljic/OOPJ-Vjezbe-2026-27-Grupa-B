// 04-Odgodjeno/Program.cs
IEnumerable<string> rokovi = Rokovi();
Console.WriteLine("Iterator je kreiran, tijelo jos nije.");

foreach (string rok in rokovi)
{
    Console.WriteLine($" foreach je dobio: {rok}");
}
Console.WriteLine("Kraj petlje.");

static IEnumerable<string> Rokovi()
{
    Console.WriteLine("[start]");
    yield return "januarski";
    Console.WriteLine("[nastavak]");
    yield return "junski";
    Console.WriteLine("[kraj]");
}
