// Program.cs
// Operator je static metoda sa kljucnom rijeci operator.
// + sabira, == poredi vrijednosti, ToString odlucuje kako se objekat ispisuje.

class Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money operator +(Money a, Money b)
        => new Money(a.Amount + b.Amount, a.Currency);

    public static Money operator *(Money a, int factor)
        => new Money(a.Amount * factor, a.Currency);

    public static bool operator ==(Money a, Money b)
        => a.Amount == b.Amount && a.Currency == b.Currency;

    public static bool operator !=(Money a, Money b)
        => !(a == b);

    public override bool Equals(object? obj)
        => obj is Money other && this == other;

    public override int GetHashCode()
        => HashCode.Combine(Amount, Currency);

    public override string ToString()
        => $"{Amount} {Currency}";
}

class Program
{
    static void Main()
    {
        var a = new Money(10, "EUR");
        var b = new Money(20, "EUR");

        Console.WriteLine(a + b);                      // 30 EUR
        Console.WriteLine((a + b) * 2);                // 60 EUR
        Console.WriteLine(a == new Money(10, "EUR"));  // True
    }
}
