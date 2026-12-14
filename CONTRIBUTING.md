# Contributing to SharpDispatch

Thanks for your interest in improving SharpDispatch! This project follows the
[.NET Foundation Code of Conduct](CODE_OF_CONDUCT.md).

## Prerequisites

- .NET 11 SDK (`11.0.x`) — `dotnet --version` must report 11.x
- Git
- Optional: an IDE with C# 15 support (Visual Studio 2026, VS Code + C# Dev Kit)

## Build and test

```bash
dotnet restore SharpDispatch.slnx
dotnet build SharpDispatch.slnx -c Release
dotnet test SharpDispatch.slnx -c Release
```

The build treats warnings as errors and enables nullable reference types. Run the examples to
smoke-test the public API:

```bash
dotnet run --project examples/ConsoleQuickStart -c Release
dotnet run --project examples/CSharp15Features -c Release
dotnet run --project examples/HighPerformance -c Release
```

## What to work on

- Issues labelled `good first issue` or `help wanted`
- Bug reports with a minimal reproduction
- Documentation improvements
- Performance work — include before/after measurements (BenchmarkDotNet or the
  `HighPerformance` probe) and keep the hot path allocation-free

## Design principles

- Zero allocations on the hot path for singleton handlers
- Native AOT and trimming safe by default; no runtime reflection in public code paths
- No new runtime dependencies — the package is dependency-free on .NET 11
- Align behaviour across `ServiceProviderCommandDispatcher`, `OptimizedCommandDispatcher` and
  `InMemoryCommandDispatcher`
- Public API must have XML documentation and tests
- Target .NET 11 / C# 15, nullable enabled, warnings as errors

## Pull requests

1. Fork the repository and branch from `master` (`feature/...`, `fix/...`, `docs/...`).
2. Add or update tests for every behaviour change; update docs and `CHANGELOG.md`.
3. Run `dotnet build` and `dotnet test` locally; CI and the SonarCloud quality gate must pass.
4. Keep pull requests focused and describe the problem, the approach and the trade-offs.
5. Conventional commit messages are appreciated (`feat:`, `fix:`, `docs:`, `perf:`, `ci:`).
6. A maintainer review and at least one approval are required before merging.

## Licensing and CLA

- Contributions are licensed under the [MIT License](LICENSE).
- After the project joins the .NET Foundation, contributors must sign the .NET Foundation CLA;
  the CLA bot will be enabled during onboarding. Until then, by submitting a contribution you
  confirm that it is your original work and license it under MIT.
- Third-party code must be MIT-compatible and documented in
  [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

## Security

Do not report vulnerabilities in public issues. See [SECURITY.md](SECURITY.md) for the private
reporting process.

## Governance

Maintainer roles, decision making and the release process are described in
[GOVERNANCE.md](GOVERNANCE.md).
