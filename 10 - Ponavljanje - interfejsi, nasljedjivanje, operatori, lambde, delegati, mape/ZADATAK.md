# Zadaća: prodavnica sa pet TODO zadataka

Starter je u `Kod/09-Zadatak`. Program se kompajlira i prije izmjena. Pet TODO komentara traži
pet koncepata sa vježbi. Rješenje ne gledaj prije roka.

## Pokretanje

Iz foldera ove sedmice:

```
dotnet run --project Kod/09-Zadatak
```

## Šta treba uraditi

Otvorite `Kod/09-Zadatak/Program.cs` i pronađite komentare `TODO 1` do `TODO 5`.
Program već radi: prvo ga pokrenite i pogledajte ispis, a zatim mijenjajte kod redom.
Nakon svake izmjene ponovo ga pokrenite. Zadaci nadograđuju isti program.

### TODO 1 — Nasljeđivanje i override

U katalogu se knjige čuvaju kroz tip `Product`. Zbog toga se trenutno za knjigu poziva
bazni `Describe`, a autor se ne ispisuje.

1. U klasi `Book` pronađite metodu `Describe` i zamijenite `new` sa `override`.
2. Iskoristite `base.Describe()` za naziv i cijenu, a zatim dodajte ime autora.
3. Pokrenite program i provjerite da se u katalogu uz obje knjige vidi autor.

### TODO 2 — Operatori i jednakost

Klasa `Money` trenutno ima metodu `Add`. Želimo sabirati iznose pomoću `+` i porediti
iznose pomoću `==`.

1. U klasi `Money` zamijenite `Add` operatorom `+` koji vraća novi `Money` sa zbirom
   iznosa. U ovom primjeru svi iznosi su u istoj valuti.
2. Dodajte `==` i `!=` tako da su dva iznosa jednaka kada imaju isti iznos **i** valutu.
   Uskladite i `Equals` i `GetHashCode` s tim pravilom jednakosti.
3. U `Main` zamijenite poziv `total.Add(...)` izrazom sa `+`.
4. Provjerite je li `total == new Money(955, "EUR")` i, ako jeste, ispišite
   `Provjera: tacno`.

### TODO 3 — Interfejs za plaćanje

Metoda `Pay` sada prima tekst poput `"card"` i sama odlučuje koju klasu napraviti.
Umjesto toga, metoda koja obavlja plaćanje treba dobiti već odabrani način plaćanja.

1. Napravite interfejs `IPayment` koji sadrži `void Pay(decimal amount)`.
2. Neka `CardPayment` i `CashPayment` implementiraju `IPayment`.
3. Zamijenite postojeću metodu `Pay(string type, ...)` metodom
   `Checkout(IPayment payment, decimal amount)`, koja poziva `payment.Pay(amount)`.
4. U `Main` pozovite `Checkout` s objektom `CardPayment` i iznosom 900.

### TODO 4 — Lambda i delegat

`FindProducts` sada uvijek traži proizvode jeftinije od zadane cijene. Promijenite je
kako bi mogla primiti različite uslove.

1. Umjesto parametra `decimal maxPrice`, neka `FindProducts` primi
   `Func<Product, bool> filter`. U petlji pozovite `filter(p)` da odlučite dodaje li se
   proizvod u rezultat.
2. U `Main` pozovite metodu s lambdom `p => p.Price <= 50` i ispišite pronađene proizvode.
3. Na mjestu notifikacije napravite `Action<string> notify`. Dodajte mu postojeće metode
   `Log` i `Email`, pa ga pozovite jednom s tekstom `Nova narudzba`. Obje metode trebaju
   ispisati svoju poruku.

### TODO 5 — Mapa proizvoda

`FindByCode` trenutno traži proizvod prolaskom kroz listu. Napravite mapu u kojoj je
šifra ključ, a proizvod vrijednost.

1. Napravite `Dictionary<string, Product>` i napunite ga proizvodima iz kataloga koristeći
   `Code` kao ključ.
2. Pomoću `TryGetValue` potražite šifru `"L-1"`. Ako postoji, ispišite opis proizvoda;
   ako ne postoji, ispišite `Nema`.
3. Zamijenite dosadašnji poziv `FindByCode` i uklonite metodu ako je više ne koristite.

## Očekivani ispis poslije izmjena

```
KATALOG
Clean Code (30 EUR) - autor: Robert Martin
ThinkPad (900 EUR) - 16 GB RAM
OOP u C# (25 EUR) - autor: Dzelihodzic
Ukupno: 955 EUR
Provjera: tacno
PLACANJE
Kartica: 900 EUR
FILTER do 50 EUR
Clean Code (30 EUR) - autor: Robert Martin
OOP u C# (25 EUR) - autor: Dzelihodzic
PO SIFRI
ThinkPad (900 EUR) - 16 GB RAM
NOTIFIKACIJA
LOG: Nova narudzba
EMAIL: Nova narudzba
```

Rok i način predaje: po dogovoru na vježbama. Ako radiš u repou, napravi branch `ime-prezime`;
ako ne, pošalji `Program.cs`.
