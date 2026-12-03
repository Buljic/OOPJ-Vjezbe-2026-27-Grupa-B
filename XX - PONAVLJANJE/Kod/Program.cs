using Ponavljanje;
using Ponavljanje.Demos;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("OOPJ - ponavljanje: delegati i lambde");
    Console.WriteLine();
    Console.WriteLine(" 0  Zagrijavanje: metoda kao vrijednost");
    Console.WriteLine(" 1  Problem: hard-coded notifikacije");
    Console.WriteLine(" 2  Delegat je tip");
    Console.WriteLine(" 3  Multicast: += i -=");
    Console.WriteLine(" 4  Delegat kao parametar");
    Console.WriteLine(" 5  Ugradjeni tipovi: Action, Func, Predicate, Comparison");
    Console.WriteLine(" 6  Anonimna metoda vs lambda");
    Console.WriteLine(" 7  Sintaksa lambde");
    Console.WriteLine(" 8  Lambda u listi");
    Console.WriteLine(" 9  Closure");
    Console.WriteLine("10  For zamka");
    Console.WriteLine("11  Mini zadatak");
    Console.WriteLine("99  Sve na jednom mjestu (cjelina)");
    Console.WriteLine(" q  Izlaz");
    Console.Write("Izbor: ");

    var choice = Console.ReadLine()?.Trim();

    Console.WriteLine();
    switch (choice)
    {
        case "0": Demo00.Run(); break;
        case "1": Demo01.Run(); break;
        case "2": Demo02.Run(); break;
        case "3": Demo03.Run(); break;
        case "4": Demo04.Run(); break;
        case "5": Demo05.Run(); break;
        case "6": Demo06.Run(); break;
        case "7": Demo07.Run(); break;
        case "8": Demo08.Run(); break;
        case "9": Demo09.Run(); break;
        case "10": Demo10.Run(); break;
        case "11": Demo11.Run(); break;
        case "99": Sve.Run(); break;
        case "q": return;
        default: Console.WriteLine("Nepoznat izbor."); break;
    }

    Console.WriteLine();
    Console.WriteLine("Enter za nastavak...");
    Console.ReadLine();
}
