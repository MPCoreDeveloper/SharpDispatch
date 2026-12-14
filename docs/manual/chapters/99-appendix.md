# Appendix

## Runnable examples

| Example | Focus |
|---|---|
| `ConsoleQuickStart` | Minimal end-to-end flow and in-memory testing |
| `MinimalApi` | ASP.NET Core minimal API with a logging decorator |
| `HighPerformance` | Optimized dispatcher, struct commands, latency probe |
| `CSharp15Features` | Unions, closed hierarchies, collection-expression arguments, extension indexers, labeled break |
| `ScopedHandlers` | Scope-per-dispatch pattern for scoped handlers |
| `Decorators` | Logging, timing and exception-mapping decorators |
| `NativeAot` | AOT-safe builder registration and `PublishAot` |

Run any example from the repository root:

```bash
dotnet run --project examples/ConsoleQuickStart -c Release
dotnet run --project examples/HighPerformance -c Release
dotnet run --project examples/NativeAot -c Release
```

## Project policies

| Document | Purpose |
|---|---|
| `README.md` | Overview, quick start, feature matrix |
| `CONTRIBUTING.md` | Build, tests, pull requests, CLA |
| `CODE_OF_CONDUCT.md` | .NET Foundation Code of Conduct |
| `GOVERNANCE.md` | Roles, decisions, releases, maintainers |
| `SECURITY.md` | Supported versions and private reporting |
| `ROADMAP.md` | Planned work and non-goals |
| `THIRD-PARTY-NOTICES.md` | Dependency licenses |
| `DONATION.md` | .NET Foundation application dossier |

## Glossary

- **Command** — an immutable request to perform one action.
- **Handler** — the class that executes a command and returns `CommandDispatchResult`.
- **Dispatcher** — resolves/executes the handler for a command type.
- **Optimized dispatcher** — pre-wired invoker table with singleton handler delegates.
- **Invoker** — internal typed wrapper that calls a handler without per-call reflection.
- **Scan-based registration** — reflection-based discovery of handlers; not AOT-safe.
- **Builder-based registration** — explicit `AddHandler<TCommand, THandler>()`; AOT-safe.
- **Decorator** — an `ICommandDispatcher` wrapper adding logging, metrics, validation, etc.
- **Runtime Async** — .NET 11 runtime-managed async/await (`runtime-async=on`).
- **Captive dependency** — a scoped service captured by a singleton; see the DI chapter.

## Further reading

- .NET dependency injection: <https://learn.microsoft.com/dotnet/core/extensions/dependency-injection>
- Native AOT: <https://learn.microsoft.com/dotnet/core/deploying/native-aot>
- Runtime Async: <https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/runtime-async>
- C# 15: <https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15>
- .NET Foundation project onboarding:
  <https://github.com/dotnet-foundation/projects>

## License

SharpDispatch is licensed under the MIT License. Copyright (c) 2026 MPCoreDeveloper.
See the repository `LICENSE` for the full text.
