// Program.cs
// Problem: Main zna svaku klasu placanja. Novi nacin znaci novu liniju u Main-u.

class CardPayment
{
    public void Pay(decimal amount)
        => Console.WriteLine($"Kartica: {amount} EUR");
}

class CashPayment
{
    public void Pay(decimal amount)
        => Console.WriteLine($"Gotovina: {amount} EUR");
}

class Program
{
    static void Main()
    {
        new CardPayment().Pay(50);
        new CashPayment().Pay(20);
    }
}
