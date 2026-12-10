# 00 — Uvod (~5 min)

Natuknice za otvaranje predavanja. Ne treba ih čitati doslovno; rečenice pod
„Reci” samo su prijedlog.

## 1. Otvaranje (1 min)

- Reci: „Danas ćemo vidjeti kako Enterprise i Millennium Falcon rješavaju iste
  probleme koje mi rješavamo u checkoutu, izvještajima i plaćanjima.”
- Poveznica s knjigom: *Architecting ASP.NET Core Applications, 3rd Edition*,
  poglavlja 11 (strukturalni uzorci) i 12 (uzorci ponašanja), plus jedan bonus
  iz poglavlja 13.
- Pitanje publici za zagrijavanje: „Tko je već koristio neki uzorak, a da toga
  nije bio svjestan?” Odgovor je skoro uvijek „svi”: svaki middleware u
  ASP.NET Coreu je lanac odgovornosti (vidi `14 - Uzorci u ASP.NET Core.md`).

## 2. Što je uzorak dizajna? (1–2 min)

- **Imenovano rješenje za problem koji se stalno ponavlja.** Nije biblioteka,
  nije gotov kod, nego oblik rješenja.
- Najveća vrijednost je **zajednički rječnik**. „Omotaj ga dekoratorom” u code
  reviewu zamjenjuje pet minuta objašnjavanja.
- Gang of Four (1994.): 23 uzorka u tri skupine.

| Skupina | Pitanje na koje odgovara | Danas |
|---|---|---|
| Kreacijski | Kako nastaju objekti? | — (DI to danas većinom rješava) |
| Strukturalni | Kako se objekti slažu u veće cjeline? | Decorator, Composite, Adapter, Facade |
| Ponašanja | Kako objekti surađuju i dijele odgovornost? | Template Method, Chain of Responsibility |

- Bonus: Operation Result nije GoF uzorak, ali je jako čest u modernim API-jima.

## 3. Kako ćemo gledati primjere (1 min)

Svaki primjer ima isti oblik, pa publika brzo uhvati ritam:

1. **Analogija** iz Star Warsa ili Star Treka (zašto bi itko pamtio „Adapter”
   kad može pamtiti C-3PO-a).
2. **Isti problem u enterprise projektu**, dvije-tri rečenice.
3. **`WithoutPattern`**: kod koji radi, dok ne stigne novi zahtjev. Jedan test
   je namjerno **crven** i komentar `// RED:` objašnjava zašto.
4. **`WithPattern`**: isti testovi, sve **zeleno**, i postojeći kod nije
   (bitno) mijenjan.

- Reci: „Crveni test nije bug u demu. On je trenutak kad shvatimo da dizajn
  više ne drži.”
- Naglasi: svaki `WithoutPattern` je **razuman kod** koji bi netko od nas
  napisao. Nitko nije glup; zahtjevi su se promijenili.

## 4. Upozorenje prije početka (30 s)

- Uzorci nisu cilj. Cilj je kod koji se lako mijenja.
- Reci: „Ako imate jedan `if` koji se nikad ne mijenja, ne trebate lanac
  odgovornosti. Yoda bi rekao: uzorak koristiti ne moraš.”
- Pravilo palca: uzorak uvedi kad **drugi ili treći put** osjetiš istu bol,
  ne unaprijed „za svaki slučaj”.

## 5. Plan predavanja (30 s)

| Dio | Trajanje |
|---|---|
| Uvod | ~5 min |
| 11-1 do 11-4: Decorator, Composite, Adapter, Facade | ~30 min |
| 12-1 do 12-3: Template Method, Chain, kombinacija | ~25 min |
| 13-1: Operation Result | ~8 min |
| Live coding (jedan novi zahtjev od publike) | ~10–15 min |
| Uzorci koje već koristite u ASP.NET Coreu | ~5–10 min |
| Kviz, zaključak i pitanja | ~10 min |

Prijelaz na prvi primjer: „Krenimo s Picardovom narudžbom: Tea, Earl Grey,
hot — i pogledajmo što se dogodi kad netko zatraži još i blue milk.”
