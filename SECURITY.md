# Security Policy

## Supported versions

| Version | Supported | Notes |
|---|---|---|
| 2.x | ✅ | Current line; security fixes and patch releases |
| 1.x | ❌ | Superseded; please upgrade to 2.x |

SharpDispatch 2.x targets `net11.0` only.

## Reporting a vulnerability

**Please do not open a public issue for security problems.**

1. Prefer GitHub private vulnerability reporting:
   <https://github.com/MPCoreDeveloper/SharpDispatch/security/advisories/new>
2. If you cannot use GitHub, contact the maintainers listed in [MAINTAINERS.md](MAINTAINERS.md)
   through a direct GitHub message that references a security report.

Please include:

- the affected version and target framework,
- a minimal reproduction (code or repository),
- an impact assessment and, if possible, a suggested remediation.

Remove secrets, tokens and personal data from reports and logs.

## Response targets

- Acknowledgement: within 3 business days
- Initial assessment and severity (CVSS): within 10 business days
- Fix or documented mitigation: target 30 days for high/critical, 90 days for other issues
- Advisory: published through GitHub Security Advisories once a fix is available

## Scope

In scope: the SharpDispatch library source, build and packaging configuration, CI workflows and
the supply chain (NuGet package, SourceLink and embedded PDB configuration).

Out of scope: vulnerabilities in the .NET runtime, `Microsoft.Extensions.*`, xUnit or other
dependencies — report those upstream. Issues that require a compromised machine or account,
social engineering, or that only affect unsupported versions are out of scope.

## Safe harbour

Good-faith security research is welcome. We will not pursue legal action for research that stays
within this policy, avoids privacy violations, data destruction and service disruption, and is
disclosed privately before publication.

## Hardening

- GitHub Actions with least-privilege permissions and SHA-pinned third-party actions
- NuGet Trusted Publishing (OIDC) — no long-lived NuGet API key
- Dependabot alerts and updates; CodeQL code scanning
- SonarCloud quality gate; deterministic builds; embedded PDB + SourceLink
