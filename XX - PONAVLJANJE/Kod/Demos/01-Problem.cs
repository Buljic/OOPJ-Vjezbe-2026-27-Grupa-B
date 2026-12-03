namespace Ponavljanje.Demos;

// 01 - problem: metoda sama odlučuje šta šalje
static class Demo01
{
    class OrderService
    {
        public void Notify(int id)
        {
            Console.WriteLine($"Email {id}");
            Console.WriteLine($"SMS {id}");
        }
    }

    public static void Run()
    {
        var service = new OrderService();
        service.Notify(17);

        Console.WriteLine();
        Console.WriteLine("Ako dodamo log ili test, moramo mijenjati Notify.");
    }
}
