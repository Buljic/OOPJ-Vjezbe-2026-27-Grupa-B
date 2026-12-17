# Zadatak: izvuci knjigu iz zalihe

Otvori `Kod/12-Zadatak/Program.cs` i dopuni TODO 1-4.

1. Odbaci nulu i negativnu kolicinu pomocu `ArgumentOutOfRangeException.ThrowIfNegativeOrZero`.
2. Ako je trazena kolicina veca od `book.Stock`, baci `InsufficientStockException`.
3. Smanji `book.Stock`, ispisi novu zalihu i obrisi `NotImplementedException`.
4. Dopuni `InsufficientStockException` standardnim konstruktorima, konstruktorom `(int requested, int available)` i svojstvima `Requested`, `Available`, `Missing`.

Ocekivani ispis:

```text
Izvuceno: 2, preostalo: 3
finally: operacija zavrsena
Nedostaje: 7
finally: operacija zavrsena
Argument: ArgumentOutOfRangeException, quantity
finally: operacija zavrsena
```
