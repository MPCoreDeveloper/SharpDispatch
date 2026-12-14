# Testing commands and handlers

SharpDispatch is designed to make unit tests fast and dependency-free. `InMemoryCommandDispatcher`
registers handlers without a container, and the DI-based dispatchers can be tested with a real
`ServiceCollection`.

## In-memory dispatcher

```csharp
using SharpDispatch;

var dispatcher = new InMemoryCommandDispatcher();
dispatcher.RegisterHandler(new CreateOrderCommandHandler(repository));

var result = await dispatcher.DispatchAsync(new CreateOrderCommand("ORD-1", 10m));

Assert.True(result.IsSuccess);
Assert.Contains("ORD-1", result.Message);
```

Delegate registration keeps tests short when you only need a stub:

```csharp
dispatcher.RegisterHandler<PingCommand>((command, cancellationToken) =>
    Task.FromResult(CommandDispatchResult.Ok($"pong:{command.Sequence}")));

dispatcher.RegisterHandler<PingCommand>(command =>
    Task.FromResult(CommandDispatchResult.Ok($"pong:{command.Sequence}")));
```

The latest registration for a command type wins, mirroring DI resolution order. `HandlerCount`
and `ContainsHandler<TCommand>()` let you assert registration state.

## Testing a handler directly

Handlers are plain classes. For pure logic, call `HandleAsync` directly and avoid the dispatcher:

```csharp
var handler = new CreateOrderCommandHandler(fakeRepository);

var result = await handler.HandleAsync(new CreateOrderCommand("ORD-1", -1));

Assert.True(result.IsFailure);
Assert.Equal("Amount must be greater than zero.", result.Message);
```

## Testing DI registration

Use a real container and inspect behaviour rather than implementation details:

```csharp
var services = new ServiceCollection();
services.AddSingleton<InstanceTracker>();
services.AddCommandHandler<CreateUserCommand, TrackedCreateUserHandler>(
    ServiceLifetime.Transient);
services.AddCommandDispatcher();

using var provider = services.BuildServiceProvider();
var dispatcher = provider.GetRequiredService<ICommandDispatcher>();
var tracker = provider.GetRequiredService<InstanceTracker>();

await dispatcher.DispatchAsync(new CreateUserCommand("alice", 30));
await dispatcher.DispatchAsync(new CreateUserCommand("bob", 31));

Assert.Equal(2, tracker.Count); // transient handler resolved per dispatch
```

For the optimized dispatcher, assert the configured handler is used:

```csharp
services.AddOptimizedCommandDispatcher(cfg =>
    cfg.AddHandler<CreateUserCommand, CreateUserCommandHandler>());

using var provider = services.BuildServiceProvider();
var dispatcher = provider.GetRequiredService<ICommandDispatcher>();

Assert.IsType<OptimizedCommandDispatcher>(dispatcher);
```

## Testing struct commands

Struct commands exercise the non-boxing path; add at least one test per struct command:

```csharp
var dispatcher = new InMemoryCommandDispatcher();
dispatcher.RegisterHandler(new PingCommandHandler());

var result = await dispatcher.DispatchAsync(new PingCommand(42));

Assert.Equal("pong:42", result.Message);
```

## Test doubles

- **Fakes over mocks** for repositories and clocks; they are faster and clearer.
- **Track construction** with a thread-safe counter to verify lifetimes.
- **No handler** is a valid test: assert the failure message.
- **Cancellation**: pass an already-cancelled token and assert the handler was not invoked.

```csharp
using var cts = new CancellationTokenSource();
cts.Cancel();

await Assert.ThrowsAnyAsync<OperationCanceledException>(
    () => dispatcher.DispatchAsync(new PingCommand(1), cts.Token));
```

## What not to test

- Do not assert on private fields or on `FrozenDictionary` internals.
- Do not benchmark inside unit tests; use the `HighPerformance` example or BenchmarkDotNet.
- Do not test the framework's DI container; test your registrations' observable behaviour.

## Coverage

The repository test suite is a good reference: `tests/SharpDispatch.Tests` contains dispatcher,
lifetime, decoration, result and C# 15 language-feature tests. Run it with:

```bash
dotnet test SharpDispatch.slnx -c Release
```
