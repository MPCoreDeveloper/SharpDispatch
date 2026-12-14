# C# 15 and .NET 11

SharpDispatch 2.x targets `net11.0` and is compiled with **C# 15**. This chapter shows the language
features the project uses and how you can apply them in your own commands and handlers.

## Union types

A union represents a value that is exactly one of a fixed set of case types:

```csharp
public sealed record CreateOrderCommand(string OrderId, decimal Amount) : ICommand;
public sealed record CancelOrderCommand(string OrderId) : ICommand;

public union OrderCommand(CreateOrderCommand, CancelOrderCommand);
```

Case types convert implicitly and switches are checked for exhaustiveness:

```csharp
static Task<CommandDispatchResult> DispatchAsync(
    ICommandDispatcher dispatcher,
    OrderCommand command)
    => command switch
    {
        CreateOrderCommand create => dispatcher.DispatchAsync(create),
        CancelOrderCommand cancel => dispatcher.DispatchAsync(cancel),
    };
```

Use a union when a value must be one of a closed set of shapes — for example a batch of command
types. Do not replace `CommandDispatchResult` with a union in existing code: it would break the
`Success`/`Message`/`IsSuccess` API and value equality.

Unions can be generic and include structs, interfaces, nullable types and other unions, for
example `public union Option<T>(None, Some<T>);`.

## Closed hierarchies

`closed` makes a class implicitly abstract and restricts direct subtypes to the declaring
assembly, enabling exhaustive switches:

```csharp
public closed record class OrderStatus;
public sealed record class Awaiting : OrderStatus;
public sealed record class Confirmed(string Actor) : OrderStatus;
public sealed record class Cancelled(string Reason) : OrderStatus;

static string Describe(OrderStatus status) => status switch
{
    Awaiting => "awaiting confirmation",
    Confirmed confirmed => $"confirmed by {confirmed.Actor}",
    Cancelled cancelled => $"cancelled: {cancelled.Reason}",
};
```

Use closed hierarchies for domain states, job states or message kinds where the set must not grow
outside your assembly. For a nullable closed type, add a `null` arm to keep the switch exhaustive.

## Collection-expression arguments

C# 15 lets a collection expression pass constructor/factory arguments:

```csharp
List<string> names = [with(capacity: 128), .. existingNames];
HashSet<string> set = [with(StringComparer.OrdinalIgnoreCase), "Hello", "HELLO"];
```

`with(...)` must be the first element, is not supported for arrays or spans, and does not
influence overload resolution or element type inference. SharpDispatch uses it to pre-size
`CommandDispatcherBuilder`'s entry list.

## Extension indexers

C# 14 introduced extension blocks; C# 15 adds indexers. Together they can add indexing, ranges
and list patterns to a type you do not own:

```csharp
public static class DispatchLogExtensions
{
    extension(DispatchLog log)
    {
        public int Count => log.Entries.Count;
        public string this[int index] => log.Entries[index];
        public DispatchLog Slice(int start, int length) => ...;
    }
}

var last = log[^1];
var firstTwo = log[0..2];
var matches = log is ["first", .., "last"];
```

Extension indexers are not used for string/array element access and do not work inside expression
trees.

## Labeled break and continue

Label the target loop and jump out of nested loops without `goto`:

```csharp
dayLoop:
for (var day = 0; day < schedule.Length; day++)
{
    foreach (var command in schedule[day])
    {
        if ((await DispatchAsync(dispatcher, command)).IsFailure)
        {
            break dayLoop; // leaves both loops
        }
    }
}
```

`continue dayLoop;` restarts the labeled iteration.

## Runtime Async

The library and examples enable Runtime Async (`<Features>runtime-async=on</Features>`). On
.NET 11 this no longer requires preview features; the runtime and BCL are built with it. Benefits:
cleaner live stack traces, smaller async state machines, better AOT/ReadyToRun behaviour and
JIT-intrinsic task factories. You can opt out per project with `<UseRuntimeAsync>false</UseRuntimeAsync>`.

## Memory safety preview

C# 15 also starts an `unsafe` redesign (pointer relaxations, `unsafe(expression)`, `safe` members)
behind `<LangVersion>preview</LangVersion>` and the updated memory-safety feature flag.
SharpDispatch does not use unsafe code; enable it only if you have a specific need and understand
the audit model.

## See it running

[`examples/CSharp15Features`](../../examples/CSharp15Features/Program.cs) combines unions, closed
hierarchies, collection-expression arguments, extension indexers and labeled break in one
SharpDispatch app:

```bash
dotnet run --project examples/CSharp15Features -c Release
```
