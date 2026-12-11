# Docker-backed integration tests with runtime configuration substitution

This example tests an ASP.NET Core API against a real SQL Server database running in a Docker container. It uses Testcontainers to start SQL Server and `WebApplicationFactory<Program>` to run the application in the test process.

## Scenario

`PeopleService` uses Entity Framework Core to query a SQL Server database. A unit test with a mocked service would not verify the actual LINQ query, model mapping, migrations, or database behavior.

The integration test instead keeps the real application services and redirects their database connection to a disposable SQL Server container.

## Start the database container

`Docker-tests.Tests/ContainerInitializer.cs` runs before the tests through a module initializer:

```csharp
private static readonly MsSqlContainer Container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
    .WithDatabase("Test")
    .WithPassword("Password123#")
    .Build();

Container.StartAsync().Wait();
ConnectionString = Container.GetConnectionString();
```

The credentials are for the temporary local test container, not a deployed environment.

## Substitute configuration at runtime

`Docker-tests.Tests/TestBase.cs` customizes the application host:

```csharp
factory = factory.WithWebHostBuilder(builder =>
{
    var integrationConfig = new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .Build();

    integrationConfig.GetSection("ConnectionStrings")["DefaultConnection"] =
        ContainerInitializer.ConnectionString;

    builder.UseConfiguration(integrationConfig);
});
```

This is **runtime configuration substitution**, not replacement of `IPeopleService` with a fake. The test supplies a different `DefaultConnection` value before the application host is built.

The normal startup code in `Docker-tests/Program.cs` still runs:

```csharp
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IPeopleService, PeopleService>();
```

`Docker-Tests.Domain/ServiceExtensions.cs` reads the substituted value and registers EF Core with it:

```csharp
var connectionString = configuration.GetConnectionString("DefaultConnection");
services.AddDbContext<ApplicationContext>(
    options => options.UseSqlServer(connectionString));
```

The same `ApplicationContext`, `PeopleService`, and `PeopleController` types are resolved, but `ApplicationContext` connects to the test container. No production source is changed and no service fake is introduced.

## Exercise the real API

Each integration test class receives the customized factory through `IntegrationTestBase`. The base class:

1. Creates an `HttpClient` for the in-memory API host.
2. Resolves `ApplicationContext` from the application's service provider.
3. Calls `EnsureDeleted` and `EnsureCreated` to start with a clean schema.
4. Provides `InsertData` for test-specific records.

`Docker-tests.Tests/PeopleTesting.cs` generates 100 people with AutoFixture and optionally adds one known person named Lorem Ipsum. It then makes a real request through the test host:

```text
GET /people?filter=Lorem
```

The request passes through the controller and service, executes the EF Core query in SQL Server, and verifies whether the known person is returned.

## Run it

Requirements:

- .NET 10 SDK
- Docker running with Linux containers
- Permission to pull and run `mcr.microsoft.com/mssql/server:2022-latest`

Run the tests from this directory:

```bash
dotnet test Docker-tests/Docker-tests.sln
```

The first run can take several minutes because Docker may need to download and initialize SQL Server.

To run the API outside the tests, set `ConnectionStrings:DefaultConnection` in configuration. The development configuration included here intentionally contains an empty value.
