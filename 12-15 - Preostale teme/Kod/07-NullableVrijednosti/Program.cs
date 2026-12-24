// 07-NullableVrijednosti/Program.cs
int? ocjena = null;                      // ispit jos nije ocijenjen
Nullable<int> bodovi = 78;               // isti tip, duzi zapis

Console.WriteLine($"ocjena.HasValue = {ocjena.HasValue}");
Console.WriteLine($"bodovi.HasValue = {bodovi.HasValue}");
Console.WriteLine($"bodovi.Value = {bodovi.Value}");
Console.WriteLine(ocjena.GetValueOrDefault());
Console.WriteLine(ocjena.GetValueOrDefault(5));

ocjena = 9;
int broj = ocjena.GetValueOrDefault();
Console.WriteLine(broj);
Console.WriteLine(typeof(int?) == typeof(Nullable<int>));

try
{
    int? prazno = null;
    Console.WriteLine(prazno!.Value);
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"Value bez vrijednosti: {e.Message}");
}

int? x = 5;
int? y = null;

// operatori jednakosti
Console.WriteLine(x == y);
Console.WriteLine(x == 5);
Console.WriteLine(y == null);
Console.WriteLine(y != 5);
// relacijski operatori: null se ne poredi ni sa cim
Console.WriteLine(x < 6);
Console.WriteLine(y < 6);
Console.WriteLine(y >= 6);
// aritmeticki operatori: null "zarazi" rezultat
Console.WriteLine(Prikazi(x + 5));
Console.WriteLine(Prikazi(x + y));
Console.WriteLine(Prikazi(-y));

// bool? trovalentna logika
bool? da = true, ne = false, nepoznato = null;
Console.WriteLine($"null & false = {PrikaziBool(nepoznato & ne)}");
Console.WriteLine($"null | true = {PrikaziBool(nepoznato | da)}");
Console.WriteLine($"null & true = {PrikaziBool(nepoznato & da)}");
Console.WriteLine($"null | false = {PrikaziBool(nepoznato | ne)}");

// pakovanje
object? o1 = ocjena;
object? o2 = y;
Console.WriteLine(o1?.GetType().Name ?? "null");
Console.WriteLine(o2?.GetType().Name ?? "null");
Console.WriteLine($"o1 is int: {o1 is int}");

static string Prikazi(int? v) => v?.ToString() ?? "null";

static string PrikaziBool(bool? b) => b?.ToString() ?? "null";
