<div align="center">
  <img src="SharpDispatch.jpg" alt="SharpDispatch Logo" width="200" />
</div>

# SharpDispatch

[![NuGet Version](https://img.shields.io/nuget/v/SharpDispatch.svg?style=flat&logo=nuget)](https://www.nuget.org/packages/SharpDispatch/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4.svg?logo=.net)](https://dotnet.microsoft.com/en-us/download/dotnet/11.0)
[![Native AOT](https://img.shields.io/badge/Native%20AOT-Ready-green.svg)](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot)
[![.NET CI](https://github.com/MPCoreDeveloper/SharpDispatch/actions/workflows/dotnet-ci.yml/badge.svg?branch=master)](https://github.com/MPCoreDeveloper/SharpDispatch/actions/workflows/dotnet-ci.yml)
[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=MPCoreDeveloper_SharpDispatch&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=MPCoreDeveloper_SharpDispatch)
[![NuGet Downloads](https://img.shields.io/nuget/dt/SharpDispatch.svg?logo=nuget)](https://www.nuget.org/packages/SharpDispatch/)

> **Blazingly fast CQRS command dispatching for .NET 11**  
> Zero allocations in hot paths • Native AOT ready • Zero package dependencies • C# 15

> **Project status:** 2.0.0 on .NET 11. The project is preparing an application to join the
> [.NET Foundation](https://dotnetfoundation.org); it is **not yet** a member project.
>
> **📘 Complete manual:** [SharpDispatch-Manual.pdf](docs/manual/SharpDispatch-Manual.pdf)

## ⚡ Why SharpDispatch?

`SharpDispatch` is a lightweight, high-performance CQRS command dispatching library built on modern .NET 11 and C# 15:

- **🚀 Sub-microsecond dispatch latency** — Singleton handlers dispatch in ~10–15ns with zero allocations
- **🎯 Native AOT ready** — Full support for ahead-of-time compilation via `CommandDispatcherBuilder`
- **📦 Zero package dependencies** — `Microsoft.Extensions.DependencyInjection.Abstractions` ships in the .NET 11 shared framework
- **♻️ Zero-copy friendly** — Share `Memory<T>` payloads through commands without copying; struct commands avoid boxing on the hot path
- **🔒 Type-safe** — Compile-time checked handler registration with exhaustive dispatch
- **🧪 Test-friendly** — In-memory dispatcher for fast, isolated unit tests
- **🌍 Standalone** — No coupling to event sourcing, databases, or messaging — works everywhere
- **🧬 C# 15 native** — `union` types, `closed` hierarchies, collection-expression arguments and extension indexers used where they pay off

## 📖 Core Abstractions

```csharp
/// Marker interface for commands
public interface ICommand { }

/// Handles a specific command type
public interface ICommandHandler<in TCommand> where TCommand : ICommand
{
    Task<CommandDispatchResult> HandleAsync(TCommand command, CancellationToken ct);
}

/// Dispatches commands to registered handlers
public interface ICommandDispatcher
{
    Task<CommandDispatchResult> DispatchAsync<TCommand>(
        TCommand command, 
        CancellationToken cancellationToken = default) 
        where TCommand : ICommand;
}

/// Result of command dispatch (record struct — stack allocated)
public readonly record struct CommandDispatchResult(bool Success, string? Message)
{
    public static CommandDispatchResult Ok(string? message = null) => new(true, message);
    public static CommandDispatchResult Fail(string message) => new(false, message);
}
```

## 🚀 Quick Start

### 1. Install

```bash
dotnet add package SharpDispatch
```

### 2. Define Commands & Handlers

```csharp
using SharpDispatch;

// Command
public class CreateOrderCommand : ICommand
{
    public required string OrderId { get; init; }
    public required decimal Amount { get; init; }
}

// Handler
public class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand>
{
    private readonly IOrderRepository _orderRepository;

    public CreateOrderCommandHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<CommandDispatchResult> HandleAsync(
        CreateOrderCommand command, 
        CancellationToken cancellationToken)
    {
        var order = new Order { Id = command.OrderId, Amount = command.Amount };
        await _orderRepository.SaveAsync(order, cancellationToken);
        
        return CommandDispatchResult.Ok($"Order {command.OrderId} created");
    }
}
```

### 3. Register & Dispatch

```csharp
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

// Register handlers
services.AddCommandHandler<CreateOrderCommand, CreateOrderCommandHandler>();

// Choose your dispatcher:
// Option A: Simple DI-based dispatcher (best for most apps)
services.AddCommandDispatcher();

// Option B: High-throughput optimized dispatcher (best for APIs)
// services.AddOptimizedCommandDispatcher(cfg =>
// {
//     cfg.AddHandler<CreateOrderCommand, CreateOrderCommandHandler>();
// });

var provider = services.BuildServiceProvider();
var dispatcher = provider.GetRequiredService<ICommandDispatcher>();

// Dispatch!
var result = await dispatcher.DispatchAsync(
    new CreateOrderCommand { OrderId = "ORD-001", Amount = 99.99m }
);

Console.WriteLine(result.Message);
```

## 🎯 Three Dispatcher Implementations

### ServiceProviderCommandDispatcher (Default)

Resolves handlers from DI on each call. Best for:
- Most applications
- Mixed handler lifetimes (singleton, scoped, transient)
- Simple setup

```csharp
services.AddCommandDispatcher();
```

**Overhead:** ~50–200ns per dispatch (includes DI resolution)

---

### OptimizedCommandDispatcher (Recommended for High Throughput)

Pre-builds typed delegates and uses `FrozenDictionary` for zero-allocation dispatch. Best for:
- APIs handling thousands of commands/sec
- Singleton handlers
- Latency-sensitive workloads

```csharp
services.AddOptimizedCommandDispatcher(cfg =>
{
    cfg.AddHandler<CreateOrderCommand, CreateOrderCommandHandler>();
    cfg.AddHandler<ShipOrderCommand, ShipOrderCommandHandler>();
});
```

**Hot path:** ~10–15ns for singleton handlers (FrozenDictionary lookup + delegate invoke)

**Constructor:** O(n handlers) — runs once at startup

---

### InMemoryCommandDispatcher (For Testing)

In-memory handler registry without DI. Best for:
- Unit tests
- Scenarios where DI is unavailable
- Fast test iteration

```csharp
var dispatcher = new InMemoryCommandDispatcher();
dispatcher.RegisterHandler(new CreateOrderCommandHandler(mockRepo));

var result = await dispatcher.DispatchAsync(command);
```

---

## 🌍 Async-First Design

All APIs are fully async with cancellation token support:

```csharp
// Respects CancellationToken
await dispatcher.DispatchAsync(command, cancellationToken);

// Safe shutdown
using var cts = new CancellationTokenSource(timeout: TimeSpan.FromSeconds(10));
await dispatcher.DispatchAsync(command, cts.Token);
```

---

## 🔒 Native AOT Ready

`CommandDispatcherBuilder` enables zero-reflection, AOT-safe registration:

```csharp
services.AddOptimizedCommandDispatcher(cfg =>
{
    // No MakeGenericType, no Activator.CreateInstance — fully verifiable!
    cfg.AddHandler<CreateOrderCommand, CreateOrderCommandHandler>();
    cfg.AddHandler<ShipOrderCommand, ShipOrderCommandHandler>();
});
```

Publish as Native AOT:
```bash
dotnet publish -c Release --self-contained -r win-x64 \
  -p:PublishAot=true -p:TrimMode=full
```

---

## 📊 Performance

Dispatch overhead (after handler execution):

| Scenario | Latency | Allocations |
|---|---|---|
| **OptimizedCommandDispatcher** (singleton) | ~10–15 ns | **0** |
| **ServiceProviderCommandDispatcher** | ~50–200 ns | 1–2 |
| **InMemoryCommandDispatcher** | ~20–40 ns | 0 |

*Measured on modern Intel/AMD processors. Results vary by workload.*

---

## 🧪 Testing Example

```csharp
[Fact]
public async Task CreateOrderCommand_WithValidData_ShouldSucceed()
{
    // Arrange
    var mockRepository = new Mock<IOrderRepository>();
    var handler = new CreateOrderCommandHandler(mockRepository.Object);
    var dispatcher = new InMemoryCommandDispatcher();
    dispatcher.RegisterHandler(handler);

    var command = new CreateOrderCommand { OrderId = "ORD-001", Amount = 99.99m };

    // Act
    var result = await dispatcher.DispatchAsync(command);

    // Assert
    Assert.True(result.Success);
    mockRepository.Verify(
        x => x.SaveAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()),
        Times.Once);
}
```

---

## 🏗️ Advanced Patterns

### Scoped Handlers

Handlers can be registered with any container lifetime, both through DI and the
optimized builder:

```csharp
// DI registration with an explicit lifetime
services.AddCommandHandler<ReportGenerationCommand, ReportGenerationHandler>(
    ServiceLifetime.Scoped);

// Equivalent inside the AOT-safe optimized builder
services.AddOptimizedCommandDispatcher(cfg =>
{
    cfg.AddHandler<ReportGenerationCommand, ReportGenerationHandler>(
        lifetime: ServiceLifetime.Scoped);
});
```

> ⚠️ **Scope caveat:** the dispatchers are singletons, so a *scoped* handler is
> resolved from the provider the dispatcher holds. When that is the root
> container the handler behaves like a root-scope singleton. For true
> per-request scoping, dispatch from within a DI scope or inject
> `IServiceScopeFactory` into the handler — see
> [Handler lifetimes & scoping](docs/guides/advanced-patterns.md#handler-lifetimes--scoping).

### Custom Handler Factories

Use the base `ICommandHandler<T>` interface for complete control:

```csharp
public class CustomOrderHandler : ICommandHandler<CreateOrderCommand>
{
    private readonly IServiceProvider _services;

    public CustomOrderHandler(IServiceProvider services) => _services = services;

    public async Task<CommandDispatchResult> HandleAsync(
        CreateOrderCommand command, 
        CancellationToken cancellationToken)
    {
        using var scope = _services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
        // Custom scoping logic
        return CommandDispatchResult.Ok();
    }
}
```

### Chained Dispatchers

Wrap dispatchers for logging, metrics, or middleware:

```csharp
public class LoggingDispatcher : ICommandDispatcher
{
    private readonly ICommandDispatcher _inner;
    private readonly ILogger<LoggingDispatcher> _logger;

    public LoggingDispatcher(ICommandDispatcher inner, ILogger<LoggingDispatcher> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public async Task<CommandDispatchResult> DispatchAsync<TCommand>(
        TCommand command, 
        CancellationToken cancellationToken = default)
        where TCommand : ICommand
    {
        _logger.LogInformation("Dispatching {CommandType}", typeof(TCommand).Name);
        
        var result = await _inner.DispatchAsync(command, cancellationToken);
        
        _logger.LogInformation("Dispatch result: {Success}", result.Success);
        return result;
    }
}

// Register
services.AddCommandDispatcher();
services.TryDecorate<ICommandDispatcher, LoggingDispatcher>();
```

---

## 📦 What's Inside

| Type | Purpose |
|---|---|
| `ICommand` | Marker interface for commands |
| `ICommandHandler<TCommand>` | Handler contract |
| `ICommandDispatcher` | Dispatcher abstraction |
| `CommandDispatchResult` | Stack-allocated result struct |
| `ServiceProviderCommandDispatcher` | DI-based dispatcher |
| `InMemoryCommandDispatcher` | In-memory test dispatcher |
| `OptimizedCommandDispatcher` | High-performance dispatcher |
| `CommandDispatcherBuilder` | AOT-safe fluent builder |
| `DispatchServiceCollectionExtensions` | DI helpers incl. `TryDecorate` |

---

## 📚 Documentation & Examples

Deep-dive guides live in [`docs/`](docs/README.md); the complete guide is also available as a
**[PDF manual](docs/manual/SharpDispatch-Manual.pdf)** (43 pages, cover + table of contents).

- **[Getting Started](docs/getting-started/README.md)** — install, define, register, dispatch
- **[Dispatchers](docs/guides/dispatchers.md)** — when to use which dispatcher, lifetimes, decorators
- **[Dependency injection](docs/guides/dependency-injection.md)** — scoped handlers without captive dependencies
- **[Error handling](docs/guides/error-handling.md)** — results, exceptions, cancellation, validation
- **[Testing](docs/guides/testing.md)** — in-memory dispatch, fakes, lifetime tests
- **[Decorators](docs/guides/decorators.md)** — logging, metrics and exception mapping
- **[Performance](docs/guides/performance.md)** — hot-path cost model and benchmarking
- **[Native AOT](docs/guides/native-aot.md)** — reflection-free registration for trimmed builds
- **[C# 15](docs/guides/csharp15.md)** — unions, closed hierarchies, extension indexers
- **[Advanced Patterns](docs/guides/advanced-patterns.md)** — struct commands, scoping, chaining
- **[API Reference](docs/reference/api-reference.md)** — every public type and member
- **[Troubleshooting](docs/reference/troubleshooting.md)** and **[migration 1.x → 2.0](docs/reference/migration-1x-to-2x.md)**

Runnable examples (see [`examples/README.md`](examples/README.md)):

- `examples/ConsoleQuickStart` — `dotnet run --project examples/ConsoleQuickStart`
- `examples/MinimalApi` — `dotnet run --project examples/MinimalApi`
- `examples/HighPerformance` — `dotnet run --project examples/HighPerformance -c Release`
- `examples/CSharp15Features` — `dotnet run --project examples/CSharp15Features -c Release`
- `examples/ScopedHandlers` — `dotnet run --project examples/ScopedHandlers -c Release`
- `examples/Decorators` — `dotnet run --project examples/Decorators -c Release`
- `examples/NativeAot` — `dotnet run --project examples/NativeAot -c Release`

Release history: [CHANGELOG.md](CHANGELOG.md)

---

## 🤝 Integration with Other Libraries

`SharpDispatch` is transport/database agnostic:

- **ASP.NET Core**: Use in controller actions or minimal APIs
- **Hosted Services**: Dispatch from background workers
- **Message Queues**: Serialize commands from Kafka/RabbitMQ and dispatch
- **gRPC**: Forward gRPC calls to command dispatch
- **Event Sourcing**: Dispatch commands that produce events (see `SharpCoreDB.CQRS`)

---

## 📚 Example: ASP.NET Core Integration

```csharp
namespace MyApp.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using SharpDispatch;

[ApiController]
[Route("api/orders")]
public class OrdersController(ICommandDispatcher dispatcher) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
    {
        var result = await dispatcher.DispatchAsync(command, HttpContext.RequestAborted);
        
        return result.Success 
            ? Ok(result) 
            : BadRequest(result.Message);
    }
}
```

---

## 🧬 Built with C# 15

SharpDispatch targets **.NET 11** and is compiled with **C# 15** and Runtime Async
(`runtime-async=on`). New language features are used where they improve clarity or
performance:

| C# 15 feature | Where it is used |
|---|---|
| `union` types | closed command sets with exhaustive `switch` expressions |
| `closed` hierarchies | exhaustive domain states without a `default` arm |
| collection-expression arguments (`[with(capacity: ...)]`) | pre-sizing `List<T>` buffers in `CommandDispatcherBuilder` |
| extension indexers | adding index, range and list-pattern support from outside a type |
| labeled `break` / `continue` | leaving nested dispatch loops in one step |

Run `dotnet run --project examples/CSharp15Features -c Release` to see all five together.

## ⚙️ Configuration

### Target Frameworks

- **.NET 11** (requires C# 15; the package targets `net11.0` only)

### Nullable Reference Types

Always enabled. Leverage `#nullable enable`:

```csharp
public class OrderCommand : ICommand
{
    public required string OrderId { get; init; }  // Non-null required
    public string? Notes { get; init; }            // Optional
}
```

---

## 📄 License

Licensed under the MIT License. See [LICENSE](LICENSE) for details.

---

## 🙌 Contributing

Contributions are welcome! Read [CONTRIBUTING.md](CONTRIBUTING.md) for prerequisites, build/test
commands, design principles and the CLA process. In short:

1. Fork the repository and branch from `master`
2. Add tests and update documentation/`CHANGELOG.md`
3. Run `dotnet build` and `dotnet test` locally
4. Open a Pull Request — CI, CodeQL and the SonarCloud quality gate must pass
5. A maintainer review and approval are required

All code follows the project's C# 15 standards and performance guidelines. Contributions are
licensed under MIT; the .NET Foundation CLA applies after onboarding.

---

## 📮 Questions?

- Open an issue for bug reports or feature requests
- Discussions are welcome for design questions
- Check existing documentation in the repository
- Join the conversation in [GitHub Discussions](https://github.com/MPCoreDeveloper/SharpDispatch/discussions)

---

## 🏛️ Governance & community

| Topic | Document |
|---|---|
| Code of Conduct | [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) — adopts the .NET Foundation CoC |
| Contributing | [CONTRIBUTING.md](CONTRIBUTING.md) |
| Governance | [GOVERNANCE.md](GOVERNANCE.md) · [MAINTAINERS.md](MAINTAINERS.md) |
| Security | [SECURITY.md](SECURITY.md) — private vulnerability reporting |
| Roadmap | [ROADMAP.md](ROADMAP.md) |
| Trademarks | [TRADEMARKS.md](TRADEMARKS.md) |
| Third-party notices | [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) |
| .NET Foundation donation | [DONATION.md](DONATION.md) — application in preparation, not yet a member |

---

<div align="center">

**[⭐ Star us on GitHub!](https://github.com/MPCoreDeveloper/SharpDispatch)**

Made with ❤️ for .NET developers who care about performance.

</div>
