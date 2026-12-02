using Oopj.V09;

if (args.Length > 0)
{
    Run(args[0]);
    return;
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine("OOPJ 09 - Events and lambda expressions");
    Console.WriteLine("  1) Public delegate field vs event");
    Console.WriteLine("  2) Standard event pattern");
    Console.WriteLine("  3) Unsubscribe");
    Console.WriteLine("  4) Lambda basics");
    Console.WriteLine("  5) Closure");
    Console.WriteLine("  6) for loop trap");
    Console.WriteLine("  7) Task: orders");
    Console.WriteLine("  0) Exit");
    Console.Write("Choice: ");

    string? input = Console.ReadLine();
    if (input is null || input.Trim() == "0")
    {
        break;
    }

    Run(input.Trim());
}

static void Run(string choice)
{
    Console.WriteLine();
    switch (choice)
    {
        case "1": Events.PublicField(); break;
        case "2": Events.StandardPattern(); break;
        case "3": Events.Unsubscribe(); break;
        case "4": Lambdas.Basics(); break;
        case "5": Lambdas.Closure(); break;
        case "6": Lambdas.ForTrap(); break;
        case "7": Orders.Run(); break;
        default:
            Console.WriteLine("Unknown choice.");
            break;
    }
}
