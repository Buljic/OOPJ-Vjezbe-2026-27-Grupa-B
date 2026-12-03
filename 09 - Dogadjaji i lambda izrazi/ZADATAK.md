Starter: `Kod/07-OrderStarter/Program.cs`. Rjesenje nije u studentskom repou.

# Task 09: Order status

Class `Order` has `Id`, `Customer` and `Status`. Statuses are `Created`, `Paid`, `Shipped`, `Delivered`.

Add an event `StatusChanged` of type `EventHandler<StatusEventArgs>`. `StatusEventArgs` carries the old and the new status.

Requirements:

1. Raise the event only when the status actually changes. The same status twice must do nothing.
2. Add an email handler and an SMS handler.
3. Remove the SMS handler after the first change and show that it no longer runs.
4. Subscribe a lambda that appends every change to a log list. Print the log at the end.

Sequence to check: create the order, change to `Paid`, change to `Paid` again, remove SMS, change to `Shipped`, change to `Delivered`.

Expected: three log entries, email for all three changes, SMS only for the first.
