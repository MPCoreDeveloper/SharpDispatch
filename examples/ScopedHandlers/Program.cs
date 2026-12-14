// =============================================================================
// ScopedHandlers — using scoped handlers safely with a singleton dispatcher.
//
// A singleton dispatcher that resolves scoped handlers from the root provider
// creates a captive dependency. This example shows the supported pattern:
// create a DI scope per dispatch and resolve the handler from that scope.
//
// Run with:  dotnet run --project examples/ScopedHandlers -c Release
// =============================================================================

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SharpDispatch;
using ScopedHandlers;

var services = new ServiceCollection();

// A scoped service, similar to a DbContext.
services.AddScoped<OrderContext>();

// Scoped handler: it must live for exactly one dispatch.
services.AddCommandHandler<CreateOrderCommand, CreateOrderCommandHandler>(
    ServiceLifetime.Scoped);

// Register the standard default dispatcher, then replace it with the scope-aware one.
services.AddCommandDispatcher();
services.Replace(ServiceDescriptor.Singleton<ICommandDispatcher>(sp =>
    new ScopedCommandDispatcher(sp.GetRequiredService<IServiceScopeFactory>())));

using var provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true,
});

var dispatcher = provider.GetRequiredService<ICommandDispatcher>();

Console.WriteLine("Scoped handlers with a singleton dispatcher");
Console.WriteLine("===========================================");

var first = await dispatcher.DispatchAsync(new CreateOrderCommand("ORD-1"));
var second = await dispatcher.DispatchAsync(new CreateOrderCommand("ORD-2"));

Console.WriteLine($"Dispatch 1 -> {first.Message}");
Console.WriteLine($"Dispatch 2 -> {second.Message}");
Console.WriteLine();
Console.WriteLine("Different scope ids prove each dispatch got a fresh scope.");

namespace ScopedHandlers
{
    /// <summary>Scoped dependency, like a DbContext or unit of work.</summary>
    public sealed class OrderContext
    {
        public Guid ScopeId { get; } = Guid.NewGuid();
    }

    /// <summary>Command that only needs an order id.</summary>
    public sealed record CreateOrderCommand(string OrderId) : ICommand;

    /// <summary>Scoped handler that depends on a scoped service.</summary>
    public sealed class CreateOrderCommandHandler(OrderContext context)
        : ICommandHandler<CreateOrderCommand>
    {
        public Task<CommandDispatchResult> HandleAsync(
            CreateOrderCommand command,
            CancellationToken cancellationToken = default)
            => Task.FromResult(
                CommandDispatchResult.Ok(
                    $"Order '{command.OrderId}' created in scope {context.ScopeId:N}."));
    }

    /// <summary>
    /// Creates a DI scope per dispatch and resolves the handler from that scope.
    /// This avoids the captive-dependency problem of a singleton dispatcher.
    /// </summary>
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

            return await scopedDispatcher
                .DispatchAsync(command, cancellationToken)
                .ConfigureAwait(false);
        }
    }
}
