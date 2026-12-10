# 15 — Kviz, zaključak i pitanja (~10 min)

## Kviz: koji uzorak? (~5 min)

Pročitaj scenarij, pusti publiku da vikne odgovor, pa otkrij rješenje.
Prva tri su laka za zagrijavanje, zadnja tri imaju zamku. Ako je vremena malo,
uzmi 1, 3, 5 i 6.

### 1. Novi pružatelj SMS-a

Prelazimo s Twilija na lokalnog operatera. Njihov SDK prima broj kao `long`,
poruku kao `byte[]` u UTF-16 i vraća numerički kod greške. Naš kod koristi
`ISmsSender.SendAsync(string phone, string text)`.

<details><summary>Odgovor</summary>

**Adapter.** `LocalOperatorSmsAdapter : ISmsSender` prevodi tipove i kodove
grešaka. Ostatak sustava ne zna da se pružatelj promijenio. (C-3PO, 6 milijuna
oblika komunikacije.)

</details>

### 2. Košarica s paketima

Webshop prodaje proizvode i pakete („Starter kit” = tipkovnica + miš + podloga),
a paket može sadržavati drugi paket. Košarica treba ukupnu cijenu.

<details><summary>Odgovor</summary>

**Composite.** `Product` i `Bundle` dijele `IPriced.Price()`, a `Bundle`
zbraja svoju djecu. Košarica ne zna koliko je stablo duboko. (Falcon skriven
tri flote duboko.)

</details>

### 3. Mjerenje trajanja vanjskih poziva

Želimo mjeriti i logirati trajanje svakog poziva prema `IInventoryClient`, ali
samo u produkciji i bez mijenjanja klase koja zove skladište.

<details><summary>Odgovor</summary>

**Decorator.** `TimedInventoryClient : IInventoryClient` omata pravog klijenta,
a u DI ga registriramo samo u produkciji (npr. Scrutor `Decorate<>`).

</details>

### 4. Uvoz datoteka partnera

Partneri šalju narudžbe kao CSV, XML i JSON. Svaki uvoz mora otvoriti
datoteku, parsirati retke, validirati, spremiti i poslati izvještaj. Samo je
parsiranje različito.

<details><summary>Odgovor</summary>

**Template Method.** `PartnerImport.Run()` je fiksni kostur, a podklase
nadjačaju samo `ParseRows()`.

Zamka: netko će reći Strategy. I to je ispravno! Ako parser želite ubaciti
kroz DI umjesto nasljeđivanja, to je Strategy (kompozicija). Template Method je
jednostavniji kad je kostur stabilan i varijacija je mala.

</details>

### 5. Obrada povrata novca

Povrat do 50 € odobrava sustav automatski, do 500 € agent podrške, iznad toga
voditelj. Neki klijenti imaju VIP pravilo, a u prosincu se dodaje provjera
prijevara prije svih ostalih.

<details><summary>Odgovor</summary>

**Chain of Responsibility.** Svako pravilo je obrađivač, a lanac se slaže po
klijentu i sezoni. Prosinačka provjera samo se doda na početak. (Gostujuća
misija na Endoru: lanac se slaže iz onih koji su na brodu.)

Zamka: da su pravila samo „do 50, do 500, iznad”, bez VIP-a i sezone, običan
`if/else` bio bi bolji izbor.

</details>

### 6. Registracija korisnika

Endpoint za registraciju poziva provjeru e-maila, kreiranje korisnika,
dodjelu uloge, slanje e-maila dobrodošlice i audit log. Isti postupak trebaju
web, mobilna aplikacija i admin uvoz. Zauzet e-mail je čest i očekivan slučaj.

<details><summary>Odgovor</summary>

**Dva uzorka: Facade + Operation Result.**

- `RegistrationFacade.Register()` skriva redoslijed pet koraka i dijele ga sva
  tri ulaza („Engage!” i „Punch it!” kroz isti postupak).
- Zauzet e-mail vraća `Result.Fail(EmailTaken)` i postaje 409, a ne iznimka.
  Pad SMTP servera i dalje je iznimka.

Poanta za publiku: u stvarnim sustavima uzorci dolaze u kombinacijama, kao u
primjeru 12-3.

</details>

## Zaključak (~2 min)

Tri poruke koje publika treba odnijeti:

1. **Uzorak je odgovor na promjenu.** Svaki crveni test danas bio je novi
   zahtjev: novi omotač, nova vrsta, nova misija, novi brod. Ako se kod nikad
   ne mijenja, uzorak vam ne treba.
2. **Dodaj novu klasu umjesto da mijenjaš postojeću.** Zajednička nit svih
   primjera: `KlingonAdapter`, novi dekorator, novi časnik u lancu. To je
   Open/Closed princip u praksi.
3. **Imena su alat za tim.** „Ovo je adapter za PSP” u code reviewu kaže više od
   odlomka teksta.

Tablica za jedan slajd:

| Bol | Uzorak |
|---|---|
| Treba dodati ponašanje, u raznim kombinacijama | Decorator |
| Jedan i mnogo trebaju se tretirati isto | Composite |
| Tuđi API ne odgovara našem sučelju | Adapter |
| Klijenti moraju pamtiti složeni postupak | Facade |
| Isti algoritam, različit jedan korak | Template Method |
| Tko obrađuje zahtjev ovisi o pravilima koja se mijenjaju | Chain of Responsibility |
| Očekivani neuspjeh se baca kao iznimka | Operation Result |

- Završna rečenica: „Uzorke ne učimo da bismo ih svugdje koristili, nego da ih
  prepoznamo kad nas kod sam zamoli za njih. Live long and prosper, and may the
  Force be with you.”

## Pripremljeni odgovori za pitanja (~3 min ili po potrebi)

**„Nije li ovo overengineering?”**
Može biti. Pravilo palca iz uvoda: prvi put napiši jednostavno, drugi put
primijeti, treći put refaktoriraj. Svaki `WithoutPattern` danas bio je dobar
kod dok se zahtjev nije promijenio.

**„Zašto Decorator, a ne nasljeđivanje?”**
Nasljeđivanje se ne kombinira: za 3 ponašanja treba do 7 podklasa (primjer
11-1). Dekoratori se slažu u bilo kojem redoslijedu i u vrijeme izvođenja.

**„Koja je razlika između Adaptera i Facade?”**
Adapter mijenja *oblik* jednog sučelja da odgovara očekivanom. Facade
*pojednostavljuje* više sučelja u jedno novo. Adapter = prevoditelj, Facade =
recepcija.

**„Chain of Responsibility ili Strategy?”**
Strategy unaprijed bira jednu implementaciju. Chain pita obrađivače redom dok
se netko ne javi, pa pozivatelj ne mora znati tko će obraditi zahtjev.

**„Zar Operation Result ne znači da svugdje moramo provjeravati `if (result.Succeeded)`?”**
Da, i to je namjerno: kompajler i potpis metode tjeraju vas da obradite
očekivani neuspjeh. Iznimke ostaju za stvarno neočekivano (baza, mreža).

**„Koristite li MediatR / Scrutor / Polly?”**
To su biblioteke koje implementiraju ove uzorke (pipeline behaviori su lanac,
`Decorate<>` je dekorator, resilience handleri su dekoratori oko `HttpClient`).
Korisne su, ali razumijevanje uzorka je važnije od biblioteke. Napomena: novije
verzije MediatR-a imaju komercijalnu licencu, pa provjerite uvjete prije uvođenja.

**„Gdje mogu naučiti više?”**
Knjiga s predavanja (*Architecting ASP.NET Core Applications, 3rd Edition*),
originalna GoF knjiga i [refactoring.guru](https://refactoring.guru/design-patterns)
za vizualna objašnjenja. Svi primjeri s danas su u ovoj mapi i pokreću se s
`dotnet test`.
