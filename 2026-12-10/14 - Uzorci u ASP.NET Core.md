# 14 — Uzorci koje već koristite u ASP.NET Coreu (~5–10 min)

Cilj: publika izlazi s osjećajem „ovo nije teorija, ovo radim svaki dan”.
Za svaki uzorak pokaži jedan isječak i postavi jedno pitanje. Ako je vremena
malo, pokaži samo middleware, `DelegatingHandler` i `BackgroundService`.

- Reci: „Framework je pun uzoraka. Danas smo ih samo nazvali pravim imenom.”

## Chain of Responsibility: middleware

Svaki middleware obradi zahtjev ili pozove `next`. Redoslijed u `Program.cs`
je redoslijed lanca, baš kao `Bridge.Assemble(...)` u primjeru 12-2.

```csharp
app.UseExceptionHandler("/error");
app.UseAuthentication();
app.UseAuthorization();

app.Use(async (context, next) =>
{
    if (context.Request.Headers.ContainsKey("X-Sith-Lord"))
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return;                      // prekida lanac, kao Picard kod crvene uzbune
    }
    await next(context);             // inače prosljeđuje sljedećem
});
```

- Pitanje publici: „Što se dogodi ako `UseAuthorization()` stavite prije
  `UseAuthentication()`?” (Autorizacija ne zna tko je korisnik. Redoslijed u
  lancu je bitan, isto kao test `First_matching_handler_wins`.)
- Isti oblik: **endpoint filteri** u Minimal API-ju (`IEndpointFilter` dobiva
  `next`) i MVC filteri.

## Decorator: `DelegatingHandler` i Scrutor

`HttpClient` poruke prolaze kroz omotače. Svaki dodaje ponašanje i zove
unutarnji handler, kao `Hot` i `WithMilk` oko `EarlGrey` narudžbe u primjeru 11-1.

```csharp
public class CorrelationIdHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken ct)
    {
        request.Headers.Add("X-Correlation-Id", Guid.NewGuid().ToString());
        return base.SendAsync(request, ct);   // zove unutarnji handler
    }
}

builder.Services.AddTransient<CorrelationIdHandler>();
builder.Services.AddHttpClient<IPaymentGateway, LocalPspAdapter>()
    .AddHttpMessageHandler<CorrelationIdHandler>()
    .AddStandardResilienceHandler();          // retry, timeout, circuit breaker
```

- Napomena: `DelegatingHandler` je istodobno i lanac (može prekinuti i vratiti
  odgovor iz cachea) i dekorator (isto sučelje, omata unutarnji handler).
  Granica između uzoraka nije uvijek oštra, i to je u redu.
- DI dekoracija s bibliotekom Scrutor, točno enterprise scenarij iz 11-1:

```csharp
builder.Services.AddScoped<IPricingService, PricingService>();
builder.Services.Decorate<IPricingService, CachedPricingService>();
builder.Services.Decorate<IPricingService, LoggedPricingService>();
// Logged -> Cached -> PricingService, a nijedna klasa ne zna za ostale.
```

- I .NET sam: `new GZipStream(new BufferedStream(fileStream), ...)` su
  dekoratori oko `Stream`.

## Template Method: `BackgroundService`

`StartAsync` i `StopAsync` su fiksni kostur (pokretanje, otkazivanje, gašenje),
a vi pišete samo `ExecuteAsync`. Isto kao `CaptainsLog` u primjeru 12-1.

```csharp
public class OutboxPublisher(IOutbox outbox) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await outbox.PublishPendingAsync(stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
```

- Isti oblik: `AuthenticationHandler<TOptions>` (vi pišete
  `HandleAuthenticateAsync`, framework radi ostalo) i `ValidationAttribute`
  (vi pišete `IsValid`).
- Pitanje publici: „Tko je ikad pisao `BackgroundService`? Čestitam, koristili
  ste Template Method.”

## Adapter: logging i cache provideri

Vaš kod ovisi o `ILogger<T>` i `IDistributedCache`. Serilog, Redis ili SQL
Server imaju svoje API-je, a paketi poput `Serilog.Extensions.Logging` i
`Microsoft.Extensions.Caching.StackExchangeRedis` su adapteri prema
ugovoru frameworka. Kao `AstromechAdapter` u primjeru 11-3.

```csharp
builder.Services.AddSerilog();                                   // Serilog -> ILogger<T>
builder.Services.AddStackExchangeRedisCache(o => o.Configuration = "redis:6379");
                                                                 // Redis -> IDistributedCache
```

- Reci: „Zamjena Redisa za SQL Server cache mijenja jednu liniju u
  `Program.cs`. Nijedan servis se ne dira. To je cijela poanta adaptera.”

## Composite: konfiguracija

`IConfiguration` izgleda kao jedan izvor, a iza njega stoji lista providera:
`appsettings.json`, `appsettings.Production.json`, varijable okoline,
argumenti naredbenog retka, Key Vault. Pitate jedan objekt, a odgovor dolazi
iz stabla, kao `Firepower()` flote u primjeru 11-2.

```csharp
builder.Configuration
    .AddJsonFile("appsettings.json")
    .AddEnvironmentVariables()
    .AddAzureKeyVault(vaultUri, credential);

var connectionString = builder.Configuration["ConnectionStrings:Fleet"];
// zadnji provider koji ima ključ pobjeđuje
```

- Isti oblik: `CompositeFileProvider`, `CompositeChangeToken`.

## Facade: `WebApplication.CreateBuilder` i `DbContext`

- `WebApplication.CreateBuilder(args)` jednim pozivom slaže konfiguraciju,
  logging, DI, Kestrel i okruženje. To je „Engage!” iz primjera 11-4.
- `DbContext.SaveChangesAsync()` skriva praćenje promjena, otvaranje veze,
  transakciju, generiranje SQL-a i mapiranje rezultata.
- Pitanje publici: „Koliko vas zna što sve `CreateBuilder` napravi?” (Malo
  ruku. I to je dobro: fasada je uspjela.)

## Operation Result: `TypedResults`

Minimal API može vratiti tipizirani rezultat umjesto bacanja iznimke za
očekivane ishode. Kao Hanov „It's not my fault!” u primjeru 13-1.

```csharp
// FalconPassage i BookingResult su iz primjera 13-1.
app.MapPost("/falcon/bookings/{passengers:int}", Results<Ok<string>, Conflict<string>> (
    int passengers, FalconPassage passage) =>
{
    var result = passage.Book(passengers);
    return result.Succeeded
        ? TypedResults.Ok(result.Confirmation!)
        : TypedResults.Conflict("It's not my fault!");   // 409, bez iznimke
});
```

- Bonus: tip `Results<Ok<string>, Conflict<string>>` automatski završi u
  OpenAPI dokumentaciji, pa klijenti znaju za oba ishoda.
- Ponovi granicu iz 13-1: pun brod je očekivan ishod (409), a pad baze je i
  dalje iznimka (500 i alarm).

## Sažetak za jedan slajd

| Uzorak | Gdje ga već koristite |
|---|---|
| Chain of Responsibility | middleware, endpoint filteri, MVC filteri |
| Decorator | `DelegatingHandler`, Scrutor `Decorate<>`, `Stream` omotači |
| Template Method | `BackgroundService`, `AuthenticationHandler<T>`, `ValidationAttribute` |
| Adapter | logging i cache provideri (Serilog, Redis) |
| Composite | `IConfiguration`, `CompositeFileProvider` |
| Facade | `WebApplication.CreateBuilder`, `DbContext` |
| Operation Result | `TypedResults`, `IResult`, `ProblemDetails` |

Prijelaz na kviz: „Sad kad ih znate prepoznati u frameworku, idemo vidjeti
prepoznajete li ih u zahtjevima.”
