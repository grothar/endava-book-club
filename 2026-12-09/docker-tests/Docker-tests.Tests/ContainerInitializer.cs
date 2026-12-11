using System.Runtime.CompilerServices;
using Testcontainers.MsSql;

namespace Docker_tests.Tests;

internal class ContainerInitializer
{
    private const string TestDatabase = "Test";

    private static readonly MsSqlContainer Container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
        .WithDatabase(TestDatabase)
        .WithPassword("Password123#")
        .Build();

    internal static string? ConnectionString { get; private set; }

    [ModuleInitializer]
    internal static void InitializeContainer()
    {
        Container.StartAsync().Wait();
        ConnectionString = Container.GetConnectionString();
    }
}
