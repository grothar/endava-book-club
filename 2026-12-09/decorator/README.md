# Decorator: safe division for an existing calculator

This example shows how to add behavior to an existing service without changing its implementation or the code that consumes it.

## Scenario

The application already has an `ICalculator` implementation in `Decorator.Service/Calculator/Calculator.cs`. Treat it as code that cannot be changed: it may belong to a library, be shared by other applications, or simply be outside the scope of the change.

A new requirement says that division by zero must return `0`.

The controller must continue using `ICalculator`, and the existing calculator must remain unchanged.

> The calculator uses `double`. Its original `left / right` expression does not throw when `right` is zero: it returns positive or negative infinity, or NaN for `0 / 0`. The requirement is to replace those results with `0`.

## The decorator

`Decorator.Service/Calculator/MyCalculator.cs` implements `ICalculator` and accepts another `ICalculator` in its constructor:

```csharp
public class MyCalculator : ICalculator
{
    private readonly ICalculator _calculator;

    public MyCalculator(ICalculator calculator)
    {
        _calculator = calculator;
    }

    public double Divide(double left, double right)
        => right == 0 ? 0 : _calculator.Divide(left, right);
}
```

The wrapped calculator is the inner service. `MyCalculator` is the decorator:

- `Divide` handles the zero-divisor case and delegates every other division to the inner calculator.
- `Add` and `Multiply` delegate directly, preserving the existing behavior.
- `CalculatorController` still depends only on `ICalculator` and does not know that a decorator is present.

This is the Decorator pattern: an object implements the same contract as the object it wraps, adds behavior, and delegates the rest.

## Dependency injection setup

`Decorator.Api/Program.cs` first registers the original implementation and then decorates it:

```csharp
builder.Services.AddScoped<ICalculator, Calculator>();
builder.Services.Decorate<ICalculator, MyCalculator>();
```

`Decorator.Service/DecoratorExtensions.cs` contains the custom `Decorate` extension. It finds the existing service descriptor, creates a factory for the decorator, and replaces the registration. The replacement factory creates the original implementation and passes it to the decorator. The original service lifetime is preserved.

The resulting object graph is:

```text
CalculatorController
    -> MyCalculator
        -> Calculator
```

Registration order matters. Register the real implementation before applying the decorator.

## Tests

`Decorator.Api.Tests/CalculatorControllerShould.cs` tests the HTTP API with `WebApplicationFactory<Program>`:

- `DividesCorrectlyAsync` confirms that ordinary division still works.
- `ReturnsZero_WhenDividingByZeroAsync` confirms that a zero divisor produces HTTP success and the value `0`.

The project also contains a smaller health-check example. `HealthControllerShould.cs` uses `WithWebHostBuilder` and `ConfigureServices` to apply `MyHealthChecker` only for the decorated test case, demonstrating that decoration can also be selected while composing a test host.

## Run it

The projects target .NET 10.

```bash
dotnet test Decorator.sln
dotnet run --project Decorator.Api/Decorator.Api.csproj
```

Example requests:

```text
GET /calculator/divide?left=6&right=2   -> 3
GET /calculator/divide?left=1&right=0   -> 0
GET /calculator/add?left=2&right=3      -> 5
```
