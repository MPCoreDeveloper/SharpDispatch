// =============================================================================
// NativeAot — reflection-free registration that is safe for Native AOT/trimming.
//
// The builder overload constructs typed invokers with explicit generic
// instantiation: no MakeGenericType, no Activator.CreateInstance, no
// IServiceCollection held after startup.
//
// Run normally:   dotnet run --project examples/NativeAot -c Release
// Publish AOT:    dotnet publish examples/NativeAot -c Release -r win-x64
// =============================================================================

using Microsoft.Extensions.DependencyInjection;
using SharpDispatch;
using NativeAot;

var services = new ServiceCollection();

// A singleton dependency, resolved once and baked into the handler delegate.
services.AddSingleton<OrderStore>();

// AOT-safe registration: every handler is an explicit generic instantiation.
services.AddOptimizedCommandDispatcher(cfg =>
{
    cfg.AddHandler<ShipOrderCommand, ShipOrderCommandHandler>();
});

using var provider = services.BuildServiceProvider();
var dispatcher = provider.GetRequiredService<ICommandDispatcher>();

var result = await dispatcher.DispatchAsync(new ShipOrderCommand("ORD-AOT", 2));

Console.WriteLine("SharpDispatch / Native AOT example");
Console.WriteLine("==================================");
Console.WriteLine($"Result: {result.Message}");
Console.WriteLine("Publish with -p:PublishAot=true; the dispatcher uses no runtime reflection.");

namespace NativeAot
{
    /// <summary>Struct command: no boxing on the optimized dispatch path.</summary>
    public readonly record struct ShipOrderCommand(string OrderId, int Units) : ICommand;

    /// <summary>In-memory store, resolved once as a singleton.</summary>
    public sealed class OrderStore
    {
        public List<string> Shipped { get; } = [];
    }

    /// <summary>Handler with a singleton dependency.</summary>
    public sealed class ShipOrderCommandHandler(OrderStore store)
        : ICommandHandler<ShipOrderCommand>
    {
        public Task<CommandDispatchResult> HandleAsync(
            ShipOrderCommand command,
            CancellationToken cancellationToken = default)
        {
            store.Shipped.Add($"{command.OrderId}:{command.Units}");

            return Task.FromResult(
                CommandDispatchResult.Ok(
                    $"Shipped {command.Units} unit(s) of '{command.OrderId}' (total {store.Shipped.Count})."));
        }
    }
}
