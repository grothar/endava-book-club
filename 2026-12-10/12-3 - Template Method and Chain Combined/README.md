# 12-3 — Template Method i Chain of Responsibility zajedno

## Analogija: brodsko računalo s više pogona

Brodsko računalo svaku glasovnu naredbu prvo provjeri, uredi, pokuša izvršiti i
po potrebi proslijedi sljedećem sustavu. Sustavi razumiju različite naredbe,
ali slijede isti postupak.

**Template Method ujednačava rad svakog obrađivača.
Chain of Responsibility povezuje obrađivače u lanac.**

## Scenarij: hibridni brod s warp pogonom i hiperpogonom

Inženjeri su na isti brod ugradili Starfleetov warp pogon i hiperpogon s
Millennium Falcona. Picard viče `" ENGAGE "`, a Han `" PUNCH IT "`. Obojica
govore glasno, s razmacima i velikim slovima, i obojica očekuju da brod posluša.

## Isti problem u enterprise projektu

Servis prima poruke iz reda (npr. Azure Service Bus ili partnerske webhookove):
nova narudžba, povrat, promjena adrese i desetak drugih vrsta. Bazna klasa
obrađivača svakoj poruci provjeri shemu, postavi correlation ID i zapiše log, a
lanac pronađe obrađivača za tu vrstu poruke. Nepoznata poruka završi u
dead-letter redu, umjesto da tiho nestane ili da neki obrađivač preskoči provjeru.

## Problem — WithoutPattern

Warp obrađivač provjerava unos i normalizira ga, ali prosljeđuje izvorni tekst.
Obrađivač hiperpogona zaboravlja normalizaciju.

Zato `" ENGAGE "` radi, a `" PUNCH IT "` baca iznimku. Drugi test namjerno pada.
Svaki obrađivač održava vlastitu kopiju zajedničkog postupka.

## Rješenje — WithPattern

Zajednička, nevirtualna metoda `VoiceCommandHandler.Handle()`:

1. Odbija prazan unos.
2. Uklanja rubne razmake i pretvara slova u mala.
3. Poziva `TryExecute()` izvedene klase.
4. Ako nema odgovora, prosljeđuje naredbu sljedećem obrađivaču.
5. Ako nitko ne prihvati naredbu, jasno prijavljuje nepodržanu naredbu.

```text
WarpHandler -> HyperdriveHandler
    zajednički Handle() određuje postupak
    svaki obrađivač daje samo svoj TryExecute()
```

## Redoslijed demonstracije

1. Pokreni oba slučaja s razmacima i velikim slovima.
2. Pokaži razliku između dviju kopija postupka.
3. Pokaži zajednički `Handle()` i male implementacije `TryExecute()`.
4. Test samostalnog hiperpogona potvrđuje da postupak radi i izvan lanca.
5. Pokreni testove prazne i nepoznate naredbe: `"do a barrel roll"` pripada
   nekoj trećoj franšizi.

## Kada ih kombinirati?

Kada više obrađivača treba isti postupak, a različitu logiku prepoznavanja.
Kombiniranje uzoraka treba ukloniti ponavljanje, ne samo dodati klase.
Za dvije trajno zadane naredbe jednostavan `switch` može biti dovoljan.

## Pokretanje

Potreban je .NET 10. Naredbe pokreni iz ove mape.

```sh
dotnet test WithoutPattern   # očekivano: ENGAGE prolazi, PUNCH IT pada
dotnet test WithPattern      # očekivano: svih 5 prolazi
```
