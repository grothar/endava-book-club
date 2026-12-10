# 11-4 — Facade: jednostavan ulaz u složeniji sustav

## Analogija: „Engage!” i „Punch it, Chewie!”

Picard ne kaže „podigni štitove, izračunaj kurs, pokreni warp pogon”.
Kaže samo „Engage!” i posada koordinira sve potrebne sustave.
Han Solo želi isto: jednu naredbu i skok u hipersvemir.

**Facade nudi jednostavan ulaz koji koordinira više operacija podsustava.**

## Scenarij: dva broda, jedan postupak skoka

Skok bržim od svjetlosti mora podići štitove, izračunati kurs i tek onda skočiti,
tim redoslijedom. Han je to jednom objasnio Lukeu: „Putovanje kroz hipersvemir
nije kao zaprašivanje usjeva, mali. Bez preciznih izračuna mogli bismo proletjeti
ravno kroz zvijezdu.”

## Isti problem u enterprise projektu

Narudžba mora rezervirati zalihu, naplatiti karticu, kreirati otpremnicu i poslati
potvrdu, tim redoslijedom. Web kontroler, mobilni API i noćni batch za B2B
narudžbe pozivaju isti `CheckoutFacade.PlaceOrder()`. Inače svaki od njih ponavlja
postupak, a jedan ga jednom pogriješi, npr. naplati karticu prije provjere zalihe.

## Problem — WithoutPattern

`EnterpriseBridge.Engage()` pamti sva tri koraka. Kod za `FalconCockpit.PunchIt()`
kopiran je iz Enterpriseova postupka, ali pritom je slučajno izostavljen izračun
kursa.

Test Falcona pada jer zabilježeni slijed poziva nije potpun: zvijezda je blizu.
Nije Han namjerno riskirao; kopija postupka je nepotpuna. Svaki kokpit mora sam
poznavati cijeli postupak, pa je takav propust samo pitanje vremena.

## Rješenje — WithPattern

`FasterThanLightFacade.Jump()` na jednom mjestu provodi postupak.
Most Enterprisea i kokpit Falcona samo mu prosljeđuju naredbu, svaki svojom
omiljenom frazom.

```text
Enterprise ("Engage!") ------+
                             +-> FasterThanLightFacade -> Shields -> Navigation -> Engines
Falcon ("Punch it, Chewie!") +
```

## Redoslijed demonstracije

1. Pokaži implementaciju Enterprisea i Falcona bez uzorka.
2. Pokreni testove: Falconu nedostaje `plot course`.
3. Pokaži tri koraka unutar fasade.
4. Ponovno pokreni oba slučaja i provjeri točan slijed:
   `raise shields`, `plot course`, `jump`.

## Kada ga koristiti?

Kada više pozivatelja treba jednostavniji pristup zajedničkom postupku.
Za razliku od Adaptera, glavni je cilj **pojednostavniti koordinaciju**,
a ne prevesti neusklađeno sučelje.

Fasada sama ne osigurava transakciju. Stvarni skok treba oporavak od greške
(npr. kad hiperpogon ponovno zakaže) i zaštitu od dvostrukog izvršavanja;
to ovdje namjerno izostavljamo. Podsustavi samo bilježe lokalne događaje.

## Pokretanje

Potreban je .NET 10. Naredbe pokreni iz ove mape.

```sh
dotnet test WithoutPattern   # očekivano: Enterprise prolazi, Falcon pada
dotnet test WithPattern      # očekivano: oba prolaze
```
