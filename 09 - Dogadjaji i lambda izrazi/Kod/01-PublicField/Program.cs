void Log(decimal x) => Console.WriteLine($"Log {x}");
void Sms(decimal x) => Console.WriteLine($"SMS {x}");
void Fake(decimal x) => Console.WriteLine($"Fake {x}"); // lazni handler iz Program.cs

var account = new Account();
account.BalanceChanged += Log;
account.BalanceChanged += Sms;
account.Deposit(100m);

account.BalanceChanged = Fake; // zamijeni sve handlere; ostaje samo Fake
account.Deposit(50m);
account.BalanceChanged(1_000_000m); // poziv izvana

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
