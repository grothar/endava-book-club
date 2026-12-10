# 11-3 — Adapter: povezivanje neusklađenih sučelja

## Analogija: C-3PO kao prevoditelj

R2-D2 govori samo u zvižducima, a Luke ih ne razumije. Ne mijenjamo ni R2-D2
ni Lukea, nego između njih stavimo C-3PO-a: „Tečno govorim više od šest milijuna
oblika komunikacije.” U Star Treku istu ulogu ima univerzalni prevoditelj.

**Adapter prevodi postojeći API u ugovor koji naša aplikacija očekuje.**

## Scenarij: R2-D2 se javlja Enterpriseu

Glavni zaslon na mostu Enterprisea prima poruke na frekvencijama Federacije.
Odjednom se javlja astromehanički droid iz daleke, daleke galaksije. Njegov API
vraća `"bweep-bwoop-whistle"`, a posada očekuje Federation Standard.

Netko je na brzinu naučio zaslon razumjeti R2-D2. Onda se javi klingonski
Bird-of-Prey: `"nuqneH"`. Klingonski komunikator ima svoj API (`Bellow()`),
a zaslon o njemu ne zna ništa.

## Isti problem u enterprise projektu

Domena koristi naše sučelje `IPaymentGateway` s iznosima u `decimal` eurima.
Novo tržište traži lokalnog pružatelja plaćanja čiji SDK vraća XML, iznose u
centima kao `long` i vlastite kodove grešaka, a stari bankovni SOAP servis ne
smijemo mijenjati. `LocalPspAdapter` prevodi njihov API u naš ugovor, pa
kontroleri i domena ostaju netaknuti, a zamjena dobavljača dira samo jednu klasu.
Bez adaptera tipovi i kodovi iz SDK-a procure u domenu, a sljedeći pružatelj
(novo tržište, novi SDK) znači nove grane u istom kodu.

## Problem — WithoutPattern

`Viewscreen` je izravno vezan na strane API-je: prima `object`, provjerava je li
to `AstromechDroid`, zove `Beep()` i u sebi drži R2-ov rječnik. Za R2-D2 radi i
sva 4 testa prolaze.

Novi zahtjev: klingonski poziv. Zaslon ne poznaje `KlingonCommunicator`, pa
Picard čita `[unknown signal]`. Oba klingonska testa namjerno padaju.

Popravak bez uzorka znači još jednu granu i još jedan rječnik u `Viewscreen`.
Glavni zaslon mosta, naš najvažniji UI, tako ovisi o API-ju svake vrste u
galaksiji i mijenja se svaki put kad se javi netko novi.

## Rješenje — WithPattern

- `AstromechDroid` predstavlja vanjski API koji ne možemo mijenjati.
- `IHailingFrequency` naš je ugovor: `Receive()`.
- `AstromechAdapter` omata droida i prevodi zvižduke pomoću rječnika.
  Nepoznati zvuk postaje `[untranslatable beeping]`, a ne tiha greška.
- `KlingonAdapter` je nova klasa za novu vrstu. `Viewscreen` se ne mijenja.
- `Viewscreen` poznaje samo naš ugovor.

```text
Viewscreen -> IHailingFrequency
                 ^           ^
  AstromechAdapter           KlingonAdapter
         |                          |
  AstromechDroid (R2-D2)     KlingonCommunicator
```

## Redoslijed demonstracije

1. Pokreni testove bez uzorka: R2-D2 radi, Klingonci ne.
2. Pokaži `switch` u `Viewscreen`: pitaj publiku kako izgleda nakon Borga,
   Romulanaca i Ewoka.
3. Pokaži da strani API-ji ostaju nepromijenjeni, a prijevod živi u adapterima.
4. Pokreni iste testove s uzorkom: Klingonci rade, a `Viewscreen` nije
   promijenjen.
5. Test Starfleet kanala pokazuje da zaslon može koristiti i drugu implementaciju
   (Picardov kanal ne treba prijevod), što olakšava i testiranje zaslona.

## Kada ga koristiti?

Za stare sustave, vanjske biblioteke i neusklađene API-je.
Prijevod na jednom mjestu uklanja potrebu da ga svaki pozivatelj ponavlja.
Za razliku od Decoratora, ovdje **prilagođavamo ugovor ili značenje podataka**.

Droid je lokalna simulacija: ne trebaju nam hardver, mreža ni podprostorna veza.
Rječnik je namjerno malen; C-3PO bi rekao da je to neoprostivo.

## Pokretanje

Potreban je .NET 10. Naredbe pokreni iz ove mape.

```sh
dotnet test WithoutPattern   # očekivano: 4 prolaze, 2 padaju (Klingonci)
dotnet test WithPattern      # očekivano: svih 7 prolazi
```
