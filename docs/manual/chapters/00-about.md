# About this manual

SharpDispatch is a lightweight, high-performance **CQRS command dispatching** library for
.NET 11. It provides three dispatchers, an AOT-safe registration builder, a dependency-injection
integration and a zero-allocation hot path — and nothing else. No event sourcing, no message
broker, no persistence.

This manual is the complete, task-oriented guide to the library. It is generated from the same
Markdown sources as the online documentation, so the PDF and the repository never drift apart.

## Who this is for

- **Application developers** adding command dispatch to an ASP.NET Core, worker or console app.
- **Library authors** who need a tiny, dependency-free dispatcher with predictable performance.
- **Teams migrating** from SharpDispatch 1.x or evaluating SharpDispatch for .NET 11.
- **Contributors** who want to understand the design before changing it.

## What you need

- .NET 11 SDK (`11.0.x`); the library targets `net11.0` only.
- Basic knowledge of C#, `async`/`await` and dependency injection.
- Optional: an IDE with C# 15 support.

## How to read it

Start with [Getting Started](../../getting-started/README.md), then choose a dispatcher and read the
lifetime, error-handling and testing chapters. The API reference and troubleshooting chapters are
lookup material. Every chapter ends with links to runnable examples where relevant.

Code samples are complete enough to paste into a project. Where an API is discussed, the exact
signature is shown. All samples compile against SharpDispatch 2.0.0 on .NET 11.

## Conventions

- **Commands** are immutable request objects implementing `ICommand`.
- **Handlers** implement `ICommandHandler<TCommand>`.
- Business rejections return `CommandDispatchResult.Fail(...)`; unexpected failures throw.
- "Hot path" means the code executed per dispatch after startup.
- `net11.0`, C# 15 and Runtime Async are assumed unless stated otherwise.

## Source, license and support

- Repository: <https://github.com/MPCoreDeveloper/SharpDispatch>
- Package: <https://www.nuget.org/packages/SharpDispatch>
- License: MIT — see the repository `LICENSE`.
- Questions: GitHub Discussions. Bugs: GitHub Issues (templates provided).
- Security: private vulnerability reporting (see `SECURITY.md`).
