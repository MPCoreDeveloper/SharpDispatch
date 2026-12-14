// =============================================================================
// CSharp15Features — how SharpDispatch benefits from C# 15 on .NET 11.
//
//   1. union types                      — a closed set of commands, dispatched exhaustively
//   2. closed hierarchies               — exhaustive order states without a default arm
//   3. collection-expression arguments  — pre-sized List<T> / arrays
//   4. extension indexers               — index, range and list-pattern support added
//                                         from the outside, without touching the type
//   5. labeled break                    — abort a nested batch schedule in one step
//
// Run with:  dotnet run --project examples/CSharp15Features -c Release
// =============================================================================

using Microsoft.Extensions.DependencyInjection;
using SharpDispatch;
using CSharp15Features;

// ---- 1. Build the optimized, AOT-safe dispatcher ---------------------------
var services = new ServiceCollection();
services.AddOptimizedCommandDispatcher(cfg =>
{
    cfg.AddHandler<CreateOrderCommand, CreateOrderCommandHandler>();
    cfg.AddHandler<CancelOrderCommand, CancelOrderCommandHandler>();
});

using var provider = services.BuildServiceProvider();
var dispatcher = provider.GetRequiredService<ICommandDispatcher>();

// ---- 2. union types --------------------------------------------------------
// CommandBatch is exactly one of two command types; the compiler checks the
// switch below for exhaustiveness.
CommandBatch command = new CreateOrderCommand("ORD-1001", 49.99m);
Console.WriteLine((await DispatchAsync(dispatcher, command)).Message);

command = new CancelOrderCommand("ORD-1001");
Console.WriteLine((await DispatchAsync(dispatcher, command)).Message);

// ---- 3. closed hierarchies -------------------------------------------------
// OrderStatus can only be derived inside this assembly, so Describe needs no
// default arm.
OrderStatus status = new Confirmed("ops-team");
Console.WriteLine($"Status: {Describe(status)}");

// ---- 4. collection-expression arguments ------------------------------------
// Pre-size the schedule instead of growing it one day at a time.
CommandBatch[][] schedule =
[
    [new CreateOrderCommand("ORD-2001", 10m), new CreateOrderCommand("ORD-2002", 20m)],
    [new CreateOrderCommand("ORD-2003", -5m), new CancelOrderCommand("ORD-2001")],
];

DispatchLog log = new([with(capacity: 8)]);

// ---- 5. labeled break ------------------------------------------------------
// A failed command aborts every remaining day, not just the inner loop.
dayLoop:
for (var day = 0; day < schedule.Length; day++)
{
    Console.WriteLine($"Day {day + 1}");

    foreach (var batchCommand in schedule[day])
    {
        var result = await DispatchAsync(dispatcher, batchCommand);
        log.Add(result.Message ?? "(no message)");
        Console.WriteLine($"  {result.Message}");

        if (result.IsFailure)
        {
            Console.WriteLine("Stopping the schedule: validation failed.");
            break dayLoop;
        }
    }
}

// ---- 4 (continued). extension indexers ------------------------------------
// DispatchLog has no indexer of its own; the extension block supplies Count,
// this[int] and Slice, which enables ^1, ranges and list patterns.
Console.WriteLine();
Console.WriteLine($"Entries          : {log.Count}");
Console.WriteLine($"Last entry       : {log[^1]}");
Console.WriteLine($"First day entries: {log[0..2].Count}");
var firstEntryIsOrder2001 = log is [var first, ..]
    && first.Contains("ORD-2001", StringComparison.Ordinal);
Console.WriteLine($"First entry kept : {firstEntryIsOrder2001}");

static Task<CommandDispatchResult> DispatchAsync(ICommandDispatcher dispatcher, CommandBatch batch)
    => batch switch
    {
        CreateOrderCommand create => dispatcher.DispatchAsync(create),
        CancelOrderCommand cancel => dispatcher.DispatchAsync(cancel),
    };

static string Describe(OrderStatus status)
    => status switch
    {
        Awaiting => "awaiting confirmation",
        Confirmed confirmed => $"confirmed by {confirmed.Actor}",
        Cancelled cancelled => $"cancelled: {cancelled.Reason}",
    };

// =============================================================================
// Domain types (kept in one file for readability).
// =============================================================================

namespace CSharp15Features
{
    /// <summary>Command: create an order.</summary>
    public sealed record CreateOrderCommand(string OrderId, decimal Amount) : ICommand;

    /// <summary>Command: cancel an order.</summary>
    public sealed record CancelOrderCommand(string OrderId) : ICommand;

    /// <summary>
    /// C# 15 union: a batch entry is exactly one of the two command shapes.
    /// Case types convert implicitly, and switches over the union are checked for
    /// exhaustiveness.
    /// </summary>
    public union CommandBatch(CreateOrderCommand, CancelOrderCommand);

    /// <summary>Handler for <see cref="CreateOrderCommand"/>.</summary>
    public sealed class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand>
    {
        public Task<CommandDispatchResult> HandleAsync(
            CreateOrderCommand command,
            CancellationToken cancellationToken = default)
            => Task.FromResult(
                command.Amount <= 0
                    ? CommandDispatchResult.Fail(
                        $"Order '{command.OrderId}' rejected: amount must be positive.")
                    : CommandDispatchResult.Ok($"Order '{command.OrderId}' created."));
    }

    /// <summary>Handler for <see cref="CancelOrderCommand"/>.</summary>
    public sealed class CancelOrderCommandHandler : ICommandHandler<CancelOrderCommand>
    {
        public Task<CommandDispatchResult> HandleAsync(
            CancelOrderCommand command,
            CancellationToken cancellationToken = default)
            => Task.FromResult(CommandDispatchResult.Ok($"Order '{command.OrderId}' cancelled."));
    }

    /// <summary>
    /// C# 15 closed hierarchy: every order state is declared here, so switches
    /// over <see cref="OrderStatus"/> are exhaustive without a discard arm.
    /// </summary>
    public closed record class OrderStatus;

    /// <summary>The order is awaiting confirmation.</summary>
    public sealed record class Awaiting : OrderStatus;

    /// <summary>The order was confirmed by an actor.</summary>
    public sealed record class Confirmed(string Actor) : OrderStatus;

    /// <summary>The order was cancelled with a reason.</summary>
    public sealed record class Cancelled(string Reason) : OrderStatus;

    /// <summary>
    /// Append-only dispatch log. It deliberately defines no indexing members;
    /// the extension block below adds them.
    /// </summary>
    public sealed class DispatchLog(List<string> entries)
    {
        /// <summary>Gets the recorded messages.</summary>
        public IReadOnlyList<string> Entries { get; } = entries;

        /// <summary>Appends a message.</summary>
        /// <param name="message">Message to record.</param>
        public void Add(string message) => entries.Add(message);
    }

    /// <summary>
    /// C# 15 extension indexers: supplies Count, an integer indexer and Slice so
    /// <see cref="DispatchLog"/> supports <c>^1</c>, ranges and list patterns
    /// without changing the type itself.
    /// </summary>
    public static class DispatchLogExtensions
    {
        /// <summary>Defines indexing members for dispatch logs.</summary>
        /// <param name="log">The log being indexed.</param>
        extension(DispatchLog log)
        {
            /// <summary>Gets the number of recorded messages.</summary>
            public int Count => log.Entries.Count;

            /// <summary>Gets the message at <paramref name="index"/>.</summary>
            /// <param name="index">Zero-based position.</param>
            public string this[int index] => log.Entries[index];

            /// <summary>Gets a range of recorded messages.</summary>
            /// <param name="start">First position.</param>
            /// <param name="length">Number of messages.</param>
            public DispatchLog Slice(int start, int length)
            {
                List<string> slice = [with(capacity: length)];

                for (var i = start; i < start + length; i++)
                {
                    slice.Add(log.Entries[i]);
                }

                return new DispatchLog(slice);
            }
        }
    }
}
