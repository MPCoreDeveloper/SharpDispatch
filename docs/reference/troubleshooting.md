# Troubleshooting

## "No handler registered for command 'X'."

The dispatcher could not find `ICommandHandler<X>`.

- Check that the command type passed to `DispatchAsync` is the **exact** type the handler
  implements. `DispatchAsync<ICommand>(concrete)` looks for `ICommandHandler<ICommand>`, not the
  concrete handler.
- Register the handler before building the provider:
  `services.AddCommandHandler<X, XHandler>()` or `cfg.AddHandler<X, XHandler>()`.
- With the scan-based `AddOptimizedCommandDispatcher()`, call it **after** all handler
  registrations; the dispatcher scans the service collection when it is constructed.
- For `InMemoryCommandDispatcher`, call `RegisterHandler` first. The last registration for a type
  wins.
- In trimmed/AOT builds, ensure the handler type is preserved; the builder path does this
  naturally.

## `InvalidOperationException` while resolving a handler

The optimized dispatcher resolves singleton handlers at startup with
`GetRequiredService<ICommandHandler<T>>()`. A failure means the descriptor is missing or its
dependencies cannot be resolved. Run with `ValidateOnBuild = true` and `ValidateScopes = true` in
development to get a precise error.

## Scoped handler behaves like a singleton / disposed DbContext

`ICommandDispatcher` is registered as a singleton and resolves from the root provider. A scoped
handler then becomes a captive dependency. Use a scope-aware dispatcher or register the dispatcher
as scoped — see [Dependency injection](../guides/dependency-injection.md).

## `TryDecorate` does nothing

- It is a **try**: if no registration for `TService` exists yet, it is a no-op. Register the
  dispatcher first.
- It decorates the **last** registration. If you registered `ICommandDispatcher` twice, only the
  last one is wrapped.
- `TDecorator` must have a constructor that accepts `TService`; other arguments are resolved from
  DI.

## AOT/trimming warnings (IL2xxx/IL3xxx)

The scan-based `AddOptimizedCommandDispatcher()` and `TryDecorate` use runtime reflection and are
annotated `RequiresDynamicCode`/`RequiresUnreferencedCode`.

- Replace the scan-based overload with the builder overload.
- Replace `TryDecorate` with a manual factory registration.
- Keep handler types referenced explicitly through `cfg.AddHandler<TCommand, THandler>()`.
- Test with `dotnet publish -c Release -r win-x64 -p:PublishAot=true`.

## Compilation errors for `union`, `closed`, `with(...)`

These are C# 15 features. Ensure:

- the project targets `net11.0`;
- `<LangVersion>15.0</LangVersion>` (or the .NET 11 SDK default);
- `with(...)` is the first element and the target is not an array/span;
- a `closed` base is not combined with `sealed` or an explicit `abstract`.

## `NU5017: Cannot create a package that has no dependencies nor content`

The package has an empty symbol package. SharpDispatch sets `IncludeSymbols=false` because its PDB
is embedded; if you fork the project, either keep that setting or switch to portable PDBs and
publish a real `.snupkg`.

## Cancellation surprises

The dispatchers throw `OperationCanceledException` **before** calling the handler when the token is
already cancelled. Do not catch it and return `Fail` unless you explicitly want to hide
cancellation from callers.

## High dispatch overhead

- Use `AddOptimizedCommandDispatcher(cfg => ...)`.
- Register stateless handlers as singletons.
- Remove unnecessary decorators or move logging to `Debug` and guard with `IsEnabled`.
- Avoid transient handlers in hot loops.
- Measure with `examples/HighPerformance` or BenchmarkDotNet; do not infer from Debug builds.

## Struct command still boxes

The non-boxing path requires the optimized dispatcher and the generic type parameter to be the
struct itself. Avoid casting the command to `object`/`ICommand` before dispatching. `InMemory` and
`ServiceProvider` dispatchers store handlers in a dictionary keyed by `Type` and can box.

## Package restore failures on .NET 10

SharpDispatch 2.x is `net11.0` only. Either upgrade the app to .NET 11 or stay on SharpDispatch
1.x. Runtime Async and C# 15 require the .NET 11 SDK/runtime.

## Still stuck?

Open an issue with a minimal reproduction, the SharpDispatch version, `dotnet --version`, the
target framework and the full exception/stack trace. For security issues use the private process
in [SECURITY.md](../../SECURITY.md).
