# Dependency injection and lifetimes

SharpDispatch plugs into `Microsoft.Extensions.DependencyInjection` but deliberately does not
hide it. Understanding lifetimes is the difference between correct scoped behaviour and a
captive dependency bug.

## Registration basics

```csharp
var services = new ServiceCollection();

// Handler implementation, default lifetime Singleton.
services.AddCommandHandler<CreateOrderCommand, CreateOrderCommandHandler>();

// Or choose a lifetime explicitly.
services.AddCommandHandler<CreateOrderCommand, CreateOrderCommandHandler>(
    ServiceLifetime.Scoped);

// Pick one dispatcher.
services.AddCommandDispatcher();                    // DI per dispatch
// services.AddOptimizedCommandDispatcher(cfg =>     // pre-wired, AOT-safe
//     cfg.AddHandler<CreateOrderCommand, CreateOrderCommandHandler>());
```

Both optimized registration styles also add the handler descriptors to the container, so you can
resolve `ICommandHandler<T>` directly in tests or other services.

## How each dispatcher resolves handlers

| Dispatcher | Resolution |
|---|---|
| `ServiceProviderCommandDispatcher` | `GetService<ICommandHandler<T>>()` on every dispatch |
| `OptimizedCommandDispatcher` (builder) | Singleton handlers resolved once at startup; scoped/transient resolved per call |
| `InMemoryCommandDispatcher` | No DI at all; instances or delegates registered explicitly |

`AddCommandDispatcher()` and both optimized overloads register `ICommandDispatcher` as a
**singleton**. A singleton that resolves scoped services from the root provider is the classic
captive-dependency problem: the scoped handler is created in the root scope and shared.

## The scoped-handler caveat

```csharp
services.AddDbContext<OrdersDbContext>();                       // Scoped
services.AddCommandHandler<CreateOrderCommand, CreateOrderCommandHandler>(
    ServiceLifetime.Scoped);
services.AddCommandDispatcher();                                // Singleton
```

`CreateOrderCommandHandler` now depends on a scoped `OrdersDbContext`, but the dispatcher is a
singleton holding the root provider. The first dispatch creates the handler in the root scope;
every later dispatch reuses it. In ASP.NET Core that can mean a disposed or cross-request
`DbContext`.

## Scope-aware wrapper

Create the scope inside the dispatch so scoped handlers live for exactly one command:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SharpDispatch;

public sealed class ScopedCommandDispatcher(IServiceScopeFactory scopeFactory)
    : ICommandDispatcher
{
    public async Task<CommandDispatchResult> DispatchAsync<TCommand>(
        TCommand command,
        CancellationToken cancellationToken = default)
        where TCommand : ICommand
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var scopedDispatcher = new ServiceProviderCommandDispatcher(scope.ServiceProvider);

        return await scopedDispatcher.DispatchAsync(command, cancellationToken)
            .ConfigureAwait(false);
    }
}
```

Register it as the dispatcher (replacing the default registration):

```csharp
services.AddCommandDispatcher();
services.Replace(ServiceDescriptor.Singleton<ICommandDispatcher>(sp =>
    new ScopedCommandDispatcher(sp.GetRequiredService<IServiceScopeFactory>())));
```

The wrapper creates a fresh scope per dispatch and resolves handlers from that scope, so scoped
handlers live exactly as long as the command. It intentionally uses
`ServiceProviderCommandDispatcher`; if you need the optimized hot path as well, create a scope at
the application boundary and resolve a scoped dispatcher instead.

For ASP.NET Core scoped services, an even simpler option is to register the dispatcher itself as
**scoped** and inject it per request:

```csharp
services.AddScoped<ICommandDispatcher, ServiceProviderCommandDispatcher>();
```

That removes the singleton and lets the request scope own the handler. Choose one strategy and
document it for your team.

## Best practices

- Prefer **stateless singleton handlers** for throughput; they are resolved once and baked into
  a delegate by the optimized dispatcher.
- Use **scoped handlers** only with a scope-aware dispatcher (or a scoped dispatcher).
- Use **transient handlers** when a handler must be recreated per dispatch; expect DI overhead.
- Enable `ValidateScopes` and `ValidateOnBuild` in development:

```csharp
services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true,
});
```

- Do not inject `ICommandDispatcher` into a scoped service if the dispatcher is a singleton that
  resolves scoped handlers — you have the same captive dependency one level up.

## Runnable example

See [`examples/ScopedHandlers`](../../examples/ScopedHandlers/Program.cs) for a complete console
application that demonstrates the scope-aware pattern with a scoped handler.
