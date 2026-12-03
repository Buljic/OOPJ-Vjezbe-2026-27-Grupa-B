namespace Ponavljanje.Demos;

// 02 - delegate je tip koji drži metodu
static class Demo02
{
    // delegate ("delegat") = kao da metodi daš zadatak:
    // promjenljiva ne radi sama, nego kaže metodi "ti to uradi".
    // Potpis mora odgovarati: void (int).
    delegate void Notify(int id);

    static void Email(int id) => Console.WriteLine($"Email {id}");
    static void Sms(int id) => Console.WriteLine($"SMS {id}");

    public static void Run()
    {
        Notify n = Email; // promjenljiva drži metodu
        n(17);

        n = Sms;
        n(18);
    }
}