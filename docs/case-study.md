# Engineering case study

## Context

Bagni Arzilla is a management information system used by beach club staff to support their operational work. Operator use, maintenance and further validation guide its continued development.

The project originated as the case study for a bachelor's thesis in Computer Engineering at the University of Bologna. That academic origin provides context for the engineering process; the system's current purpose is to support the operators' work.

The system brings together beach resource assignments, sports court bookings and shared customer records. Its management records include agreed prices, payments, seasonal services and renewals. It does not provide fiscal accounting or a public customer booking portal.

This portfolio follows the path from domain analysis and requirements to design, implementation and verification. It presents a selected snapshot rather than publishing the operational repository.

## Different bookings need different time rules

A beach assignment occupies a resource over an inclusive date range. An assignment ending on 10 June conflicts with another assignment starting on 10 June. A sports booking uses a time interval: a booking ending at 10:00 can be followed by one starting at 10:00.

The code therefore keeps the two overlap predicates explicit in `BeachRules.Overlaps` and `SportRules.Overlap`. A single generic booking model would hide a meaningful difference between the two workflows.

Beach prices are also different from sports scheduling. `Rate.Calculate` uses reference durations, interpolates between them and applies the defined half-euro rounding rule. The monthly reference depends on the number of days in the starting month. Ambiguous reference durations are rejected; the code does not invent a fallback tariff. Tests cover exact references, month length, interpolation-related rounding and invalid configurations.

## Protecting a seasonal sheet

A seasonal sheet groups a beach situation and its associated customers. If customers are associated, one of them must be the main contact. Removing a customer can affect shore-bed assignments and payment references.

`SeasonalSheet` copies its input collection and exposes a read-only view. A caller cannot silently change membership through a shared mutable array. Before a removal changes membership, the object checks the supplied references and validates the replacement main contact. Failed changes leave membership intact.

The included tests exercise collection aliasing, invalid changes, replacement of the main contact, removal of the final member and references outside the currently visible period. They test observable behaviour instead of relying on access to private fields.

This object alone cannot enforce that a customer belongs to at most one sheet in a season: that rule spans multiple records. The complete application uses persistence-level checks, locking and database constraints. Publishing a domain sample must not imply that these cross-record guarantees are covered by in-memory validation.

## Consistency across an operation

In the complete application, an assignment may create or update several related records. Operational changes, audit entries and retry receipts must succeed together. An audit failure must not leave a partially completed booking.

The application rechecks availability when confirming an operation. It uses transactions and locking where required, and persistent receipts to recognise retries. Client-side state preserves an unresolved command so that a lost response does not become an accidental second booking.

These integration mechanisms are part of the private application. This repository describes their role but does not publish an executable database or HTTP integration example. The runnable tests here establish only the included domain behaviour.

## Architecture and trade-offs

The application is a modular monolith with an ASP.NET Core server, a Blazor WebAssembly client and PostgreSQL. Domain, application services, contracts and persistence adapters have separate responsibilities. A single application and database keep deployment and transaction boundaries manageable for this setting.

The design uses targeted store interfaces instead of introducing a generic repository for every entity. Some cross-record rules and orchestration remain in persistence adapters. The project is not presented as a perfectly isolated domain model, a microservice system or an event-sourced architecture.

The interface evolved during development. The current operational UI is Blazor WebAssembly; Razor retains authentication and host pages. Earlier implementations remain in the private history. This public repository begins with a declared snapshot and does not recreate that history.

## Maintenance after graduation

Maintenance includes dependency updates, locked dependency restoration, automated checks and recovery verification. Before the 5 December 2026 application update, a consistent database backup was restored into a separate local environment and all 33 tables were compared with the source snapshot. A subsequent read-only comparison confirmed preservation of the stored data after the release.

Those checks concern the operational application and remain private. Backup material, customer records and access details are not part of this portfolio. They illustrate that updating the application and restoring a database are separate operations.

## Ongoing engineering work

Automated tests do not establish production readiness. Remote concurrent use, failure recovery under real operating conditions, usability on operators' devices and periodic backup arrangements require continued work. Some renewal and configuration policies also remain explicit open decisions in the private project documentation.

The portfolio does not resolve those questions or introduce additional domain rules.
