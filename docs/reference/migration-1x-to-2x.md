# Migrating from SharpDispatch 1.x to 2.0

SharpDispatch 2.0 is a **major** release because it raises the platform baseline. The public API is
otherwise unchanged, so most applications only need to retarget and rebuild.

## Breaking changes

| Area | 1.x | 2.0 |
|---|---|---|
| Target framework | `net10.0;net11.0` | `net11.0` only |
| SDK | .NET 10 SDK | .NET 11 SDK |
| Language | C# 14 / C# 15 preview | C# 15 |
| Runtime dependencies | `Microsoft.Extensions.DependencyInjection.Abstractions` package | None (shared framework) |
| Runtime Async | opt-in preview | enabled via `runtime-async=on` |
| Symbol package | `.snupkg` | embedded PDB, no `.snupkg` |
| Assembly version | `0.0.0.0` regression in 1.1 RC | `2.0.0.0` |

The dispatcher and handler contracts are unchanged: `ICommand`, `ICommandHandler<T>`,
`ICommandDispatcher`, `CommandDispatchResult`, `AddCommandHandler`, `AddCommandDispatcher`,
`AddOptimizedCommandDispatcher`, `TryDecorate`, `InMemoryCommandDispatcher` and
`CommandDispatcherBuilder` keep their signatures.

## Step-by-step

1. **Install the .NET 11 SDK** and verify:

   ```bash
   dotnet --version   # 11.x
   ```

2. **Retarget your application** to `net11.0`:

   ```xml
   <PropertyGroup>
     <TargetFramework>net11.0</TargetFramework>
   </PropertyGroup>
   ```

3. **Update the package**:

   ```bash
   dotnet add package SharpDispatch --version 2.0.0
   ```

4. **Remove workarounds** that are no longer needed:
   - the explicit `Microsoft.Extensions.DependencyInjection.Abstractions` package reference
     (it now ships in the shared framework);
   - conditional `LangVersion`/`Features` properties for net10 vs net11;
   - custom `.snupkg` publishing steps.

5. **Rebuild and test**:

   ```bash
   dotnet build -c Release
   dotnet test -c Release
   ```

6. **Re-run Native AOT/trimming validation** if you publish AOT. The builder overload remains the
   safe path; the scan-based overload and `TryDecorate` still require dynamic code.

7. **Review JSON/serialization contracts** if you expose `CommandDispatchResult`: the record
   struct shape is unchanged, but the assembly version and TFM changed.

## Behaviour notes

- `OptimizedCommandDispatcher`'s reflection-based invoker creation now throws a descriptive
  `InvalidOperationException` if `Activator.CreateInstance` unexpectedly returns a non-invoker
  (instead of a potential `NullReferenceException`).
- `CommandDispatchResult` value equality, `IsSuccess`/`IsFailure`, `Ok`, `Fail` and
  `FromException` are unchanged.
- Scoped-handler semantics are unchanged: the dispatcher is a singleton, so use a scope-aware
  dispatcher for scoped handlers (see the dependency-injection guide).

## Staying on 1.x

If you must stay on .NET 10, pin SharpDispatch `1.x`. It is not maintained for new features, but the
1.x package remains on NuGet. Plan the upgrade because .NET 10 reaches the end of support before
.NET 11.

## Rolling back

2.0 does not change the wire/API contract. If you hit a platform issue, revert the package to the
latest 1.x version and retarget the app to `net10.0`; no code changes should be required besides
the TFM and package version.
