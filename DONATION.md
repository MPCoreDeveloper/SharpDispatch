# .NET Foundation donation readiness

> **Status: prepared, not yet submitted.** This document contains the project facts, draft
> application answers and remaining human/legal steps for donating SharpDispatch to the
> [.NET Foundation](https://dotnetfoundation.org). Applying requires the copyright holder's
> legal name, signatories and email addresses, a DocuSign CLA, and a board review — those
> steps cannot be completed from the repository alone.

Official process and forms:

- Onboarding guide: <https://github.com/dotnet-foundation/projects/blob/main/new-projects.md>
- Eligibility criteria: <https://github.com/dotnet-foundation/projects#eligibility-criteria>
- License compatibility guide: <https://github.com/dotnet-foundation/projects/blob/main/license-compatibility-guide.md>
- Application issue: <https://github.com/dotnet-foundation/projects/issues/new?assignees=&labels=project+application&template=application.yml&title=Issue%3A+New+.NET+Foundation+Project+Application>

## 1. Project facts

| Field | Value |
|---|---|
| Project | SharpDispatch |
| Description | Zero-dependency, high-performance CQRS command dispatching for .NET 11 with Native AOT support |
| License | MIT ([LICENSE](LICENSE)) |
| Copyright holder | MPCoreDeveloper |
| Repository | <https://github.com/MPCoreDeveloper/SharpDispatch> |
| Package | <https://www.nuget.org/packages/SharpDispatch> (2.0.0) |
| Target framework | `net11.0` (C# 15, Runtime Async) |
| Runtime dependencies | None |
| Tests | 48 (xUnit), build warnings as errors |
| Examples | 4 runnable projects under `examples/` |
| Quality | CI, SonarCloud quality gate OK, CodeQL, Dependabot |
| Security | [SECURITY.md](SECURITY.md), NuGet Trusted Publishing (OIDC), SHA-pinned actions |
| Governance | [GOVERNANCE.md](GOVERNANCE.md), [MAINTAINERS.md](MAINTAINERS.md) |
| Code of Conduct | [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) (.NET Foundation CoC) |

## 2. Draft application answers

These map to the fields in the official `application.yml` issue form.

### 1. General information

- **Project Name:** SharpDispatch
- **License:** MIT
- **Contributor:** MPCoreDeveloper
- **Existing OSS Project?:** Yes
- **Source Code URL:** <https://github.com/MPCoreDeveloper/SharpDispatch>
- **Project Homepage URL:** <https://github.com/MPCoreDeveloper/SharpDispatch#readme>
- **Project Transfer Signatories:** _to be completed privately_ — full legal name and email of
  each signatory (typically the top 1–5 contributors with substantial contributions). Do not
  post email addresses publicly; send them to <contact@dotnetfoundation.org> referencing the
  application issue.

### 2. Description

- **≤140-character summary:** `Zero-dependency, high-performance CQRS command dispatching for .NET 11 with Native AOT support.`
- **What are you hoping from the foundation:** A neutral, durable home for the project;
  CLA and legal support; help growing a contributor community; optional code signing and
  project promotion. The project keeps its technical scope: command dispatch only.

### 3. Project governance

- **Project Lead:** MPCoreDeveloper (name and email to be provided privately)
- **GitHub:** <https://github.com/MPCoreDeveloper>
- **Committers:** `@MPCoreDeveloper` (write access)
- **Discord IDs:** _optional, to be provided if maintainers join Discord_
- **Governance model:** lazy consensus with a 7-day RFC window for significant changes;
  maintainer vote with the Project Lead breaking ties; all changes via pull request with CI and
  one maintainer approval. New maintainers require sustained contributions, nomination and
  consensus. Full text: [GOVERNANCE.md](GOVERNANCE.md).
- **CLA in place:** No. The project will adopt the .NET Foundation CLA and enable the CLA bot
  during onboarding.
- **CLA notification alias:** _to be provided privately_
- **Transfer model:** **Contribution** recommended (project retains copyright and grants the
  .NET Foundation a broad license). Choose **Assignment** instead if the owner wants to transfer
  copyright ownership outright.

### 4. Repository layout

- Standard .NET layout: `src/`, `tests/`, `examples/`, `docs/`, solution (`SharpDispatch.slnx`),
  `Directory.Build.props`, `global.json`, and CI under `.github/workflows/`.
- The build is the official build: `dotnet restore/build/test/pack` produces the same artifacts
  as the published package (deterministic builds, SourceLink, embedded PDB).
- **Planned changes:** none required. Onboarding may rename `examples/` to `samples/` if the
  foundation prefers, and will update copyright headers to `.NET Foundation and Contributors`
  after the CLA is signed.

## 3. Eligibility criteria — evidence

| Criterion | Evidence in this repository |
|---|---|
| Built on .NET / creates ecosystem value | `net11.0` library, C# 15, Runtime Async |
| Source code publicly available at no charge | Public GitHub repository, MIT ([LICENSE](LICENSE)) |
| Discoverable and publicly accessible | <https://github.com/MPCoreDeveloper/SharpDispatch> |
| Build script produces the official artifacts | `dotnet restore/build/test/pack`; `.github/workflows/publish-nuget.yml` |
| Reproducible build settings | `Deterministic=true`, `ContinuousIntegrationBuild`, `global.json`, `Directory.Build.props` |
| Source Link | `Microsoft.SourceLink.GitHub`, `PublishRepositoryUrl=true` |
| Embedded PDB / symbol package | `DebugType=embedded`; no `.snupkg` (empty symbols would be rejected — see csproj comment) |
| Code signing | Not yet; will adopt .NET Foundation Authenticode signing after onboarding |
| Organization 2FA | To be confirmed/enabled on the GitHub account during onboarding |
| Permissive mandatory dependencies | None at runtime; build/test packages are MIT/Apache-2.0 ([THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)) |
| Committers willing to adopt CLA | Yes ([CONTRIBUTING.md](CONTRIBUTING.md), [DONATION.md](DONATION.md)) |
| Copyright ownership documented | [LICENSE](LICENSE) (MIT, MPCoreDeveloper); file headers cleaned to a single holder; transfer model documented below |
| Public issue tracker | GitHub Issues with bug/feature forms under `.github/ISSUE_TEMPLATE/` |
| Published Security Policy | [SECURITY.md](SECURITY.md) |
| Home page with status and purpose | [README.md](README.md) |
| Public communication channel | GitHub Issues and Discussions |
| Adheres to and enforces .NET Foundation CoC | [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md), [GOVERNANCE.md](GOVERNANCE.md) |
| Public documentation location | [`docs/`](docs/README.md) and README |

## 4. Security and quality posture

- CI: restore, Release build with warnings as errors, 48 tests, pack on every push/PR.
- SonarCloud quality gate: **OK** (0 open issues, security rating 1).
- CodeQL code scanning and Dependabot alerts/updates enabled.
- NuGet publishing uses Trusted Publishing (OIDC) with a short-lived API key; no long-lived
  secret. Third-party actions are pinned to commit SHAs.
- Package: deterministic, SourceLink + embedded PDB, XML docs, MIT license expression, README
  and icon included.

## 5. Activity snapshot (2026-12-14)

| Metric | Value |
|---|---|
| Repository created | 2026-04-14 |
| Commits on `master` | 19 |
| Contributors | 2 |
| Stars / forks / watchers | 0 / 0 / 0 |
| NuGet downloads (all versions) | 5,251 |
| Releases / tags | `V1.0.2`, `v2.0.0` |
| Latest package | 2.0.0 (2026-12-14) |
| Branches | `master`, `release/v2.0.0` |

GitHub engagement is still early-stage while NuGet adoption is growing. Per the application
guidance, the project may be onboarded at **Seed** level and re-evaluated quarterly.

> These metrics are a point-in-time snapshot. Refresh them immediately before submitting the
> application (stars, forks, contributors, commits, issues/PRs and download counts).

## 6. Remaining steps (require the owner)

1. **Decide** the transfer model (Contribution or Assignment) and trademark option
   (Licensed by default, or Disclaimed).
2. **Collect signatories**: legal names and email addresses (top 1–5 contributors) and a CLA
   notification alias. Keep these out of the public issue; email them to
   <contact@dotnetfoundation.org>.
3. **Submit** the application issue using the official template above.
4. Answer Project Committee questions; the Board reviews applications monthly.
5. **Sign** the CLA via DocuSign after approval.
6. Complete onboarding: CLA bot, mailing list, Slack/Discord, project list, README/website
   updates, copyright headers, and project layout confirmation.
7. **Transfer assets**: NuGet package ownership to the Foundation (or its designated owner);
   re-create the Trusted Publishing policy under the new owner; update package authors.
8. Optional foundation services: Authenticode code signing, project promotion, maintainer
   Discord roles.

## 7. Known gaps and decisions

- Signatory names/emails and the CLA alias are intentionally not in this public repository.
- A trademark clearance search for "SharpDispatch" has not been performed; the name is claimed
  as an unregistered mark (see [TRADEMARKS.md](TRADEMARKS.md)).
- 2FA status of the GitHub account must be confirmed during onboarding.
- NuGet ownership transfer and the trusted-publishing policy owner change happen after the CLA.
- Code signing is not configured yet; it is a .NET Foundation onboarding benefit.
- Copyright remains with MPCoreDeveloper until the CLA is signed; headers are **not** changed
  to the Foundation pre-emptively.

## 8. Repository readiness checklist

- [x] MIT license with a single, clear copyright holder
- [x] README with purpose, status, usage, docs, examples and badges
- [x] Code of Conduct (.NET Foundation / Contributor Covenant) linked from README
- [x] CONTRIBUTING with build/test, design principles, PR and CLA guidance
- [x] GOVERNANCE and MAINTAINERS with roles, decision making and release process
- [x] SECURITY policy with private reporting and response targets
- [x] ROADMAP, TRADEMARKS and THIRD-PARTY-NOTICES
- [x] Issue/PR templates, CODEOWNERS, Dependabot, CodeQL, SHA-pinned actions
- [x] CI, tests, SonarCloud gate, deterministic/SourceLink build
- [x] NuGet Trusted Publishing (OIDC) with no long-lived secret
- [x] This donation dossier with draft application answers and evidence

