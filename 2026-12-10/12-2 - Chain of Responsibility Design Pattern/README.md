# 12-2 — Chain of Responsibility: lanac odgovornosti

## Analogija: zapovjedni lanac na brodu

Prijava problema ne ide odmah kapetanu. Tko nije nadležan, prosljeđuje je dalje,
a preuzima je prvi nadležni u nizu. Tek ako je stvar dovoljno ozbiljna, završi
kod kapetana.

**Chain of Responsibility prosljeđuje zahtjev kroz uređeni lanac obrađivača
dok ga jedan ne obradi.**

## Scenarij: Enterprise u krivoj galaksiji

Enterprise je nekako završio u svemiru Ratova zvijezda. Prijave stižu na most:

- „RED ALERT: Star Destroyer ahead, warp core offline” → kapetan Picard
- „Jawas stole a warp coil” → strojarnica (Geordi)
- „Intruder alert: a Wookiee is in the galley” → sigurnost (Worf)
- „Sensors detect a small moon. That's no moon...” → Data
- „Ewoks request shore leave” → prvi časnik (Riker, naravno)

Zatim se Geordi i Worf spuste na Endor u gostujuću misiju. Prijave i dalje
stižu, ali sada ih mora preuzeti tko je ostao na brodu: kvar warpa preuzima Data
(zna i inženjerstvo), a uljeza Riker.

## Isti problem u enterprise projektu

Odobravanje troškova: transakcije označene kao sumnjive prvo idu complianceu, iznos
do 1.000 € odobrava voditelj tima, do 10.000 € direktor, a sve iznad toga uprava.
Svako pravilo je zaseban obrađivač, a lanac se slaže u vrijeme izvođenja iz
konfiguracije i kalendara odsutnosti: kad je voditelj tima na godišnjem, nije u
lancu i zahtjev sam dolazi do direktora. Različiti klijenti (tenanti) mogu imati
različite lance, a nova regulatorna provjera samo se umetne na pravo mjesto.
ASP.NET Core middleware radi na isti način: svaki middleware obradi zahtjev ili
pozove `next`, a cjevovod se slaže u `Program.cs`.

## Problem — WithoutPattern

`BridgeComputer.Route()` je jedan veliki `if/else`: Picard, Geordi, Worf, Data,
Riker. Za punu posadu radi i svih 5 slučajeva prolazi.

Novi zahtjev: gostujuća misija. Brod zna tko je dolje (`AwayTeam`), ali su
imena časnika i redoslijed zakucani u `Route()`, pa prijave i dalje idu
Geordiju i Worfu na Endor. Oba testa gostujuće misije namjerno padaju.

Popravak bez uzorka znači dopisati `&& !AwayTeam.Contains(...)` uz svaki
časnika i ručno odrediti tko ga zamjenjuje. Ako je dolje i Data, i to treba
predvidjeti. Svaki novi časnik ili nova misija ponovno mijenja istu metodu.

## Rješenje — WithPattern

Svaki časnik je mali obrađivač koji vraća odgovor ili prosljeđuje prijavu
sljedećem. `Bridge.Assemble(...)` povezuje časnike koji su na brodu, i to u
vrijeme izvođenja:

```text
Puna posada:        Picard -> Geordi -> Worf -> Data -> Riker
Gostujuća misija:   Picard -> Data -> Riker
```

Nijedan obrađivač ne zna tko je na brodu ni tko ga zamjenjuje. Zamjena slijedi
sama iz redoslijeda: Data prihvaća i warp, ali u punoj posadi Geordi je prije
njega. Za gostujuću misiju samo složimo kraći lanac, bez izmjene ijedne klase.

Riker na kraju namjerno prihvaća sve preostale prijave.
Ako nitko ne prihvati prijavu i nema završnog obrađivača, slijedi iznimka,
a ne tiho odbacivanje (Tribbli se ne smiju neopaženo razmnožavati).

## Redoslijed demonstracije

1. Pokreni testove bez uzorka: puna posada radi, gostujuća misija ne.
2. Pitaj publiku kako bi popravili `Route()` ako su dolje Geordi i Worf, a
   kako ako su dolje Geordi i Data.
3. Pokaži male obrađivače i `Bridge.Assemble(...)`.
4. Pokreni iste testove s uzorkom: gostujuća misija je samo kraći lanac.
5. Test `First_matching_handler_wins` pokazuje zašto je redoslijed važan:
   „Intruder in the warp core” odgovara i Geordiju i Worfu.
6. Test `Report_nobody_aboard_accepts_is_not_silently_dropped`: Riker je na
   Risi, na brodu je samo Geordi, a Tribble ne preuzima nitko.

## Kada ga koristiti?

Za uređeno usmjeravanje zahtjeva ili eskalaciju, osobito kad se sastav ili
redoslijed obrađivača mijenja u vrijeme izvođenja (konfiguracija, tenant,
odsutnosti). Ovaj primjer staje na prvom podudaranju; drugi tipovi cjevovoda
mogu izvršiti više obrađivača.

Prepoznavanje ključnih riječi namjerno je jednostavno. Za nekoliko stabilnih
pravila koja se nikad ne mijenjaju obični `if` može biti jednostavniji od lanca.

## Pokretanje

Potreban je .NET 10. Naredbe pokreni iz ove mape.

```sh
dotnet test WithoutPattern   # očekivano: 5 prolazi, 2 padaju (gostujuća misija)
dotnet test WithPattern      # očekivano: svih 9 prolazi
```
