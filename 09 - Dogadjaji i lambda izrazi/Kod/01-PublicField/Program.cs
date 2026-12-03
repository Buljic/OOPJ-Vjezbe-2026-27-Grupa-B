var account = new Account();
account.BalanceChanged += amount => Console.WriteLine($"Log: {amount:N2}");
account.BalanceChanged += amount => Console.WriteLine($"SMS: {amount:N2}");
account.Deposit(100m);

account.BalanceChanged = amount => Console.WriteLine($"Only me: {amount:N2}");
account.Deposit(50m);
account.BalanceChanged(1_000_000m);

class Account
{
    public Action<decimal>? BalanceChanged;
    public decimal Balance { get; private set; }

    public void Deposit(decimal amount)
    {
        Balance += amount;
        BalanceChanged?.Invoke(Balance);
    }
}
