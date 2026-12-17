# Zadatak: izvlačenje knjiga iz zalihe

Dopunite program koji vodi zalihu knjige. Početna zaliha knjige **OOP u C#** je 5 primjeraka. Metoda `Izvuci` treba provjeriti zahtjev i smanjiti zalihu samo ako je izvlačenje moguće.

## Gdje raditi i kako pokrenuti

Otvorite `Kod/12-Zadatak/Program.cs` i dopunite dijelove označene komentarima `TODO 1` do `TODO 4`. Primjer vlastitog izuzetka koji smo radili na času nalazi se u `Kod/11-VlastitiIzuzetak/Program.cs`.

Iz foldera `11 - Izuzeci` pokrenite:

```bash
dotnet run --project Kod/12-Zadatak
```

**Početni kod je namjerno nedovršen.** Projekat možete kompajlirati, ali pokretanje prije izmjena završava s `NotImplementedException`. Prvo dopunite `TODO 4`, kako biste mogli koristiti konstruktor iz `TODO 2`, zatim uradite `TODO 1–3` i ponovo pokrenite program.

## Šta treba uraditi

### TODO 1 — Provjera količine

U metodi `Izvuci`, prije traženja knjige, provjerite `quantity` pomoću `ArgumentOutOfRangeException.ThrowIfNegativeOrZero`. Količina mora biti veća od nule; za nulu ili negativan broj metoda treba baciti izuzetak.

### TODO 2 — Nema dovoljno knjiga

Nakon što pronađete `book`, uporedite traženu količinu `quantity` s dostupnom zalihom `book.Stock`. Ako je tražena količina veća, bacite `InsufficientStockException`, prosljeđujući konstruktoru prvo `quantity`, a zatim `book.Stock`. Zaliha se tada ne smije promijeniti.

### TODO 3 — Uspješno izvlačenje

Ako su provjere prošle, umanjite `book.Stock` za `quantity` i ispišite `Izvuceno: X, preostalo: Y`, gdje su `X` izvučena količina, a `Y` nova zaliha. Uklonite postojeći `throw new NotImplementedException(...)`.

### TODO 4 — Vlastiti izuzetak

U klasi `InsufficientStockException` dodajte:

- Konstruktor bez parametara.
- Konstruktor koji prima `string message` i prosljeđuje poruku baznoj klasi `Exception`.
- Konstruktor koji prima `string message` i `Exception innerException` te oba prosljeđuje baznoj klasi.
- Konstruktor `(int requested, int available)` koji popunjava svojstva `Requested` i `Available`. Možete proslijediti opisnu poruku baznoj klasi.

`Requested` je tražena količina, `Available` je zaliha u trenutku pokušaja, a `Missing` je broj primjeraka koji nedostaju: `Requested - Available`. Zamijenite privremenu vrijednost `0` u svojstvu `Missing` odgovarajućim izrazom.

## Kako provjeriti rezultat

Tri poziva na početku programa izvršavaju se redom nad **istom zalihom**:

1. Izvlačenje 2 primjerka uspijeva: od 5 ostaju 3.
2. Zahtjev za 10 ne uspijeva: dostupna su 3, pa nedostaje `10 - 3 = 7`. Zaliha ostaje 3.
3. Zahtjev za 0 baca `ArgumentOutOfRangeException`; `Probe` ga hvata kroz `ArgumentException` jer je to njegova bazna klasa.

`Probe` već sadrži `try`, `catch` i `finally`. Nakon svakog poziva ispisuje se i poruka iz `finally` bloka. Očekivani ispis nakon izmjena:

```text
Izvuceno: 2, preostalo: 3
finally: operacija zavrsena
Nedostaje: 7
finally: operacija zavrsena
Argument: ArgumentOutOfRangeException, quantity
finally: operacija zavrsena
```
