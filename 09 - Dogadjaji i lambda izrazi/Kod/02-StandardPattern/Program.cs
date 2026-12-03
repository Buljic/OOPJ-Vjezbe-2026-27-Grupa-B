var account = new BankAccount("1340-0000-1234", lowBalance: 100m);
account.LowBalance += SendSms;
account.LowBalance += (_, e) => Console.WriteLine($"Log: below limit ({e.Balance:N2})");

account.Deposit(500m);
account.Withdraw(350m);
account.Withdraw(80m);

static void SendSms(object? sender, LowBalanceEventArgs e)
{
    var account = (BankAccount)sender!;
    Console.WriteLine($"SMS for {account.Number}: balance {e.Balance:N2}");
}

class LowBalanceEventArgs(decimal balance) : EventArgs
{
    public decimal Balance { get; } = balance;
}

class BankAccount(string number, decimal lowBalance)
{
    public string Number { get; } = number;
    public decimal Balance { get; private set; }

    public event EventHandler<LowBalanceEventArgs>? LowBalance;

    public void Deposit(decimal amount) => Balance += amount;

    public void Withdraw(decimal amount)
    {
        Balance -= amount;
        Console.WriteLine($"Withdrawal {amount:N2}, balance {Balance:N2}");
        if (Balance < lowBalance)
        {
            OnLowBalance(new LowBalanceEventArgs(Balance));
        }
    }

    protected virtual void OnLowBalance(LowBalanceEventArgs e) =>
        LowBalance?.Invoke(this, e);
}
