// =============================================================================
// Decorators — logging, timing and exception mapping around ICommandDispatcher.
//
// TryDecorate wraps the most recent ICommandDispatcher registration and keeps
// its lifetime. The last decorator is the outermost one.
//
// Run with:  dotnet run --project examples/Decorators -c Release
// =============================================================================

using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using SharpDispatch;
using Decorators;

var services = new ServiceCollection();

services.AddCommandHandler<CreateOrderCommand, CreateOrderCommandHandler>();
services.AddCommandDispatcher();

// Inner -> outer: dispatcher -> logging -> timing -> exception mapping.
services.TryDecorate<ICommandDispatcher, LoggingCommandDispatcher>();
services.TryDecorate<ICommandDispatcher, TimingCommandDispatcher>();
services.TryDecorate<ICommandDispatcher, ExceptionToResultDispatcher>();

using var provider = services.BuildServiceProvider();
var dispatcher = provider.GetRequiredService<ICommandDispatcher>();

Console.WriteLine("SharpDispatch decorators");
Console.WriteLine("========================");

var ok = await dispatcher.DispatchAsync(new CreateOrderCommand("ORD-1", 10m));
Console.WriteLine($"Result: {ok.Message}");
Console.WriteLine();

var rejected = await dispatcher.DispatchAsync(new CreateOrderCommand("ORD-2", -1m));
Console.WriteLine($"Result: {rejected.Message}");
Console.WriteLine();

var boom = await dispatcher.DispatchAsync(new CreateOrderCommand("BOOM", 5m));
Console.WriteLine($"Result: {boom.Message}");
Console.WriteLine();

Console.WriteLine("The exception was logged and converted to a failed result by the outermost decorator.");

namespace Decorators
{
    /// <summary>Command that can succeed, fail validation, or throw.</summary>
    public sealed record CreateOrderCommand(string OrderId, decimal Amount) : ICommand;

    /// <summary>Handler: validates, throws for BOOM, otherwise succeeds.</summary>
    public sealed class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand>
    {
        public Task<CommandDispatchResult> HandleAsync(
            CreateOrderCommand command,
            CancellationToken cancellationToken = default)
        {
            if (command.OrderId == "BOOM")
            {
                throw new InvalidOperationException("The order service exploded.");
            }

            return Task.FromResult(
                command.Amount <= 0
                    ? CommandDispatchResult.Fail("Amount must be greater than zero.")
                    : CommandDispatchResult.Ok($"Order '{command.OrderId}' created."));
        }
    }

    /// <summary>Logs dispatch start and completion to the console.</summary>
    public sealed class LoggingCommandDispatcher(ICommandDispatcher inner) : ICommandDispatcher
    {
        public async Task<CommandDispatchResult> DispatchAsync<TCommand>(
            TCommand command,
            CancellationToken cancellationToken = default)
            where TCommand : ICommand
        {
            Console.WriteLine($"[log] -> {typeof(TCommand).Name}");
            var result = await inner.DispatchAsync(command, cancellationToken);
            Console.WriteLine($"[log] <- {typeof(TCommand).Name} success={result.Success}");

            return result;
        }
    }

    /// <summary>Measures elapsed time for each dispatch.</summary>
    public sealed class TimingCommandDispatcher(ICommandDispatcher inner) : ICommandDispatcher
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
                var elapsed = Stopwatch.GetElapsedTime(start);
                Console.WriteLine($"[time] {typeof(TCommand).Name} took {elapsed.TotalMicroseconds:F1} µs");
            }
        }
    }

    /// <summary>Maps unhandled exceptions to a failed result; cancellation is rethrown.</summary>
    public sealed class ExceptionToResultDispatcher(ICommandDispatcher inner) : ICommandDispatcher
    {
        public async Task<CommandDispatchResult> DispatchAsync<TCommand>(
            TCommand command,
            CancellationToken cancellationToken = default)
            where TCommand : ICommand
        {
            try
            {
                return await inner.DispatchAsync(command, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                Console.WriteLine($"[error] {exception.GetType().Name}: {exception.Message}");
                return CommandDispatchResult.FromException(exception);
            }
        }
    }
}
