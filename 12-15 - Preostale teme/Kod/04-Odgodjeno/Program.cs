// 04-Odgodjeno/Program.cs
IEnumerable<string> ispiti = Rokovi();
Console.WriteLine("Iterator je pozvan, ali tijelo jos nije.");

foreach (string rok in ispiti)
{
    Console.WriteLine($" foreach je dobio: {rok}");
}
Console.WriteLine("Kraj petlje.");

static IEnumerable<string> Rokovi()
{
    Console.WriteLine("[start] tijelo iteratora pocinje");
    yield return "januarski";
    Console.WriteLine("[nastavak] poslije prvog yield");
    yield return "junski";
    Console.WriteLine("[nastavak] poslije drugog yield");
    yield return "septembarski";
    Console.WriteLine("[kraj] tijelo iteratora zavrsava");
}
