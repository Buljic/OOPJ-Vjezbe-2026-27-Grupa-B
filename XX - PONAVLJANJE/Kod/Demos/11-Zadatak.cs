namespace Ponavljanje.Demos;

// 11 - mini zadatak: notifikacije preko Action<string>
static class Demo11
{
    // Zadatak:
    // 1) napravi email i sms kao Action<string>
    // 2) spoji ih u jedan preko +=
    // 3) pozovi za dvije poruke
    // 4) ukloni SMS i pozovi ponovo

    public static void Run()
    {
        Action<string> email = m => Console.WriteLine($"Email: {m}");
        Action<string> sms = m => Console.WriteLine($"SMS: {m}");

        Action<string> all = email;
        all += sms;

        Console.WriteLine("-- prije odjave --");
        all("Narudzba poslana");

        all -= sms;
        Console.WriteLine("-- poslije odjave --");
        all("Narudzba isporucena");
    }
}
