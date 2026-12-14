# Changelog

All notable changes to **SharpDispatch** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- **.NET Foundation donation-readiness package**: `CODE_OF_CONDUCT.md` (adopts the .NET
  Foundation CoC), `CONTRIBUTING.md`, `GOVERNANCE.md`, `MAINTAINERS.md`, `SECURITY.md`,
  `ROADMAP.md`, `TRADEMARKS.md`, `THIRD-PARTY-NOTICES.md` and a filled `DONATION.md`
  application dossier with eligibility evidence.
- GitHub community and security files: bug/feature issue forms, PR template, `CODEOWNERS`,
  Dependabot (NuGet + Actions), an explicit CodeQL workflow for C# and GitHub Actions,
  Discussions and private vulnerability reporting.
- `global.json` pins the .NET 11 SDK (`11.0.100`, `rollForward: latestFeature`); all projects
  now treat warnings as errors.
- README badges for CI, SonarCloud quality gate and NuGet downloads, plus a governance and
  community section. Copyright headers consolidated to a single holder (MIT, no
  "All rights reserved").
- GitHub Actions pinned to full commit SHAs (Sonar `S7637`) across all workflows.
- **Documentation reorganized** into logical folders: `docs/getting-started/`, `docs/guides/`,
  `docs/reference/`, `docs/manual/`, `docs/examples/` and `docs/archive/` (legacy 1.x packaging
  and branding documents). Links, solution layout and NuGet README updated.
- **New guides**: dependency injection/lifetimes, error handling, testing, decorators,
  performance, C# 15, troubleshooting and the 1.x → 2.0 migration guide.
- **New examples**: `ScopedHandlers`, `Decorators` and `NativeAot`, plus a consolidated
  [`examples/README.md`](examples/README.md) index (seven runnable projects).
- **PDF manual**: a 43-page `docs/manual/SharpDispatch-Manual.pdf` with logo cover, clickable
  table of contents and all chapters, generated from Markdown by
  [`tools/build_manual.py`](tools/build_manual.py) / [`tools/build-manual.ps1`](tools/build-manual.ps1)
  using headless Edge/Chrome.

## [2.0.0] - 2026-12-14

### Changed

- **Target framework is now `net11.0` only** (was `net10.0;net11.0`). The library
  is compiled with **C# 15** (`LangVersion` 15.0) and **Runtime Async**
  (`Features=runtime-async=on`). Consumers need the .NET 11 SDK/runtime; use
  SharpDispatch 1.x when you still target .NET 10.
- **Zero NuGet package dependencies.** On .NET 11,
  `Microsoft.Extensions.DependencyInjection.Abstractions` ships in the
  `Microsoft.NETCore.App` shared framework, so the explicit `PackageReference`
  was removed (NU1510). `Microsoft.SourceLink.GitHub` was updated to **11.0.101**.
- Shared build settings (TFM, `LangVersion`, Runtime Async, nullable) moved to
  `Directory.Build.props`; every library, test and example project inherits them.
- Test/example packages updated: `Microsoft.Extensions.DependencyInjection`
  **11.0.1**, `Microsoft.NET.Test.Sdk` **18.13.0**.
- CI and NuGet publishing workflows now use the .NET 11 SDK (`11.0.x`).
- NuGet publishing uses **Trusted Publishing (OIDC)**: the workflow requests a
  short-lived API key through `NuGet/login@v1` (`id-token: write`) instead of a
  long-lived `NUGET_API_KEY` secret.
- Documentation (README, NuGet README, docs, branding) rewritten for .NET 11 /
  C# 15 and the new example.

### Added

- **C# 15 in the library**: `CommandDispatcherBuilder` pre-sizes its internal
  entry list with a collection-expression argument (`[with(capacity: 4)]`).
- **`examples/CSharp15Features`** — a runnable console app that combines:
  - `union` types for a closed command set with an exhaustive `switch`,
  - `closed` hierarchies for exhaustive order states,
  - collection-expression arguments for pre-sized buffers,
  - extension indexers (`Count`, `this[int]`, `Slice`) enabling `^1`, ranges and
    list patterns on a type that has no indexer,
  - labeled `break` to abort nested batch loops.
- **`CSharp15LanguageFeatureTests`** — five new tests (48 total) that compile and
  verify those language features in a SharpDispatch scenario.

### Fixed

- Generated assembly info is enabled again: `AssemblyVersion` / `FileVersion`
  are now stamped as **2.0.0.0**. Previously the DLL reported `0.0.0.0` because
  generated assembly info was disabled without a manual `AssemblyInfo` file.

### Removed

- `net10.0` target. Use SharpDispatch 1.x for .NET 10.

## [1.0.2] - 2026-09-08

### Added

- **`CommandDispatchResult` enhancements** (backwards compatible):
  - `IsSuccess` / `IsFailure` convenience properties.
  - `FromException(Exception)` factory for converting caught exceptions into a
    failed result.
- **`AddCommandHandler<TCommand, THandler>(ServiceLifetime)`** — new overload
  that registers handlers with an explicit lifetime (previously always singleton).
- **`InMemoryCommandDispatcher`** conveniences:
  - Delegate registration overloads:
    `RegisterHandler<TCommand>(Func<TCommand, CancellationToken, Task<CommandDispatchResult>>)`
    and `RegisterHandler<TCommand>(Func<TCommand, Task<CommandDispatchResult>>)`.
  - `HandlerCount` property and `ContainsHandler<TCommand>()` method.
- **`TryDecorate<TService, TDecorator>()`** DI extension — wraps the current
  service registration with a decorator (no-op when unregistered, preserves the
  original lifetime). Makes the documented decorator/logging pattern first-class.
- **Test suite** (`tests/SharpDispatch.Tests`, xUnit, 43 tests) covering all
  dispatchers, lifetimes, registration helpers, decoration and results.
- **Runnable examples**:
  - `examples/ConsoleQuickStart` — minimal end-to-end usage.
  - `examples/MinimalApi` — ASP.NET Core minimal API with a logging decorator.
  - `examples/HighPerformance` — optimized dispatcher with struct commands.
- **Structured documentation** under `docs/` (getting started, dispatcher guide,
  advanced patterns, Native AOT guide, API reference) and this changelog.

### Changed

- Package references updated to the latest stable versions:
  - `Microsoft.Extensions.DependencyInjection.Abstractions` 10.0.9 → **10.0.11**
  - `Microsoft.SourceLink.GitHub` 10.0.300 → **10.0.400**
- CI workflow now builds the whole solution and runs the test suite.
- README / NuGet README: corrected the decorator example (now uses
  `TryDecorate`), clarified scoped-handler semantics, added links to docs and
  examples.

### Fixed

- README "Chained Dispatchers" example referenced a non-existent
  `services.Decorate<T, T>()` API; the pattern now uses `TryDecorate`.
- Misleading "zero-copy `ReadOnlySpan<T>` in commands" claim removed
  (spans are ref structs and cannot be stored on commands).

## [1.0.1] - 2026

### Changed

- SourceLink integration (`Microsoft.SourceLink.GitHub`), embedded sources and
  deterministic build settings for step-into debugging on NuGet.org.
- Package metadata, release notes and documentation refresh.

## [1.0.0] - 2026

### Added

- Initial release of SharpDispatch:
  - `ICommand`, `ICommandHandler<TCommand>`, `ICommandDispatcher`,
    `CommandDispatchResult`.
  - `ServiceProviderCommandDispatcher`, `OptimizedCommandDispatcher`,
    `InMemoryCommandDispatcher` and the reflection-free `CommandDispatcherBuilder`.
  - `DispatchServiceCollectionExtensions` (`AddCommandHandler`,
    `AddCommandDispatcher`, `AddOptimizedCommandDispatcher`).
  - Target: .NET 10 (C# 14), Native AOT-ready.
