# Conventions

> **Read-only.** Updated only when the user explicitly asks for it.
> Read this file at the start of every session. Cite rules by ID (e.g. C02) in reviews and PRs.

## Rules

| ID | Do | Don't | Why |
| --- | --- | --- | --- |
| C01 | Group classes by category: `Services/MovieService.cs`, `Entities/Movie.cs`, `Requests/CreateMovieRequest.cs` | Flat project folders | Every type has a predictable location |
| C02 | Inject and use `AppDbContext` directly in the service | `IMovieRepository` / repository classes | EF Core already is the data abstraction; no extra indirection |
| C03 | Services return `Result` / `Result<T>` (FluentResults) | `void`, raw entities, or `bool` returns from a service | One uniform success/failure contract across the app |
| C04 | Model input as request DTOs with data annotations (`[Required]`, `[MaxLength(...)]`) | Binding a controller straight to an entity | Validation is declared at the boundary, entities stay clean |
| C05 | `Result.Fail(...)` for expected failures | `throw` for not-found or invalid input | Predictable responses, not exceptions |
| C06 | `Guid` for every entity identifier | `int` identity columns | Ids are safe to generate client-side and to expose |
| C07 | Put logic and invariants in the entity | Business rules inside a service | Rich domain model; the service only orchestrates |
| C08 | Keep `Domain` framework-free | EF Core, ASP.NET or any infrastructure reference in `Domain` | The core stays testable and portable |
| C09 | Map entities with `IEntityTypeConfiguration<T>`, one per entity | Data annotations on entities (they belong to request DTOs, C04) | Persistence concerns stay in `Infra.Data` |
| C10 | Change the schema through a migration | Manual edits to the database | Schema history is reproducible |
| C11 | Map `Result` to HTTP only in the `Api` middleware | Status-code decisions inside services | Transport rules stay in one place |
| C12 | Register dependencies in `Infra.Ioc` extension classes | `services.Add...` scattered in `Program.cs` | Wiring is centralized and reviewable |
| C13 | Suffix async methods with `Async` and accept a `CancellationToken` | Fire-and-forget or blocking calls (`.Result`, `.Wait()`) | Cancellation flows end-to-end |
| C14 | One public type per file, named after the file; nullable enabled | `TODO`, `TBD`, stubs or placeholder code committed | Code is complete and navigable |
| C15 | Write Domain and Application code test-first (Red → Green → Refactor) | Tests written after the fact to match the implementation | Tests describe the contract, not the code |
| C16 | Document the feature under `spec/` with the `sdd` skill before implementing | Starting to code from a chat description | Implementation traces back to an approved spec |

## Tests

- `Domain.Tests` — entities and rules, no mocks.
- `Application.Tests` — services against an in-memory EF Core provider (SQLite in-memory preferred); Moq covers the remaining collaborators, never `DbContext` itself.
- `Integration.Tests` — API plus a real PostgreSQL database.
- Arrange / Act / Assert, one behavior per test.
