# Architecture

This diagram describes the complete management information system used by the operators. Only the domain code and a standalone example are executable in this portfolio repository.

```mermaid
flowchart LR
    Operator[Operator browser]
    Client[Blazor WebAssembly client]
    Web["ASP.NET Core server<br/>HTTP endpoints and authentication"]
    Application["Application services<br/>Use cases and permissions"]
    Domain[Domain objects and rules]
    Infrastructure["Persistence adapters<br/>EF Core and Npgsql"]
    Database[(PostgreSQL)]

    Operator --> Client
    Client -->|HTTP and shared contracts| Web
    Web --> Application
    Application --> Domain
    Application -->|Store interfaces| Infrastructure
    Infrastructure --> Domain
    Infrastructure --> Database
```

Arrows show interactions. They do not represent project-reference direction: store contracts are defined toward the application, and the server composes their infrastructure implementations through dependency injection.

| Component | Responsibility | Included here |
| --- | --- | --- |
| Domain | Entities, value calculations and local invariants | Domain source files |
| Application | Permissions and use-case entry points; contracts for persistence | Description only |
| Infrastructure | Database queries, cross-record checks, transactions, audit and retry receipts | Description only |
| Contracts | Shared request and response types | Description only |
| Web | Authentication, HTTP endpoints and composition | Description only |
| Client | Operational UI, transport and interaction state | Historical screenshot only |

## Boundaries that matter

- The domain project has no dependency on EF Core, HTTP or Blazor.
- Hiding a button in the browser is not authorization. The server and application services enforce permissions.
- A local overlap predicate cannot establish availability against concurrent requests. Availability must be rechecked within the persistence workflow.
- A domain object can protect its membership collection, but cross-sheet uniqueness requires database-level coordination.
- The audit and retry receipt are transactional records in the complete application. Audit is not Event Sourcing.

## Public repository layout

```text
src/Arzilla.Domain/          Domain code copied from the application
tests/Arzilla.Domain.Tests/  Selected and adapted domain tests
samples/Arzilla.Example/     Small console demonstration
docs/                       Case study, scope and validation notes
.github/workflows/          Build and unit-test checks only
```

There is no deployment configuration, database connection or operational endpoint in this sample.
