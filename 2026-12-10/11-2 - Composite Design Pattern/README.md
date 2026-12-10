# 11-2 — Composite: pojedinačni element i grupa na isti način

## Analogija: admiral pita „Kolika nam je vatrena moć?”

Admiral ne broji svaki brod osobno. Pita zapovjednike flota, oni pitaju
zapovjednike eskadrila, a oni svoje pilote. Svatko odgovara na isto pitanje:
„Kolika je tvoja vatrena moć?” Pojedinačni X-wing odgovara za sebe, a flota
zbraja odgovore svojih članova.

**Composite omogućuje da jednako koristimo pojedinačni element i grupu elemenata.**

## Scenarij: savezna armada Pobunjenika i Federacije

Pobunjenici i Federacija udružili su snage. Eskadrila X-winga leti uz
Starfleetovu flotu u kojoj je USS Enterprise, a negdje u svemu tome skriva se
i Millennium Falcon.

## Isti problem u enterprise projektu

U web trgovini ili ERP-u stavka narudžbe može biti proizvod, paket (npr. „uredski
komplet” = laptop + paket periferije) ili paket paketa. Cijenu, porez i težinu za
dostavu košarica, faktura i skladište traže jednim pozivom na korijen, bez
`if (item is Bundle)` provjera razasutih po kodu. Ista struktura pojavljuje se
kod troškova organizacije (odjel = zbroj timova) i dozvola u grupama korisnika.

## Problem — WithoutPattern

`Fleet` odvojeno sprema brodove i podflote. Izračun vatrene moći zbraja samo
brodove, pa zaboravlja Starfleetovu podflotu.

Jednostavna eskadrila prolazi. Savezna armada vraća 10 umjesto 30 i test pada:
Enterprise je nestao iz izračuna. Svaka nova vrsta jedinice (npr. Death Star s
hangarom) tražila bi još posebnih provjera.

## Rješenje — WithPattern

- `IFleetUnit.TotalFirepower()` zajednička je operacija.
- `Starship` je list stabla: vraća vlastitu vatrenu moć.
- `Fleet` je grupa: traži vatrenu moć od svakog člana i zbraja rezultate.
- Član može biti nova flota. Pozivatelj ne mora provjeravati tip objekta.

```text
Savezna armada (30)
  +-- X-wing (10)
  +-- Starfleet flota (20)
        +-- USS Enterprise (20)
```

## Redoslijed demonstracije

1. Pokaži da jednostavna eskadrila radi i bez uzorka.
2. Pokreni test savezne armade i pokaži nestalih 20 (Enterprise).
3. Pokaži zajedničko sučelje i rekurzivni poziv `TotalFirepower()`.
4. Pokreni test dubokog stabla: Falcon skriven tri razine duboko, uz jednu
   praznu flotu, daje isti rezultat kao sam Falcon. Pozivatelj i dalje radi
   samo jedan poziv.

Prazna flota ima vatrenu moć nula.

## Kada ga koristiti?

Za izbornike, mape, stabla korisničkog sučelja i pakete proizvoda.
Grupa i pojedinačni element trebaju imati smislenu zajedničku operaciju.
Nije svakoj kolekciji potreban Composite.

Primjer pretpostavlja stablo bez ciklusa: flota ne može sadržavati samu sebe
(osim u epizodama s vremenskim petljama).

## Pokretanje

Potreban je .NET 10. Naredbe pokreni iz ove mape.

```sh
dotnet test WithoutPattern   # očekivano: 1 prolazi, 1 pada
dotnet test WithPattern      # očekivano: sva 3 prolaze
```
