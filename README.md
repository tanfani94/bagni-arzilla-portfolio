# Bagni Arzilla · Management information system

A management information system used by beach club staff to support their operational work. It covers seasonal beach bookings, sports court scheduling, shared customer records and management workflows.

**C# · .NET 10 · ASP.NET Core · Blazor WebAssembly · EF Core · PostgreSQL**

[![Verify domain sample](https://github.com/tanfani94/bagni-arzilla-portfolio/actions/workflows/verify.yml/badge.svg)](https://github.com/tanfani94/bagni-arzilla-portfolio/actions/workflows/verify.yml)

The project originated as the case study for my Computer Engineering bachelor's thesis at the University of Bologna. It continues to evolve through operator use, maintenance and further validation. This portfolio repository presents a runnable selection of the system's domain code and tests, alongside an architecture overview and an engineering case study.

## Start here

| To explore | Open |
| --- | --- |
| Project context and design decisions | [Engineering case study](docs/case-study.md) |
| Overall application structure | [Architecture](docs/architecture.md) |
| Rules that protect a seasonal sheet | [SeasonalSheet.cs](src/Arzilla.Domain/SeasonalSheet.cs) and [its tests](tests/Arzilla.Domain.Tests/SheetDomainTests.cs) |
| Dates and tariff calculation | [Beach.cs](src/Arzilla.Domain/Beach.cs) and [its tests](tests/Arzilla.Domain.Tests/DomainTests.cs) |
| A small executable example | [Console sample](samples/Arzilla.Example/Program.cs) |
| Source provenance and public scope | [Source notes](docs/source-notes.md) |

## Run locally

Install the [.NET SDK](https://dotnet.microsoft.com/download/dotnet/10.0) version specified in [global.json](global.json). From the repository root:

```sh
dotnet restore Arzilla.Portfolio.slnx --locked-mode
dotnet test Arzilla.Portfolio.slnx --no-restore -c Release
dotnet run --project samples/Arzilla.Example --no-restore -c Release
```

The sample uses generated identifiers, fixed dates and illustrative prices. It requires no database, account, Docker installation or environment variables. The initial restore downloads the test dependencies from NuGet.

## Application preview

![Beach layout in the local test environment](docs/images/beach-test-environment.png)

Screenshot from a local test environment on 12 October 2026. The interface is in Italian. This historical preview shows the full application; the runnable code in this repository is the domain sample described above.

## Engineering focus

- Keeping date rules explicit: beach bookings include both end dates; adjacent sports bookings may share a boundary without overlapping.
- Protecting state when a requested change violates a rule.
- Separating domain validation from cross-record consistency and database transactions.
- Defining retry behaviour and testing failures, rather than assuming a successful HTTP response always reaches the user.
- Maintaining a real project through dependency updates, repeatable checks and verified recovery procedures.

## Scope and status

The operational repository, customer data, deployment configuration and access credentials remain private. This public sample has no deployment workflow and cannot access the operational application. It contains no copy of that repository's history.

The system is in operator use, with further operational validation and maintenance ongoing. The [validation notes](docs/validation.md) distinguish tests included here from checks on the complete application and describe the remaining verification work.

Project author: **Andrea Tanfani** · [GitHub profile](https://github.com/tanfani94)
