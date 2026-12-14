# SharpDispatch examples

Seven runnable console/ASP.NET projects. All target `net11.0`; run them from the repository root.

| Example | What it teaches | Run |
|---|---|---|
| [`ConsoleQuickStart`](ConsoleQuickStart/Program.cs) | Minimal end-to-end: define, register and dispatch; `InMemoryCommandDispatcher` for tests | `dotnet run --project examples/ConsoleQuickStart` |
| [`MinimalApi`](MinimalApi/Program.cs) | ASP.NET Core minimal API, CQRS read/write split, logging decorator via `TryDecorate` | `dotnet run --project examples/MinimalApi` |
| [`HighPerformance`](HighPerformance/Program.cs) | Optimized dispatcher, struct commands and a latency probe | `dotnet run --project examples/HighPerformance -c Release` |
| [`CSharp15Features`](CSharp15Features/Program.cs) | Union types, closed hierarchies, collection-expression arguments, extension indexers, labeled break | `dotnet run --project examples/CSharp15Features -c Release` |
| [`ScopedHandlers`](ScopedHandlers/Program.cs) | Scoped handlers without captive dependencies (scope per dispatch) | `dotnet run --project examples/ScopedHandlers -c Release` |
| [`Decorators`](Decorators/Program.cs) | Logging, timing and exception-mapping decorators, ordering, `TryDecorate` | `dotnet run --project examples/Decorators -c Release` |
| [`NativeAot`](NativeAot/Program.cs) | AOT-safe `CommandDispatcherBuilder` registration and `PublishAot` | `dotnet run --project examples/NativeAot -c Release` |

## Guidance

- Start with `ConsoleQuickStart`; then read the [manual](../docs/manual/README.md) or the
  [guides](../docs/README.md).
- `MinimalApi` requires no extra packages: ASP.NET Core provides DI and logging.
- `NativeAot` publishes with `dotnet publish examples/NativeAot -c Release -r win-x64`; the
  regular build stays fast and does not need the AOT toolchain.
- Performance numbers from `HighPerformance` are a rough probe, not a benchmark. Use
  BenchmarkDotNet for publishable results.

## Build everything

```bash
dotnet build SharpDispatch.slnx -c Release
dotnet test SharpDispatch.slnx -c Release
```
