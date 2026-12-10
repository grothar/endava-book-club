# 11-1 — Decorator: dodavanje ponašanja omatanjem

## Analogija: beskar oklop preko Mandalorijanca

Din Djarin ispod oklopa ostaje isti čovjek. Oklop mu dodaje zaštitu, a preko
njega može dodati još i jetpack. Svaki sloj nešto dodaje, a „sučelje” prema
svijetu ostaje isto: i dalje je to Mandalorijanac.

**Decorator dodaje ponašanje oko postojećeg objekta, uz isto sučelje.**

## Scenarij: Picardova narudžba iz replikatora

Picard naručuje `Tea, Earl Grey, hot.` Osnovna narudžba je Earl Grey čaj, a
„hot” je dodatak. Luke bi možda htio blue milk s Tatooinea, a netko treći
„shaken”. Svaki dodatak prirodno opisuje napitak i može se slagati s ostalima.

## Isti problem u enterprise projektu

U sustavu rezervacija `IPricingService` računa cijenu i koriste ga web, mobilna
aplikacija i partnerski API. Revizija traži zapis svakog izračuna, izračun je
skup pa treba predmemorija, a operativa želi metrike trajanja, ali ne svugdje
isto: partnerski API treba sve troje, interni alat samo zapis. Svaku brigu
implementiramo kao zaseban omotač i kombinaciju složimo u DI registraciji
(npr. Scrutorov `Decorate<>()`), a `PricingService` ostaje čista poslovna logika.

## Problem — WithoutPattern

Svaka dodatna opcija izvedena je nasljeđivanjem: `HotTea` i `TeaWithBlueMilk`
nasljeđuju `EarlGrey`. Svaka zasebno radi i njihovi testovi prolaze.

Novi zahtjev: narudžba mora biti vruća **i** sadržavati blue milk. Klasa ima
samo jednu baznu klasu, pa biramo jednu opciju **ili** drugu. Test namjerno
pada. Rješenje nasljeđivanjem bila bi nova klasa `HotTeaWithBlueMilk`, a uz
svaku novu opciju broj kombinacija raste (2 opcije = 3 podklase, 3 opcije = 7
podklasa...).

## Rješenje — WithPattern

- `IReplicator` zajednički je ugovor osnovne narudžbe i omotača.
- `EarlGrey` i dalje samo vraća `Tea, Earl Grey`.
- `Hot` dodaje `, hot`, a `WithMilk` dodaje `, with blue milk`.
- `Shaken` je treća, neovisna opcija: dodaje se bez ijedne nove klase za
  kombinacije.
- Omotači primaju bilo koji `IReplicator`, pa ih slažemo jedan preko drugoga
  u vrijeme izvođenja. Svaka opcija je jedna klasa.

```text
Pozivatelj -> WithMilk -> Hot -> EarlGrey
                  |        |         |
                  |        |         +-> "Tea, Earl Grey"
                  |        +-> ", hot"
                  +-> ", with blue milk"
```

## Redoslijed demonstracije

1. Pokreni testove bez uzorka: svaka opcija radi sama za sebe, ali
   `Hot_tea_with_blue_milk` pada.
2. Pitaj publiku: koliko podklasa treba za tri opcije i sve kombinacije?
3. Pokaži kako omotač prima `inner` i implementira isto sučelje.
4. Pokreni iste testove s uzorkom: vrući čaj s blue milkom dobivamo jednim
   slaganjem omotača, bez `HotTeaWithBlueMilk` klase.
5. Dodaj `Shaken` kao treću opciju: i dalje samo slažemo omotače, bez sedam
   podklasa za sve kombinacije.

## Kada ga koristiti?

Za opcionalno zapisivanje, mjerenje trajanja ili predmemoriranje oko servisa.
Za razliku od Adaptera, Decorator zadržava **isto sučelje**.
Previše slojeva može otežati praćenje izvršavanja (kao i previše oklopa).

Crveni test ne tvrdi da je kombinacija bez Decoratora nemoguća, nego da je
nasljeđivanjem treba unaprijed napisati kao novu klasu. Ovo je isti oblik kao
poznati primjer Starbuzz Coffee iz knjige *Head First Design Patterns*, samo s
Picardovim replikatorom.

## Pokretanje

Potreban je .NET 10. Naredbe pokreni iz ove mape.

```sh
dotnet test WithoutPattern   # očekivano: 3 prolaze, 1 pada
dotnet test WithPattern      # očekivano: svih 5 prolazi
```
