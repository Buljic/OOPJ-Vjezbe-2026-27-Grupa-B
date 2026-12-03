namespace Ponavljanje.Demos;

// 00 - metoda se može čuvati u promjenljivoj
static class Demo00
{
    static void Pozdravi() => Console.WriteLine("Zdravo!");

    public static void Run()
    {
        // Action se zove Action ("radnja"): metoda nešto URADI, ne vraća rezultat.
        // Zato je Action dobar za "uradi ovo", a ne za "izračunaj ovo".
        Action pozdrav = Pozdravi;

        // poziv preko promjenljive
        pozdrav();
    }
}
