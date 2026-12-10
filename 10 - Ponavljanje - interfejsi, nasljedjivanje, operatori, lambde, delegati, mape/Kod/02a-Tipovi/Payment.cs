interface IPayment
{
    void Pay(decimal amount);
}

class CardPayment : IPayment
{
    public void Pay(decimal amount)
        => Console.WriteLine($"Kartica: {amount} EUR");

    public void PrintSlip()
        => Console.WriteLine("Slip odstampan");
}
