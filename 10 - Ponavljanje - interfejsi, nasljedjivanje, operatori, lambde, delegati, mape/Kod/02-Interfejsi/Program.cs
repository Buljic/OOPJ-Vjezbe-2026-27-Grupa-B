// Program.cs
// Rjesenje: interfejs je ugovor. Checkout zavisi od ugovora, ne od pojedinacnih klasa.

interface IPayment
{
    void Pay(decimal amount);
}

class CardPayment : IPayment
{
    public void Pay(decimal amount)
        => Console.WriteLine($"Kartica: {amount} EUR");
}

class CashPayment : IPayment
{
    public void Pay(decimal amount)
        => Console.WriteLine($"Gotovina: {amount} EUR");
}

class FakePayment : IPayment
{
    public void Pay(decimal amount)
        => Console.WriteLine($"TEST: {amount} EUR");
}

class Program
{
    static void Main()
    {
        Checkout(new CardPayment(), 50);
        Checkout(new CashPayment(), 20);
        Checkout(new FakePayment(), 5);
    }

    static void Checkout(IPayment payment, decimal amount)
        => payment.Pay(amount);
}
