# Third-party notices

SharpDispatch contains no third-party source code. The table below lists the build, test and
example dependencies and their licenses. All are permissive OSI-approved licenses compatible
with the project's MIT license and with .NET Foundation requirements.

## Runtime

| Component | License | Notes |
|---|---|---|
| `Microsoft.Extensions.DependencyInjection.Abstractions` | MIT | Ships in the .NET 11 shared framework; no NuGet dependency |

## Build and packaging

| Component | License | Purpose |
|---|---|---|
| `Microsoft.SourceLink.GitHub` | MIT | Source Link integration (build only) |
| .NET SDK 11 | MIT | Compiler, MSBuild, analyzers, CodeQL/CI tooling |

## Tests and examples

| Component | License | Purpose |
|---|---|---|
| `Microsoft.NET.Test.Sdk` | MIT | Test host |
| `xunit` (`xunit.core`, `xunit.assert`) | Apache-2.0 | Test framework |
| `xunit.runner.visualstudio` | Apache-2.0 | Test adapter |
| `Microsoft.Extensions.DependencyInjection` | MIT | DI container in tests/examples |

## License texts

- MIT: <https://opensource.org/license/mit>
- Apache-2.0: <https://www.apache.org/licenses/LICENSE-2.0>

If you believe a notice is missing or incorrect, please open an issue.
