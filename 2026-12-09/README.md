# Real-world design and testing examples

- [Decorator](decorator/) — wrap an existing calculator so division by zero returns `0`, without changing the calculator or its controller.
- [Docker-backed integration tests](docker-tests/) — run the real API and EF Core services against SQL Server in Docker by substituting the connection string while building the test host.

Each example targets .NET 10 and includes a README with the scenario, request flow, and instructions for running it.
