# Zadatak: izvještaj o ispitima

Početna verzija je u `Kod/14-Zadatak`. Popunite tri TODO dijela. Ne mijenjajte `record Ispit`
niti pripremljene podatke.

1. `Opis(Ispit)` preko `switch` izraza sa obrascima:
   - `Bodovi: null` -> `"Predmet: nije ocijenjen"`
   - `Bodovi: >= 50` -> `"Predmet: položen (bodovi)"`
   - sve ostalo -> `"Predmet: pao (bodovi)"`

2. `Polozeni(IEnumerable<Ispit>)`: iterator sa `yield return` koji vraća samo ispite sa
   `Bodovi >= 50`.

3. `Prosjek(this IEnumerable<Ispit>)`: metoda proširenja koja vraća `double?`. Računa prosjek
   samo ocijenjenih ispita. Ako nema ocijenjenih ispita, vraća `null`.
   U ovom dijelu možeš koristiti LINQ (`Where`, `Select`, `ToList`).

Očekivani ispis:

```text
Matematika 1: položen (85)
Programiranje 1: pao (47)
Fizika: nije ocijenjen
Engleski: položen (63)
Polozeni:
 - Matematika 1 (85)
 - Engleski (63)
Prosjek: 65.00
```
