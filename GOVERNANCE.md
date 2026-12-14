# Governance

This document describes how the SharpDispatch project is governed. The project is currently
maintained by MPCoreDeveloper and is preparing an application to join the .NET Foundation. It is
**not yet** a .NET Foundation member project; this document will be updated during onboarding.

## Roles

| Role | Responsibilities |
|---|---|
| Contributor | Reports issues, proposes changes, submits pull requests, reviews code |
| Reviewer | Contributor with a track record of high-quality reviews; may approve pull requests |
| Maintainer | Merge rights, release authority, security response, project direction |
| Project Lead | Primary contact for the community and the .NET Foundation; breaks ties |

Current maintainers are listed in [MAINTAINERS.md](MAINTAINERS.md).

## Decision making

- **Lazy consensus** is the default: a proposal is accepted if no maintainer objects within the
  comment period (7 days for normal changes, 14 days for governance changes).
- **Significant changes** (public API breaks, new abstractions, licensing/governance changes)
  require a design issue/RFC with a written rationale and a 7-day comment period.
- If consensus cannot be reached, maintainers vote; a simple majority decides and the Project
  Lead breaks ties.
- Security fixes may be handled privately and merged quickly, then documented.

## Contribution and review

- All changes, including maintainer changes, go through pull requests.
- CI (build, tests, SonarCloud quality gate, CodeQL) must be green.
- One maintainer approval is required; the author cannot approve their own pull request.
- Behaviour changes require tests and a `CHANGELOG.md` entry.

## Maintainer lifecycle

- **Appointment**: sustained, high-quality contributions over at least three months, nomination
  by a maintainer, lazy consensus of existing maintainers, and 2FA enabled on GitHub.
- **Emeritus**: a maintainer inactive for six months may be moved to emeritus status after a
  ping; they can return by request.
- **Removal**: for Code of Conduct violations, repeated security negligence, or inactivity per
  the process above. Removal requires consensus of the remaining maintainers.

## Releases

- Semantic Versioning (`MAJOR.MINOR.PATCH`); pre-releases use suffixes such as `-rc.1`.
- Releases are cut from `master`, documented in `CHANGELOG.md`, and tagged `v<version>`.
- A tag triggers the publish workflow: build, tests, package, and NuGet Trusted Publishing (OIDC).
- Supported versions and security policy are documented in [SECURITY.md](SECURITY.md).

## Code of Conduct

The project adopts and enforces the [.NET Foundation Code of Conduct](CODE_OF_CONDUCT.md).
Maintainers are responsible for enforcement and must recuse themselves from cases involving
themselves.

## Trademarks

Project name and logo usage is described in [TRADEMARKS.md](TRADEMARKS.md). Upon donation, the
trademark handling option selected in the .NET Foundation CLA applies.

## Relationship with the .NET Foundation

If the application is accepted, the project will:

- adopt the .NET Foundation CLA for contributions (CLA bot enabled during onboarding);
- follow the .NET Foundation Code of Conduct and project onboarding requirements;
- transfer or license the agreed intellectual property and trademarks per the signed CLA;
- keep technical decision making with the project maintainers, within .NET Foundation policies.

## Amendments

Changes to this document require a pull request, a 14-day comment period, and approval by at
least two-thirds of the maintainers.
