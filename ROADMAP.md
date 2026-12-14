# Roadmap

SharpDispatch is a lightweight CQRS command dispatching library. The roadmap is intentionally
small so the project stays fast, dependency-free and easy to audit. Priorities may change based
on community feedback; open an issue or discussion to influence it.

## Current status

- **2.0.0** — .NET 11 only, C# 15, Runtime Async (`runtime-async=on`), zero NuGet dependencies.
- Three dispatchers (`ServiceProviderCommandDispatcher`, `OptimizedCommandDispatcher`,
  `InMemoryCommandDispatcher`), AOT-safe `CommandDispatcherBuilder`, decorator helper,
  48 tests, four runnable examples.

## Near term (2.x)

- Publish BenchmarkDotNet baselines for dispatch overhead and allocations
- Raise test coverage and add mutation/edge-case tests (null commands, lifetimes, decorators)
- Add a scoped dispatcher option that resolves handlers from the current DI scope
- Improve diagnostics (missing-handler messages, optional logging hooks without new dependencies)
- Keep documentation and examples in sync with each release

## Medium term

- Evaluate a source generator for reflection-free handler registration and compile-time
  validation (must remain AOT-safe and dependency-free)
- Evaluate analyzers that catch missing handlers or lifetime mistakes at build time
- Explore result/union modelling for dispatch outcomes without breaking the existing
  `CommandDispatchResult` API

## Long term

- .NET Foundation onboarding: CLA bot, project listing, code signing, trademark handling
- OpenSSF Scorecard and supply-chain hardening (SLSA provenance when feasible)

## Non-goals

- Event sourcing, sagas, message brokers or persistence — SharpDispatch dispatches commands only
- Runtime dependencies beyond the .NET shared framework
- Breaking changes outside major versions

## Release cadence

Patch releases as needed, minor releases roughly quarterly, majors only for breaking changes.
Every release is tagged `v<version>` and published through the OIDC workflow.
