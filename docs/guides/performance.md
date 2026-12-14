# Performance tuning

SharpDispatch is built for low, predictable dispatch overhead. This chapter explains where the
time goes, what the optimized dispatcher removes, and how to measure instead of guessing.

## Cost model

| Path | Approximate overhead | Allocations |
|---|---|---|
| `OptimizedCommandDispatcher` + singleton handler | ~10–15 ns (library overhead) | 0 |
| `OptimizedCommandDispatcher` + transient/scoped handler | DI resolution + ~10–15 ns | DI-dependent |
| `ServiceProviderCommandDispatcher` | ~50–200 ns | DI-dependent |
| `InMemoryCommandDispatcher` | dictionary lookup + cast | 0 |

Numbers vary by CPU, .NET version, workload and handler work. The `HighPerformance` example
prints a rough probe on your machine; use BenchmarkDotNet for publishable numbers.

## What the optimized dispatcher does

- Builds a `FrozenDictionary<Type, CommandInvoker>` once at startup. Reads are lock-free and
  cache-friendly, ideal for a read-mostly handler map.
- Resolves **singleton handlers once** and bakes them into a typed delegate closure. The
  `IServiceProvider` is not consulted per dispatch.
- Uses a JIT-specialised `is TypedCommandInvoker<TCommand>` check so **struct commands do not
  box** on the hot path.
- Fails fast with a `CommandDispatchResult` instead of throwing when no handler exists.

Register it with the builder for the fastest path and AOT safety:

```csharp
services.AddOptimizedCommandDispatcher(cfg =>
{
    cfg.AddHandler<CreateOrderCommand, CreateOrderCommandHandler>();
    cfg.AddHandler<ShipOrderCommand, ShipOrderCommandHandler>();
});
```

## Struct commands

```csharp
public readonly record struct ShipOrderCommand(string OrderId, int Units) : ICommand;
```

Value-type commands avoid boxing through the optimized path. Keep them small and immutable; do
not put `Span<T>`/`ReadOnlySpan<T>` fields in a command (ref structs cannot be stored), but
`Memory<T>` is fine and avoids copies.

## Async considerations

- Handlers that complete synchronously should return `Task.FromResult(...)`. .NET 11 recognises
  `Task.FromResult` and `Task.CompletedTask` as JIT intrinsics, and Runtime Async
  (`runtime-async=on`) reduces state-machine overhead for genuinely asynchronous handlers.
- Do not add `async`/`await` just to return a completed task; it adds a state machine for no
  benefit.
- If a handler does real async I/O, `async`/`await` with `ConfigureAwait(false)` in libraries is
  appropriate; SharpDispatch itself does not impose a synchronization context.

## Avoid accidental costs

- **Transient/scoped handlers** re-resolve DI per dispatch. Use singletons for stateless handlers.
- **Decorators** run per dispatch. Keep logging at `Debug`/`Information` and avoid allocating
  strings unless the level is enabled (`logger.IsEnabled`).
- **Interpolated failure messages** only allocate on the failure path; keep them off the success
  path.
- **Closures** in handler registrations capture state; prefer static lambdas where possible.
- **Cancellation tokens**: `ThrowIfCancellationRequested()` is a cheap check; pass tokens through
  but do not create linked token sources per dispatch unless needed.
- **Service validation**: `ValidateScopes`/`ValidateOnBuild` are excellent in development; they
  add startup cost, not hot-path cost.

## Measuring

```csharp
var stopwatch = Stopwatch.StartNew();
for (var i = 0; i < iterations; i++)
{
    await dispatcher.DispatchAsync(command);
}
stopwatch.Stop();
```

For reliable numbers use [BenchmarkDotNet](https://benchmarkdotnet.org) with `[MemoryDiagnoser]`:

```csharp
[MemoryDiagnoser]
public class DispatchBenchmarks
{
    private ICommandDispatcher _dispatcher = null!;
    private readonly ShipOrderCommand _command = new("ORD-1", 1);

    [GlobalSetup]
    public void Setup()
    {
        var services = new ServiceCollection();
        services.AddOptimizedCommandDispatcher(cfg =>
            cfg.AddHandler<ShipOrderCommand, ShipOrderCommandHandler>());
        _dispatcher = services.BuildServiceProvider()
            .GetRequiredService<ICommandDispatcher>();
    }

    [Benchmark]
    public Task<CommandDispatchResult> Dispatch() => _dispatcher.DispatchAsync(_command);
}
```

Warm up before measuring and compare like-for-like (same handler work, same command type).

## Scaling guidance

- Handler count does not affect lookup complexity (hash lookup); startup builds the frozen table
  once.
- `CommandDispatcherBuilder` is O(n handlers) at startup and holds no `IServiceCollection`
  reference afterwards.
- For very large handler sets, still prefer the builder: it avoids scanning every DI descriptor.

## Runnable example

Run the latency probe:

```bash
dotnet run --project examples/HighPerformance -c Release
```

It compares `ServiceProviderCommandDispatcher` and `OptimizedCommandDispatcher` for a struct
command and reports ns/op and ops/sec on your machine.
