interface IPayment
{
    void Pay(decimal amount);
}

interface IRefundable
{
    void Refund(decimal amount);
}

interface IBoth : IPayment, IRefundable { }

class CardPayment : IPayment, IRefundable
{
    public void Pay(decimal amount)
        => Console.WriteLine($"Placeno: {amount} EUR");

    public void Refund(decimal amount)
        => Console.WriteLine($"Vraceno: {amount} EUR");
}
