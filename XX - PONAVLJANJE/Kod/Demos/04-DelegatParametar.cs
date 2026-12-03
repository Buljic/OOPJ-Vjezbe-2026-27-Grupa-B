namespace Ponavljanje.Demos;

// 04 - metoda se prosljeđuje kao parametar
static class Demo04
{
    // Action<int> = metoda koja prima int i ne vraća ništa
    static void Send(int id, Action<int> kanal) => kanal(id);

    static void Email(int id) => Console.WriteLine($"Email {id}");

    public static void Run()
    {
        Send(17, Email);
        Send(18, id => Console.WriteLine($"Log {id}"));
    }
}
