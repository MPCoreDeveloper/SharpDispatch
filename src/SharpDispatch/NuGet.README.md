<div align="center">
  <img src="SharpDispatch.jpg" alt="SharpDispatch Logo" width="150" />
</div>

# SharpDispatch

> **Blazingly fast CQRS command dispatching for .NET 11**  
> Zero allocations in hot paths • Native AOT ready • Zero package dependencies • C# 15

`SharpDispatch` is a lightweight, high-performance CQRS command dispatching library for .NET 11, compiled with C# 15 and Runtime Async.

## 🚀 Key Features

- **⚡ Sub-microsecond dispatch** — ~10–15ns latency, zero allocations for hot paths
- **🎯 Native AOT ready** — Full ahead-of-time compilation support
- **📦 Zero package dependencies** — `Microsoft.Extensions.DependencyInjection.Abstractions` ships in the .NET 11 shared framework
- **🔒 Type-safe** — Compile-time handler registration and exhaustive dispatch
- **🧪 Test-friendly** — In-memory dispatcher for fast unit tests
- **♻️ Struct commands** — Value-type commands dispatch without boxing
- **🧩 Decorators** — Wrap the dispatcher with `TryDecorate` for logging/metrics
- **🧬 C# 15 / .NET 11** — Compiled with C# 15 and Runtime Async (`runtime-async=on`)

## ✨ What's Included

| Type | Purpose |
|---|---|
| `ICommand` | Marker interface for commands |
| `ICommandHandler<T>` | Handler contract |
| `ICommandDispatcher` | Dispatcher abstraction |
| `CommandDispatchResult` | Stack-allocated result (record struct) |
| `ServiceProviderCommandDispatcher` | DI-based dispatcher (default) |
| `InMemoryCommandDispatcher` | In-memory dispatcher for tests |
| `OptimizedCommandDispatcher` | High-performance FrozenDictionary-based dispatcher |
| `CommandDispatcherBuilder` | AOT-safe fluent builder |

## 🎯 Quick Start

### 1. Define a Command & Handler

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
    public async Task<CommandDispatchResult> HandleAsync(
        CreateOrderCommand command, 
        CancellationToken cancellationToken)
    {
        // Handle command...
        return CommandDispatchResult.Ok($"Order {command.OrderId} created");
    }
}
```

### 2. Register & Dispatch

```csharp
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddCommandHandler<CreateOrderCommand, CreateOrderCommandHandler>();
services.AddCommandDispatcher();  // or AddOptimizedCommandDispatcher()

var provider = services.BuildServiceProvider();
var dispatcher = provider.GetRequiredService<ICommandDispatcher>();

var result = await dispatcher.DispatchAsync(
    new CreateOrderCommand { OrderId = "ORD-001", Amount = 99.99m }
);
```

## 🔥 Three Dispatcher Options

### 1. ServiceProviderCommandDispatcher (Default)
Resolves handlers from DI on each call.
- **Best for:** Most applications, mixed handler lifetimes
- **Overhead:** ~50–200ns per dispatch

```csharp
services.AddCommandDispatcher();
```

### 2. OptimizedCommandDispatcher (Recommended for High Throughput)
Pre-built typed delegates + FrozenDictionary = zero-allocation dispatch.
- **Best for:** APIs, high-throughput workloads
- **Hot path:** ~10–15ns for singleton handlers

```csharp
services.AddOptimizedCommandDispatcher(cfg =>
{
    cfg.AddHandler<CreateOrderCommand, CreateOrderCommandHandler>();
});
```

### 3. InMemoryCommandDispatcher (For Testing)
In-memory handler registry without DI.

```csharp
var dispatcher = new InMemoryCommandDispatcher();
dispatcher.RegisterHandler(new CreateOrderCommandHandler());
```

## 🌍 Native AOT Ready

Zero reflection • Fully verifiable • Ready for PublishAot.

```csharp
services.AddOptimizedCommandDispatcher(cfg =>
{
    cfg.AddHandler<CreateOrderCommand, CreateOrderCommandHandler>();
});
```

No `MakeGenericType`, no `Activator.CreateInstance` — just explicit generic instantiation the AOT compiler can see.

## 🧪 Perfect for Testing

```csharp
[Fact]
public async Task ShouldCreateOrder()
{
    var dispatcher = new InMemoryCommandDispatcher();
    dispatcher.RegisterHandler(new CreateOrderCommandHandler());
    
    var result = await dispatcher.DispatchAsync(
        new CreateOrderCommand { OrderId = "ORD-001", Amount = 99.99m }
    );
    
    Assert.True(result.Success);
}
```

## 📚 Learn More

- **Documentation** — [docs/](https://github.com/MPCoreDeveloper/SharpDispatch/blob/main/docs/README.md):
  getting started, dispatcher guide, advanced patterns, Native AOT, API reference.
- **Examples** — runnable projects in the repository:
  `examples/ConsoleQuickStart`, `examples/MinimalApi`, `examples/HighPerformance`,
  `examples/CSharp15Features`.
- **Community** — [Contributing](https://github.com/MPCoreDeveloper/SharpDispatch/blob/master/CONTRIBUTING.md),
  [Code of Conduct](https://github.com/MPCoreDeveloper/SharpDispatch/blob/master/CODE_OF_CONDUCT.md),
  [Security](https://github.com/MPCoreDeveloper/SharpDispatch/blob/master/SECURITY.md),
  [Governance](https://github.com/MPCoreDeveloper/SharpDispatch/blob/master/GOVERNANCE.md).
- **Release notes** — [CHANGELOG.md](https://github.com/MPCoreDeveloper/SharpDispatch/blob/master/CHANGELOG.md).
- Visit the [GitHub repository](https://github.com/MPCoreDeveloper/SharpDispatch).

---

<div align="center">

**Questions?** Open an issue or discussion on GitHub.

Made with ❤️ for .NET developers who care about performance.

</div>
