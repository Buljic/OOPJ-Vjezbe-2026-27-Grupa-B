namespace Oopj.V09;

public static class Orders
{
    public static void Run()
    {
        Console.WriteLine("== 7. Task: orders ==");
        var order = new Order(17, "Ajna");

        order.StatusChanged += Notifications.Email;
        order.StatusChanged += Notifications.Sms;

        var log = new List<string>();
        order.StatusChanged += (_, e) => log.Add($"{e.OldStatus} -> {e.NewStatus}");

        order.ChangeStatus(OrderStatus.Paid);
        order.ChangeStatus(OrderStatus.Paid);
        order.StatusChanged -= Notifications.Sms;
        order.ChangeStatus(OrderStatus.Shipped);
        order.ChangeStatus(OrderStatus.Delivered);

        Console.WriteLine($"  Log: {string.Join(", ", log)}");
    }
}

public enum OrderStatus
{
    Created,
    Paid,
    Shipped,
    Delivered
}

public class StatusEventArgs(OrderStatus oldStatus, OrderStatus newStatus) : EventArgs
{
    public OrderStatus OldStatus { get; } = oldStatus;
    public OrderStatus NewStatus { get; } = newStatus;
}

public class Order(int id, string customer)
{
    public int Id { get; } = id;
    public string Customer { get; } = customer;
    public OrderStatus Status { get; private set; } = OrderStatus.Created;

    public event EventHandler<StatusEventArgs>? StatusChanged;

    public void ChangeStatus(OrderStatus newStatus)
    {
        if (newStatus == Status)
        {
            return;
        }

        var oldStatus = Status;
        Status = newStatus;
        OnStatusChanged(new StatusEventArgs(oldStatus, newStatus));
    }

    protected virtual void OnStatusChanged(StatusEventArgs e) =>
        StatusChanged?.Invoke(this, e);
}

public static class Notifications
{
    public static void Email(object? sender, StatusEventArgs e)
    {
        var order = (Order)sender!;
        Console.WriteLine($"  Email to {order.Customer}: order #{order.Id} is {e.NewStatus}");
    }

    public static void Sms(object? sender, StatusEventArgs e)
    {
        var order = (Order)sender!;
        Console.WriteLine($"  SMS to {order.Customer}: #{order.Id} {e.OldStatus} -> {e.NewStatus}");
    }
}
