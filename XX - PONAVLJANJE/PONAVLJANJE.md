# Ponavljanje: delegati i lambda izrazi

Kratak pregled svega što smo radili. Za svaki pojam piše:

- **šta znači** i zašto se tako zove,
- **primjer**,
- **kako se koristi** i gdje se sreće.

Kod je u folderu `Kod/`. Za brzi pregled otvori `Kod/99-SVE.cs`, a za pojedinačne primjere pokreni `dotnet run` i izaberi broj iz menija.

---

## 1. delegate

**Šta znači:** tip koji drži metodu. Promjenljiva ne radi sama, nego kaže metodi „ti to uradi“.

**Zašto se tako zove:** „delegat“ znači da nekome daješ zadatak. Ovdje promjenljiva daje zadatak metodi.

**Primjer:**

```csharp
delegate int Operation(int a, int b);

static int Add(int a, int b) => a + b;
static int Sub(int a, int b) => a - b;

Operation op = Add;
Console.WriteLine(op(2, 3)); // 5

op = Sub;
Console.WriteLine(op(2, 3)); // -1
```

**Kako se koristi:** deklarišeš `delegate`, metoda mora imati isti potpis, dodijeliš ime metode, pozivaš `op(...)`.

---

## 2. Action

**Šta znači:** gotov delegate za radnju **bez** povratne vrijednosti.

**Zašto se tako zove:** „action“ = radnja. Metoda nešto uradi, ali ne vraća rezultat.

**Primjer:**

```csharp
Action<string> log = Console.WriteLine;
log("poruka");

Action pozdrav = () => Console.WriteLine("Zdravo");
pozdrav();
```

**Kako se koristi:** `Action` bez parametara, `Action<T>` prima jedan, `Action<T1, T2>` dva.

---

## 3. Func

**Šta znači:** delegate koji **vraća** vrijednost.

**Zašto se tako zove:** „func“ = funkcija. Kao u matematici: ulaz → rezultat.

**Primjer:**

```csharp
Func<int, int> square = x => x * x;
Console.WriteLine(square(5)); // 25

Func<int, int, int> add = (a, b) => a + b;
Console.WriteLine(add(2, 3)); // 5
```

**Kako se koristi:** `Func<TResult>` ne prima ništa, `Func<T, TResult>` prima jedan, zadnji tip je rezultat.

---

## 4. Predicate

**Šta znači:** delegate koji prima element i vraća `bool`.

**Zašto se tako zove:** „predikat“ = tvrdnja ili pitanje o elementu.

**Primjer:**

```csharp
Predicate<int> isEven = x => x % 2 == 0;
Console.WriteLine(isEven(4)); // True

var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
var evens = numbers.FindAll(isEven);
Console.WriteLine(string.Join(", ", evens)); // 2, 4, 6
```

**Kako se koristi:** `FindAll`, `Exists`, `RemoveAll`.

---

## 5. Comparison

**Šta znači:** delegate koji poredi **dva** elementa i vraća `int`.

**Zašto se tako zove:** „comparison“ = poređenje. Kaže koji je element manji, a koji veći.

**Primjer:**

```csharp
Comparison<int> bySize = (a, b) => a - b;

var numbers = new List<int> { 3, 1, 2 };
numbers.Sort(bySize);
Console.WriteLine(string.Join(", ", numbers)); // 1, 2, 3
```

**Kako se koristi:** `List.Sort(comparison)`, `Array.Sort`.

**Zapamti:** negativno = prvi je manji, nula = jednaki, pozitivno = drugi je manji.

---

## 6. lambda

**Šta znači:** metoda bez imena.

**Zašto se tako zove:** „lambda“ je kratak zapis funkcije na mjestu gdje se koristi.

**Primjer:**

```csharp
Func<int, int> inc = x => x + 1;
Console.WriteLine(inc(4)); // 5

Action<string> print = s => Console.WriteLine(s);
Func<int, int, int> add = (a, b) => a + b;
```

**Kako se koristi:** `x => izraz`; za više linija `{ ... return ...; }`. Tip joj daje delegate lijevo — `var f = x => x;` ne radi.

---

## 7. anonimna metoda vs lambda

**Šta znači:** stariji zapis metode bez imena naspram kraćeg zapisa.

**Zašto se tako zove:** anonimna metoda = metoda bez imena. Lambda = kraći zapis iste ideje.

**Primjer:**

```csharp
Action<string> a = delegate (string s) { Console.WriteLine(s); };
Action<string> b = s => Console.WriteLine(s);

a("test");
b("test");
```

**Kako se koristi:** ponašaju se isto; lambda je čitljivija i danas se češće koristi.

---

## 8. multicast

**Šta znači:** jedan delegate drži **više** metoda.

**Zašto se tako zove:** „multi“ = više, „cast“ = poziv. Jedan poziv ide na više metoda.

**Primjer:**

```csharp
static void Email(string m) => Console.WriteLine($"Email: {m}");
static void Sms(string m) => Console.WriteLine($"SMS: {m}");

Action<string> all = Email;
all += Sms;
all("poruka 1"); // Email, pa SMS

all -= Sms;
all("poruka 2"); // samo Email
```

**Kako se koristi:** `+=` pretplata, `-=` odjava. Moraš ukloniti istu metodu koju si dodao.

---

## 9. closure

**Šta znači:** lambda pamti varijablu izvana.

**Zašto se tako zove:** lambda se „zatvori“ oko vanjske varijable i nosi je sa sobom.

**Primjer:**

```csharp
int min = 100;
Func<int, bool> isBig = x => x >= min;
Console.WriteLine(isBig(150)); // True

min = 200;
Console.WriteLine(isBig(150)); // False
```

**Kako se koristi:** lambda ne kopira vrijednost, nego drži istu varijablu. Zato vidi i kasniju promjenu.

```csharp
static Func<int> MakeCounter()
{
    int n = 0;
    return () => ++n;
}

var counter = MakeCounter();
Console.WriteLine(counter()); // 1
Console.WriteLine(counter()); // 2
```

---

## 10. interface

**Šta znači:** ugovor koji klasa mora ispuniti.

**Zašto se tako zove:** „interface“ = zajednička granica. Kaže **šta** klasa mora znati raditi, a ne **kako**.

**Primjer:**

```csharp
interface IOperation
{
    int Apply(int a, int b);
}

class AddOperation : IOperation
{
    public int Apply(int a, int b) => a + b;
}

IOperation op = new AddOperation();
Console.WriteLine(op.Apply(2, 3)); // 5
```

**Kako se koristi:** klasa nasljeđuje interface i mora implementirati sve njegove metode.

---

## 11. functional interface

**Šta znači:** interface koji ima **jednu** metodu.

**Zašto se tako zove:** „functional“ jer predstavlja jednu funkciju. U C# za to najčešće koristimo delegate, `Action` i `Func`.

**Primjer:**

```csharp
// interface + klasa
IOperation op = new AddOperation();
Console.WriteLine(op.Apply(2, 3)); // 5

// isto, bez klase
Func<int, int, int> add = (a, b) => a + b;
Console.WriteLine(add(2, 3)); // 5
```

**Kako se koristi:** umjesto interface sa jednom metodom i klase koja je implementira, možeš koristiti `Func` ili `Action` i lambdu.

---

## Bonus: `for` zamka

Lambda se ne izvršava kada je dodata, nego kada se pozove.

```csharp
var actions = new List<Action>();

for (int i = 0; i < 3; i++)
    actions.Add(() => Console.Write(i + " "));

foreach (var a in actions) a(); // 3 3 3
```

Sve lambde dijele istu varijablu `i`, pa na kraju sve vide zadnju vrijednost. Popravka je kopija unutar iteracije:

```csharp
actions.Clear();

for (int i = 0; i < 3; i++)
{
    int copy = i;
    actions.Add(() => Console.Write(copy + " "));
}

foreach (var a in actions) a(); // 0 1 2
```

---

## Mini zadatak

Napravi `email` i `sms` kao `Action<string>`, spoji ih u jedan preko `+=`, pozovi za dvije poruke, zatim ukloni SMS i pozovi ponovo.

```csharp
Action<string> email = m => Console.WriteLine($"Email: {m}");
Action<string> sms = m => Console.WriteLine($"SMS: {m}");

Action<string> all = email;
all += sms;

all("Narudzba poslana"); // Email + SMS

all -= sms;
all("Narudzba isporucena"); // samo Email
```

---

## Najčešće greške

- `var f = x => x * x;` — ne radi, lambda nema tip bez delegate lijevo.
- `Func` bez povratnog tipa — ne postoji; ako nema rezultata, koristi `Action`.
- `-=` sa novom lambdom — ne uklanja; sačuvaj delegat u promjenljivu ili koristi imenovanu metodu.
- miješati `Action` i `Func` — `Action` ne vraća, `Func` vraća.

---

## Generalne analogije

- **Dugme na ekranu:** `button.Click += handler;` je isto kao `addEventListener("click", handler)` u JavaScriptu. Kada se dugme klikne, pozove se tvoja metoda.
- **Callback:** metoda koju proslijediš drugoj metodi da je pozove kasnije.
- **Narudžba:** jedna metoda objavi promjenu, druge reaguju (email, SMS, log).
- **Lambda:** kratka funkcija na mjestu upotrebe, kao arrow funkcija u JavaScriptu.
- **Functional interface:** ugovor sa jednom metodom; u C# se za to koriste delegati.

---

## Brzi podsjetnik

| Pojam | Šta je | Primjer |
|---|---|---|
| `delegate` | tip koji drži metodu | `Operation op = Add;` |
| `Action` | radnja bez rezultata | `Action<string> log = Console.WriteLine;` |
| `Func` | funkcija sa rezultatom | `Func<int, int> square = x => x * x;` |
| `Predicate` | pitanje, vraća `bool` | `Predicate<int> isEven = x => x % 2 == 0;` |
| `Comparison` | poređenje dva elementa | `(a, b) => a - b` |
| lambda | metoda bez imena | `x => x + 1` |
| multicast | više metoda u jednom delegateu | `all += Sms;` |
| closure | lambda pamti vanjsku varijablu | `x => x >= min` |
| interface | ugovor za klase | `class AddOperation : IOperation` |
| functional interface | interface sa jednom metodom | `Func<int, int, int>` |
