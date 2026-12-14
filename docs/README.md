# SharpDispatch documentation

SharpDispatch is a lightweight, high-performance CQRS **command dispatching** library for
.NET 11, compiled with C# 15 and Runtime Async. Dispatch commands. Nothing else.

## Start here

| Document | What it covers |
|---|---|
| **[Complete manual (PDF)](manual/SharpDispatch-Manual.pdf)** | The full 40+ page guide with cover, table of contents and every chapter |
| [Getting Started](getting-started/README.md) | Install, define commands/handlers, register and dispatch |
| [Examples](examples/README.md) | Seven runnable projects, from quick start to Native AOT |
| [Dispatchers](guides/dispatchers.md) | The three dispatchers — when to use which |

## Guides

| Guide | What it covers |
|---|---|
| [Dispatchers](guides/dispatchers.md) | `ServiceProvider`, `Optimized` and `InMemory` dispatchers; decorators |
| [Dependency injection](guides/dependency-injection.md) | Lifetimes, scoped handlers, captive dependencies, scope-aware dispatch |
| [Error handling](guides/error-handling.md) | `CommandDispatchResult`, exceptions, cancellation, validation |
| [Testing](guides/testing.md) | In-memory dispatch, fakes, DI lifetime tests, struct commands |
| [Decorators](guides/decorators.md) | Logging, metrics, exception mapping, ordering, AOT notes |
| [Performance](guides/performance.md) | Hot-path cost model, struct commands, Runtime Async, benchmarking |
| [Native AOT](guides/native-aot.md) | Reflection-free registration, trimming, `PublishAot` |
| [C# 15](guides/csharp15.md) | Unions, closed hierarchies, collection-expression arguments, extension indexers |
| [Advanced patterns](guides/advanced-patterns.md) | Bulk data, scoping, chaining commands, testing recipes |

## Reference

| Document | What it covers |
|---|---|
| [API reference](reference/api-reference.md) | Every public type and member |
| [Troubleshooting](reference/troubleshooting.md) | Common errors, AOT warnings, packaging, performance |
| [Migration 1.x → 2.0](reference/migration-1x-to-2x.md) | Platform baseline, behaviour changes, step-by-step upgrade |

## Project

| Document | What it covers |
|---|---|
| [Contributing](../CONTRIBUTING.md) | Build/tests, design principles, PR and CLA process |
| [Governance](../GOVERNANCE.md) | Roles, decision making, releases and maintainers |
| [Maintainers](../MAINTAINERS.md) | Project lead and committers |
| [Security](../SECURITY.md) | Supported versions and private vulnerability reporting |
| [Code of Conduct](../CODE_OF_CONDUCT.md) | .NET Foundation Code of Conduct |
| [Roadmap](../ROADMAP.md) | Planned work and non-goals |
| [Trademarks](../TRADEMARKS.md) | Name and logo usage |
| [Third-party notices](../THIRD-PARTY-NOTICES.md) | Dependency licenses |
| [Donation readiness](../DONATION.md) | .NET Foundation application dossier |

## Manual (PDF)

The PDF is generated from these Markdown sources with
[`tools/build_manual.py`](../tools/build_manual.py):

```bash
python -m pip install -r tools/requirements-manual.txt
./tools/build-manual.ps1
```

Output: [`manual/SharpDispatch-Manual.pdf`](manual/SharpDispatch-Manual.pdf). See the
[manual README](manual/README.md) for the chapter list and editing instructions.

## Repository layout

```text
src/SharpDispatch/              The library
tests/SharpDispatch.Tests/      xUnit test suite (48 tests)
examples/                       Seven runnable projects
docs/getting-started/           First steps
docs/guides/                    Task-oriented guides
docs/reference/                 API reference, troubleshooting, migration
docs/manual/                    Manual sources and generated PDF
docs/examples/                  Examples index
docs/archive/                   Historical 1.x packaging and branding docs
tools/                          Manual/PDF build tooling
```

Historical documents are kept in [`archive/`](archive/README.md); they may describe the 1.x
repository layout and are not maintained.
