# Decorators: logging, metrics, validation

A decorator wraps `ICommandDispatcher` and adds cross-cutting behaviour without touching handlers
or the dispatchers. SharpDispatch ships `TryDecorate` to make this a one-liner.

## How TryDecorate works

```csharp
services.AddCommandDispatcher();
services.TryDecorate<ICommandDispatcher, LoggingCommandDispatcher>();
```

- It finds the **most recently registered** descriptor for `TService` (matching
  `GetService` resolution order), removes it, and re-registers a factory that constructs
  `TDecorator` with the original service as its first argument.
- The **original lifetime is preserved**.
- It is a **no-op** when the service is not registered ("try" semantics).
- Remaining constructor arguments are resolved from DI via `ActivatorUtilities`.

Because `ActivatorUtilities` resolves constructors at runtime, the helper is annotated with
`RequiresDynamicCode` / `RequiresUnreferencedCode`: it is fine for startup in normal apps, but not
Native AOT-safe. Do not use it in AOT/trimmed deployments.

## Logging decorator

```csharp
using Microsoft.Extensions.Logging;
using SharpDispatch;

public sealed class LoggingCommandDispatcher(
    ICommandDispatcher inner,
    ILogger<LoggingCommandDispatcher> logger) : ICommandDispatcher
{
    public async Task<CommandDispatchResult> DispatchAsync<TCommand>(
        TCommand command,
        CancellationToken cancellationToken = default)
        where TCommand : ICommand
    {
        logger.LogInformation("Dispatching {Command}", typeof(TCommand).Name);
        var result = await inner.DispatchAsync(command, cancellationToken);
        logger.LogInformation(
            "Dispatched {Command} with {Success}",
            typeof(TCommand).Name,
            result.Success);

        return result;
    }
}
```

## Metrics decorator

```csharp
public sealed class MetricsCommandDispatcher(
    ICommandDispatcher inner,
    IMetrics metrics) : ICommandDispatcher
{
    public async Task<CommandDispatchResult> DispatchAsync<TCommand>(
        TCommand command,
        CancellationToken cancellationToken = default)
        where TCommand : ICommand
    {
        var start = Stopwatch.GetTimestamp();
        try
        {
            return await inner.DispatchAsync(command, cancellationToken);
        }
        finally
        {
            metrics.RecordDispatch(
                typeof(TCommand).Name,
                Stopwatch.GetElapsedTime(start));
        }
    }
}
```

## Exception-to-result decorator

See [Error handling](error-handling.md) for a decorator that logs exceptions and converts them to
`CommandDispatchResult.FromException`. Keep cancellation exceptions rethrown.

## Ordering

Each `TryDecorate` call wraps the previous registration, so the **last** decorator is the
outermost:

```csharp
services.AddCommandDispatcher();
services.TryDecorate<ICommandDispatcher, LoggingCommandDispatcher>();   // inner
services.TryDecorate<ICommandDispatcher, MetricsCommandDispatcher>();   // outer
```

Call order: `Metrics → Logging → ServiceProviderCommandDispatcher → handler`.

## Decorating the optimized dispatcher

`TryDecorate` works with any dispatcher registration, including the optimized factory:

```csharp
services.AddOptimizedCommandDispatcher(cfg =>
    cfg.AddHandler<CreateOrderCommand, CreateOrderCommandHandler>());
services.TryDecorate<ICommandDispatcher, MetricsCommandDispatcher>();
```

## Guidelines

- Keep decorators allocation-light; they run on every dispatch.
- Do not capture scoped services in a singleton decorator; resolve per call or make the decorator
  scoped and the dispatcher scoped.
- Prefer explicit decorator classes over dynamic proxies; they are debuggable and AOT-friendly
  when constructed manually.
- For AOT, register the decorated dispatcher with a factory instead of `TryDecorate`:

```csharp
services.AddSingleton<ICommandDispatcher>(sp =>
    new MetricsCommandDispatcher(
        new ServiceProviderCommandDispatcher(sp),
        sp.GetRequiredService<IMetrics>()));
```

## Runnable example

[`examples/Decorators`](../../examples/Decorators/Program.cs) shows logging, timing and
exception-mapping decorators wired with `TryDecorate`, plus the AOT-safe factory alternative.
