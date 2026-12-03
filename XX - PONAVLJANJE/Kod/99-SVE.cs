namespace Ponavljanje;

// 99 - SVE NA JEDNOM MJESTU
// Čitaj odozgo nadolje. Svaki dio je mali primjer sa komentarom.
public static class Sve
{
    // delegate = "delegat": daješ zadatak metodi.
    // Potpis mora odgovarati: int (int, int).
    delegate int Operation(int a, int b);

    static int Add(int a, int b) => a + b;
    static int Sub(int a, int b) => a - b;

    // interface = ugovor: ko ga potpiše, mora imati te metode.
    interface IOperation
    {
        int Apply(int a, int b);
    }

    // klasa koja ispunjava ugovor
    class AddOperation : IOperation
    {
        public int Apply(int a, int b) => a + b;
    }

    static void Email(string m) => Console.WriteLine($"Email: {m}");
    static void Sms(string m) => Console.WriteLine($"SMS: {m}");

    public static void Run()
    {
        Console.WriteLine("== 1. delegate ==");
        // delegate promjenljiva drži metodu
        Operation op = Add;
        Console.WriteLine($"Add(2, 3) = {op(2, 3)}");
        op = Sub;
        Console.WriteLine($"Sub(2, 3) = {op(2, 3)}");

        Console.WriteLine();
        Console.WriteLine("== 2. Action ==");
        // Action = "radnja": nešto uradi, ne vraća rezultat
        Action<string> log = Console.WriteLine;
        log("Action: samo ispiše poruku");

        Console.WriteLine();
        Console.WriteLine("== 3. Func ==");
        // Func = "funkcija": prima ulaz, vraća rezultat
        Func<int, int> square = x => x * x;
        Console.WriteLine($"square(5) = {square(5)}");

        Console.WriteLine();
        Console.WriteLine("== 4. Predicate ==");
        // Predicate = "predikat": pitanje sa odgovorom true/false
        Predicate<int> isEven = x => x % 2 == 0;
        Console.WriteLine($"isEven(4) = {isEven(4)}");

        Console.WriteLine();
        Console.WriteLine("== 5. Comparison ==");
        // Comparison = "poređenje": dva elementa, koji je manji/veći
        Comparison<int> bySize = (a, b) => a - b;
        var numbers = new List<int> { 3, 1, 2 };
        numbers.Sort(bySize);
        Console.WriteLine($"sortirano = {string.Join(", ", numbers)}");

        Console.WriteLine();
        Console.WriteLine("== 6. lambda ==");
        // lambda = metoda bez imena: x => x + 1
        Func<int, int> inc = x => x + 1;
        Console.WriteLine($"inc(4) = {inc(4)}");

        Console.WriteLine();
        Console.WriteLine("== 7. anonimna metoda vs lambda ==");
        Action<string> oldWay = delegate (string s) { Console.WriteLine($"anonimna: {s}"); };
        Action<string> newWay = s => Console.WriteLine($"lambda: {s}");
        oldWay("test");
        newWay("test");

        Console.WriteLine();
        Console.WriteLine("== 8. multicast ==");
        // multicast = jedan poziv ide na više metoda
        Action<string> all = Email;
        all += Sms;
        all("poruka 1");
        all -= Sms;
        all("poruka 2");

        Console.WriteLine();
        Console.WriteLine("== 9. closure ==");
        // closure = lambda pamti varijablu izvana, ne kopiju
        int min = 100;
        Func<int, bool> isBig = x => x >= min;
        Console.WriteLine($"isBig(150) = {isBig(150)}");
        min = 200;
        Console.WriteLine($"poslije min=200: {isBig(150)}");

        Console.WriteLine();
        Console.WriteLine("== 10. interface ==");
        // interface = ugovor koji klasa mora ispuniti
        IOperation add = new AddOperation();
        Console.WriteLine($"add.Apply(2, 3) = {add.Apply(2, 3)}");

        Console.WriteLine();
        Console.WriteLine("== 11. functional interface ==");
        // U C# nema posebnog "functional interface".
        // Delegate/Func je to: metoda kao vrijednost.
        Func<int, int, int> addFunc = (a, b) => a + b;
        Console.WriteLine($"addFunc(2, 3) = {addFunc(2, 3)}");
        Console.WriteLine("Isto kao IOperation, samo bez klase i imena.");
    }
}
