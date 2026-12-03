void Log(decimal x) => Console.WriteLine($"Log {x}");
void Sms(decimal x) => Console.WriteLine($"SMS {x}");
void Fake(decimal x) => Console.WriteLine($"Fake {x}");

var account = new Account();
account.BalanceChanged += Log;
account.BalanceChanged += Sms;
account.Deposit(100m);

account.BalanceChanged = Fake; // replaces all handlers
account.Deposit(50m);
account.BalanceChanged(1_000_000m); // fake event

class Account
{
    public decimal Balance { get; private set; }
    public Action<decimal>? BalanceChanged;

    public void Deposit(decimal amount)
    {
        Balance += amount;
        BalanceChanged?.Invoke(Balance);
    }
}
