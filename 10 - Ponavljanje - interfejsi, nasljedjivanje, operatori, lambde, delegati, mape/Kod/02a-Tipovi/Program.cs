IPayment payment = new CardPayment();
payment.Pay(50);

// payment.PrintSlip(); // compile error: IPayment nema PrintSlip

IList<string> names = new List<string> { "Amar", "Sara" };
Console.WriteLine(names.Count);
