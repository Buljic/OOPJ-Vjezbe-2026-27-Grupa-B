// Program.cs
// Problem: Money je klasa, pa == poredi reference, ne vrijednosti.
// Dva jednaka iznosa nisu == ako su dva razlicita objekta.

class Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }
}

class Program
{
    static void Main()
    {
        var a = new Money(10, "EUR");
        var b = new Money(10, "EUR");

        Console.WriteLine(a == b);                // False: dvije reference
        Console.WriteLine(a.Amount + b.Amount);   // 20: rucno sabiranje
    }
}
