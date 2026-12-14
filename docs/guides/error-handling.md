# Error handling, results and cancellation

SharpDispatch distinguishes three outcomes: a handled failure, an unhandled exception, and
cancellation. Treating them differently keeps your API honest.

## CommandDispatchResult

`CommandDispatchResult` is a `readonly record struct`:

```csharp
public readonly record struct CommandDispatchResult(bool Success, string? Message)
{
    public bool IsSuccess => Success;
    public bool IsFailure => !Success;

    public static CommandDispatchResult Ok(string? message = null) => new(true, message);
    public static CommandDispatchResult Fail(string message) => new(false, message);
    public static CommandDispatchResult FromException(Exception exception) => ...;
}
```

Use `Fail` for expected, business-level rejections (validation, conflicts, not found). Use
exceptions for unexpected failures (bugs, infrastructure outages). The dispatcher itself returns
`Fail("No handler registered for command '...'.")` when no handler is registered.

## Handler pattern

```csharp
public sealed class CreateOrderCommandHandler(IOrderRepository repository)
    : ICommandHandler<CreateOrderCommand>
{
    public Task<CommandDispatchResult> HandleAsync(
        CreateOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Amount <= 0)
        {
            return Task.FromResult(
                CommandDispatchResult.Fail("Amount must be greater than zero."));
        }

        repository.Save(new Order(command.OrderId, command.Amount));
        return Task.FromResult(CommandDispatchResult.Ok($"Order '{command.OrderId}' created."));
    }
}
```

Return `Task.FromResult(...)` for synchronous handlers: it allocates nothing on the completed path
and is recognised as an intrinsic by the .NET 11 JIT.

## Exceptions

Handler exceptions are not caught by the dispatchers — they propagate to the caller. That is
intentional: you keep stack traces and can use middleware, `try/catch` or a decorator to map
them. A decorator keeps handlers clean:

```csharp
public sealed class ExceptionToResultDispatcher(ICommandDispatcher inner, ILogger<ExceptionToResultDispatcher> logger)
    : ICommandDispatcher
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
            throw; // cancellation is not a business failure
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception dispatching {Command}", typeof(TCommand).Name);
            return CommandDispatchResult.FromException(ex);
        }
    }
}
```

Register it with `TryDecorate` (see [Decorators](decorators.md)):

```csharp
services.AddCommandDispatcher();
services.TryDecorate<ICommandDispatcher, ExceptionToResultDispatcher>();
```

> Only map exceptions to results at a boundary where losing the exception is acceptable. For
> libraries and APIs, logging plus a generic message is usually better than leaking
> `exception.Message` to clients.

## Cancellation

All dispatch methods accept a `CancellationToken`. The dispatchers call
`ThrowIfCancellationRequested()` before resolving or invoking a handler, so a cancelled token
throws `OperationCanceledException` and the handler is never called.

- Pass `HttpContext.RequestAborted` in ASP.NET Core.
- Pass the token through to repositories and `Task.Delay`/`WaitAsync` calls.
- Do not convert `OperationCanceledException` into `Fail` unless your domain explicitly wants
  that; clients need to distinguish cancellation from a rejected command.

## Result handling at the edge

```csharp
var result = await dispatcher.DispatchAsync(command, HttpContext.RequestAborted);

return result switch
{
    { IsSuccess: true } => Results.Ok(result),
    { Message: var message } => Results.BadRequest(message),
};
```

Keep `CommandDispatchResult` at the application boundary; map it to `ProblemDetails`, a union or
your own response type as needed.

## Validation

Validation can live in the handler, in a decorator, or in a FluentValidation-style pipeline. A
minimal decorator that runs validators before the handler keeps handlers focused:

```csharp
public interface ICommandValidator<in TCommand> where TCommand : ICommand
{
    CommandDispatchResult? Validate(TCommand command);
}
```

Resolve the validator in the handler or a decorator and return `Fail` on the first violation.
Whatever you choose, make the failure messages actionable and stable; they are part of your API.
