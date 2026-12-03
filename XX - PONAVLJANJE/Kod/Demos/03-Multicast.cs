namespace Ponavljanje.Demos;

// 03 - multicast: jedna promjenljiva drži više metoda
static class Demo03
{
    static void Email(int id) => Console.WriteLine($"Email {id}");
    static void Sms(int id) => Console.WriteLine($"SMS {id}");

    public static void Run()
    {
        // multicast = "multi" + "cast": jedan poziv ide na VIŠE metoda.
        // Action<int> je gotov delegate tip: void (int).
        Action<int> n = Email;
        n += Sms; // dodaj metodu

        Console.WriteLine("-- Email + SMS --");
        n(17); // pozivaju se obje, redom

        n -= Email; // ukloni metodu
        Console.WriteLine("-- samo SMS --");
        n(18);
    }
}