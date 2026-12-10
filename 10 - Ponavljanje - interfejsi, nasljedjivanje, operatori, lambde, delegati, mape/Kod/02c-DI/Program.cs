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

class CheckoutService
{
    private readonly IPayment payment;

    public CheckoutService(IPayment payment)
    {
        this.payment = payment;
    }

    public void Checkout(decimal amount)
        => payment.Pay(amount);
}

class Program
{
    static void Main()
    {
        var card = new CheckoutService(new CardPayment());
        card.Checkout(50);

        var cash = new CheckoutService(new CashPayment());
        cash.Checkout(20);
    }
}
