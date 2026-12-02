namespace Oopj.V09;

public static class Events
{
    public static void PublicField()
    {
        Console.WriteLine("== 1. Public delegate field ==");
        var account = new AccountWithField();
        account.BalanceChanged += amount => Console.WriteLine($"  Log: {amount:N2}");
        account.BalanceChanged += amount => Console.WriteLine($"  SMS: {amount:N2}");
        account.Deposit(100m);

        account.BalanceChanged = amount => Console.WriteLine($"  Only me: {amount:N2}");
        account.Deposit(50m);
        account.BalanceChanged(1_000_000m);

        Console.WriteLine();
        Console.WriteLine("== 2. event: outside only += and -= ==");
        var restricted = new AccountWithEvent();
        restricted.BalanceChanged += amount => Console.WriteLine($"  Log: {amount:N2}");
        restricted.Deposit(100m);

        // This does not compile, on purpose:
        // restricted.BalanceChanged = amount => { };
        // restricted.BalanceChanged(1_000_000m);
    }

    public static void StandardPattern()
    {
        Console.WriteLine("== 3. Standard event pattern ==");
        var account = new BankAccount("1340-0000-1234", lowBalance: 100m);
        account.LowBalance += SendSms;
        account.LowBalance += (_, e) => Console.WriteLine($"  Log: below limit ({e.Balance:N2})");

        account.Deposit(500m);
        account.Withdraw(350m);
        account.Withdraw(80m);

        static void SendSms(object? sender, LowBalanceEventArgs e)
        {
            var account = (BankAccount)sender!;
            Console.WriteLine($"  SMS for {account.Number}: balance {e.Balance:N2}");
        }
    }

    public static void Unsubscribe()
    {
        Console.WriteLine("== 4. Subscribe and unsubscribe ==");
        var sensor = new Sensor();

        sensor.Reading += (_, t) => Console.WriteLine($"  A: {t} C");
        sensor.Reading -= (_, t) => Console.WriteLine($"  A: {t} C");
        sensor.Read(21);

        EventHandler<int> b = (_, t) => Console.WriteLine($"  B: {t} C");
        sensor.Reading += b;
        sensor.Read(22);
        sensor.Reading -= b;
        sensor.Read(23);
    }
}

public class AccountWithField
{
    public Action<decimal>? BalanceChanged;
    public decimal Balance { get; private set; }

    public void Deposit(decimal amount)
    {
        Balance += amount;
        BalanceChanged?.Invoke(Balance);
    }
}

public class AccountWithEvent
{
    public event Action<decimal>? BalanceChanged;
    public decimal Balance { get; private set; }

    public void Deposit(decimal amount)
    {
        Balance += amount;
        BalanceChanged?.Invoke(Balance);
    }
}

public class LowBalanceEventArgs(decimal balance) : EventArgs
{
    public decimal Balance { get; } = balance;
}

public class BankAccount(string number, decimal lowBalance)
{
    public string Number { get; } = number;
    public decimal Balance { get; private set; }

    public event EventHandler<LowBalanceEventArgs>? LowBalance;

    public void Deposit(decimal amount) => Balance += amount;

    public void Withdraw(decimal amount)
    {
        Balance -= amount;
        Console.WriteLine($"  Withdrawal {amount:N2}, balance {Balance:N2}");
        if (Balance < lowBalance)
        {
            OnLowBalance(new LowBalanceEventArgs(Balance));
        }
    }

    protected virtual void OnLowBalance(LowBalanceEventArgs e) =>
        LowBalance?.Invoke(this, e);
}

public class Sensor
{
    public event EventHandler<int>? Reading;

    public void Read(int temperature)
    {
        Console.WriteLine($"  Reading {temperature} C");
        Reading?.Invoke(this, temperature);
    }
}
