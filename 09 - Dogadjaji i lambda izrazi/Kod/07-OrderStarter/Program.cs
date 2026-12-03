// Zadatak 09: Order status event
// Popuni TODO dijelove. Ovo je starter, ne rjesenje.

var order = new Order(17, "Ajna");
var log = new List<string>();

// TODO 1: pretplati Notifications.Email i Notifications.Sms na StatusChanged
// TODO 2: pretplati lambdu koja dodaje $"{e.OldStatus} -> {e.NewStatus}" u log
// TODO 3: promijeni status na Paid, pa ponovo na Paid
// TODO 4: odjavi Notifications.Sms
// TODO 5: promijeni status na Shipped, pa na Delivered
// TODO 6: ispisi log

Console.WriteLine($"Log: {string.Join(", ", log)}");

enum OrderStatus { Created, Paid, Shipped, Delivered }

class StatusEventArgs : EventArgs
{
    public OrderStatus OldStatus { get; }
    public OrderStatus NewStatus { get; }

    public StatusEventArgs(OrderStatus oldStatus, OrderStatus newStatus)
    {
        OldStatus = oldStatus;
        NewStatus = newStatus;
    }
}

class Order
{
    public int Id { get; }
    public string Customer { get; }
    public OrderStatus Status { get; private set; } = OrderStatus.Created;

    public event EventHandler<StatusEventArgs>? StatusChanged;

    public Order(int id, string customer)
    {
        Id = id;
        Customer = customer;
    }

    public void ChangeStatus(OrderStatus newStatus)
    {
        // TODO 1: ako je newStatus == Status, izadji
        // TODO 2: zapamti oldStatus, postavi Status, pozovi OnStatusChanged
        throw new NotImplementedException("TODO: ChangeStatus");
    }

    protected virtual void OnStatusChanged(StatusEventArgs e)
        => StatusChanged?.Invoke(this, e);
}

static class Notifications
{
    public static void Email(object? sender, StatusEventArgs e)
    {
        var order = (Order)sender!; // sender je Order koji je podigao event
        Console.WriteLine($"Email to {order.Customer}: order #{order.Id} is {e.NewStatus}");
    }

    public static void Sms(object? sender, StatusEventArgs e)
    {
        var order = (Order)sender!;
        Console.WriteLine($"SMS to {order.Customer}: #{order.Id} {e.OldStatus} -> {e.NewStatus}");
    }
}
