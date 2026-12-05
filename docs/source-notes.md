# Source notes and scope

Prepared on 5 December 2026 from application commit `9a22bcba848d069fa519b94c656fcd67ffd3c605`.

This is a selected snapshot of Bagni Arzilla, not a fork containing its development history. The operational repository remains private. The public history records actual portfolio changes from this snapshot onward.

## Included material

- The eight C# files in `src/Arzilla.Domain/` are copied without changes from the application snapshot. The project file, SDK selection and shared build settings are also copied.
- `SheetDomainTests.cs` is copied without changes.
- `DomainTests.cs` omits the infrastructure import and the layout reconstruction test, which requires the full application.
- `SheetServiceDomainTests.cs` extracts the existing pure-domain test class from a file that also contains database tests. The class body is unchanged.
- `SportDomainTests.cs` adapts the existing domain-validation scenario to use local inputs, and adds explicit boundary examples for the two overlap conventions. These additions belong to the portfolio test harness.
- The console example and English portfolio documentation were prepared for this repository. Domain error messages and the application interface remain in Italian.
- The screenshot is an unchanged historical capture from a local test environment on 12 October 2026. It shows no customer names or booking details; the displayed operator account is a test account.

The [source manifest](../SOURCE.json) records file provenance and SHA-256 digests. These are source-file hashes, not database fingerprints. The operational repository's private location is not required to run the sample.

## Excluded material

Customer records, database dumps, account passwords, certificates, environment configuration, hosting identifiers, operational URLs, deployment workflows, private issue logs, thesis archives and downloaded third-party dependencies are not included.

NuGet dependencies are declared and locked; they are downloaded by restore rather than copied into the repository. The public tests run in memory and make no database calls.

The public sample is updated deliberately. It does not track the private application automatically and is not connected to its deployment process.
