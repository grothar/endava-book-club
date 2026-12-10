# 13-1 — Operation Result: očekivani neuspjeh kao podatak

## Analogija: Han Solo na šanku kantine u Mos Eisleyju

Tražiš prijevoz. Han kaže „Dogovoreno!” ili „Brod je pun. Nisam ja kriv!”
Pun brod običan je odgovor, a ne kvar hiperpogona.

**Operation Result izričito vraća uspjeh ili očekivani neuspjeh kao podatak.**

## Scenarij: Kirk i Spock traže prijevoz s Tatooinea

Transporter je zakazao i Kirk i Spock zaglavili su na Tatooineu. U kantini
preko terminala rezerviraju mjesta na Millennium Falconu. Ponekad mjesta ima,
a ponekad je brod već pun Wookieeja.

## Isti problem u enterprise projektu

U sustavu rezervacija „termin je zauzet”, „kupon je istekao” i „nedovoljno
sredstava” su očekivani poslovni ishodi, a ne kvarovi. Servis vraća rezultat s
kodom greške, a API ga prevodi u `409 Conflict` ili `422` s porukom za korisnika.
Pad baze ostaje iznimka koja vodi na `500` i alarm, pa iznimka u logovima znači
stvaran problem, a ne običnu odbijenu rezervaciju.

## Problem — WithoutPattern

`FalconPassage.Book()` vraća potvrdu ako mjesta postoje, ali baca iznimku ako ih
nema. `CantinaTerminal` ne zna za taj nepisani ugovor o neuspjehu.

Test rezervacije za Kirka i Spocka prolazi. Test poruke za pun brod pada zbog
neobrađene iznimke. Mogli bismo je hvatati, ali svaki pozivatelj mora pamtiti
taj dogovor.

## Rješenje — WithPattern

`Book()` vraća `BookingResult`:

- `Succeeded`: je li rezervacija uspjela?
- `Confirmation`: potvrda uspješne rezervacije.
- `Error`: tipizirani kod poslovne greške.

Privatni konstruktor i imenovane tvorničke metode (`Success`, `ShipIsFull`)
sprečavaju stvaranje rezultata koji istodobno sadrži uspjeh i grešku. Terminal
provjerava ishod i prevodi kod greške u razumljivu poruku.

```text
Book -> uspjeh + potvrda -> prikaži potvrdu
     -> neuspjeh + kod   -> "The Falcon is full. It's not my fault!"
```

## Redoslijed demonstracije

1. Pokreni iste slučajeve uspješne rezervacije i punog broda.
2. Pokaži eksplicitan povratni tip i provjeru ishoda na terminalu.
3. Testovi strukture rezultata potvrđuju da uspjeh ima potvrdu, a neuspjeh kod greške.
4. Test stanja potvrđuje da neuspješna rezervacija ne troši mjesta.
5. Test nevaljanog argumenta pokazuje da iznimke i dalje imaju svoje mjesto.

## Važna razlika

- Očekivani poslovni ishod: nema mjesta → vrati neuspješan rezultat.
- Pogrešna uporaba metode: traži se nula mjesta → baci iznimku za argument.
- Neočekivani infrastrukturni kvar (hiperpogon stvarno ne radi) ne smije se
  prikriti kao uspjeh ili kao obična poruka „brod je pun”.

Rezultat čini ishode vidljivima, ali dodaje grananje i pozivatelj ga i dalje
može zanemariti. Ovaj mali tip služi samo rezervaciji; nije opći okvir za rezultate.
Primjer radi u memoriji, u jednoj dretvi, i nije stvarni sustav istodobnih
rezervacija. Spock bi rekao: „Logično.”

## Pokretanje

Potreban je .NET 10. Naredbe pokreni iz ove mape.

```sh
dotnet test WithoutPattern   # očekivano: rezervacija prolazi, pun brod pada
dotnet test WithPattern      # očekivano: svih 6 prolazi
```
