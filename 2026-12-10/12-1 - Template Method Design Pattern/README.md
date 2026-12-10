# 12-1 — Template Method: isti postupak, različiti koraci

## Analogija: službeni dnevnik, osobni stil

Svaki zapis u dnevnik prolazi isti postupak: provjeri da nije prazan, ukloni
višak razmaka i spremi ga. Picard i Yoda pišu potpuno različito, ali novi autor
ne bi smio značiti da netko zaboravi osnovne korake.

**Template Method u baznoj klasi definira postupak, a izvedenim klasama
prepušta pojedine korake.**

## Scenarij: Captain's Log i Jedi Holocron

Picard diktira dnevnik zapovjednika: `Captain's log: Tea, Earl Grey, hot.`
Yoda sprema mudrosti u Holocron, na svoj način: `Holocron: Do or do not. Hmmm.`
Yoda usput iz svakog zapisa izbacuje riječ „try”, jer „pokušaja nema”.

## Isti problem u enterprise projektu

Izvoz izvještaja u CSV, Excel i PDF uvijek ide istim slijedom: provjeri prava,
dohvati podatke, oblikuj datoteku, spremi je u blob storage i zapiši audit.
Bazna klasa `ReportExporter` drži taj slijed, a svaki format implementira samo
oblikovanje, pa novi JSON izvoz za partnere ne može preskočiti provjeru prava ni
audit. ASP.NET Core ima isti uzorak u `BackgroundService`: okvir upravlja
životnim ciklusom, a mi pišemo samo `ExecuteAsync()`.

## Problem — WithoutPattern

Oba dnevnika trebaju provjeriti zapis, ukloniti rubne razmake i oblikovati izlaz.
`PicardLog` radi sve, ali `YodaHolocron` zaboravlja ukloniti razmake.

Yodin test pada jer dobivamo `Holocron:  Do or do not . Hmmm.` umjesto
`Holocron: Do or do not. Hmmm.` Kopirane verzije zajedničkog postupka počele su
se razlikovati.

## Rješenje — WithPattern

`LogWriter.Write()` provodi provjeru i uklanja razmake. Metoda nije virtualna,
pa izvedene klase ne mijenjaju taj postupak. Poziva njihov zaštićeni apstraktni
korak `Format()`:

```text
Write(entry): provjera -> uklanjanje razmaka -> Format(entry)
                                                    ^
                                        PicardLog ili YodaHolocron
```

Izvedene klase znaju samo oblikovati svoj zapis.

## Redoslijed demonstracije

1. Pokreni oba testa sa zapisom okruženim razmacima.
2. Pokaži zaboravljeni korak u Yodinoj verziji.
3. Pokaži zajednički `Write()` i različite implementacije `Format()`.
4. Pokreni test zajedničke validacije: ni Picard ni Yoda ne spremaju prazan zapis.
5. Pokaži da izbacivanje riječi „try” ostaje Yodina posebnost
   (`Luke will try` postaje `Luke will do`).

## Kada ga koristiti?

Kada srodni algoritmi dijele stabilan slijed, ali se razlikuju u nekoliko koraka.
Cijena je vezanost izvedenih klasa uz baznu klasu i nasljeđivanje.

Strategy obično mijenja cijelo ponašanje kompozicijom; Template Method mijenja
korake nasljeđivanjem. Ovo je primjer oblikovanja teksta, ne stvarni zvjezdani
kalendar: zvjezdani datumi namjerno su izostavljeni.

## Pokretanje

Potreban je .NET 10. Naredbe pokreni iz ove mape.

```sh
dotnet test WithoutPattern   # očekivano: Picard prolazi, Yoda pada
dotnet test WithPattern      # očekivano: sva 4 prolaze
```
