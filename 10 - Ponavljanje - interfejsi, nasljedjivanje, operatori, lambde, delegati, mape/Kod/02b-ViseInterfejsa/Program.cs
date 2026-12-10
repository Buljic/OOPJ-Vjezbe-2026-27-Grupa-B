CardPayment card = new CardPayment();
IPayment a = card;
IRefundable b = card;

a.Pay(50);
b.Refund(20);
Console.WriteLine(ReferenceEquals(a, b));
