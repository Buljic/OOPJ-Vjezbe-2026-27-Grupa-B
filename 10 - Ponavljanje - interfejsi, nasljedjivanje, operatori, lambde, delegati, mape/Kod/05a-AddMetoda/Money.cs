class Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Add(Money a, Money b)
        => new Money(a.Amount + b.Amount, a.Currency); // novi iznos, ista valuta

    public override string ToString()
        => $"{Amount} {Currency}";
}
