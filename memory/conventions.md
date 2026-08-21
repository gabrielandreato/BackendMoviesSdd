# Conventions

> **Read-only.** Updated only when the user explicitly asks for it.
> Read this file at the start of every session. Cite rules by ID (e.g. C02) in reviews and PRs.

## Rules

| ID | Do | Don't | Why |
| --- | --- | --- | --- |
| C01 | Group classes by category: `Services/MovieService.cs`, `Entities/Movie.cs`, `Requests/CreateMovieRequest.cs` | Flat project folders | Every type has a predictable location |
| C02 | Query the database through `IAppDbContext`, declared in `Application` and implemented by `AppDbContext` in `Infra.Data` | Repository classes, or touching the concrete `AppDbContext` from `Application` | No extra indirection over EF Core, and the dependency arrow still points inward |
| C03 | Services return `Result` / `Result<T>` (FluentResults) | `void`, raw entities, or `bool` returns from a service | One uniform success/failure contract across the app |
| C04 | Model input as plain request DTOs, with their rules in a FluentValidation `AbstractValidator<T>` under `Application/Validators` | Data annotations on DTOs, or validation logic written inside the service | Validation is declared at the boundary, entities stay clean |
| C05 | `Result.Fail(...)` for expected failures in a service. An entity may throw when a business rule is broken | `throw` from a service for not-found or invalid input | Predictable responses, not exceptions |
| C06 | `Guid` for every entity identifier | `int` identity columns | Ids are safe to generate client-side and to expose |
| C07 | Business rules and invariants live in the entity — it is the core domain | Business rules inside a service. Also: input-shape checks (required, lengths, ranges) inside the entity — those belong to the validator (C04) | Rich but concise domain model: the entity carries what the business means, not input plumbing |
| C08 | Keep `Domain` framework-free | EF Core, ASP.NET or any infrastructure reference in `Domain` | The core stays testable and portable |
| C09 | Map entities with `IEntityTypeConfiguration<T>`, one per entity | Data annotations on entities (they belong to request DTOs, C04) | Persistence concerns stay in `Infra.Data` |
| C10 | Change the schema through a migration | Manual edits to the database | Schema history is reproducible |
| C11 | Map `Result` to HTTP only in the `Api` result filter; declare a non-default success code with `[ResultStatus(...)]` on the action | Status-code decisions inside services or controllers | Transport rules stay in one place |
| C12 | Register dependencies in `Infra.Ioc` extension classes | `services.Add...` scattered in `Program.cs` | Wiring is centralized and reviewable |
| C13 | Suffix async methods with `Async` and accept a `CancellationToken` | Fire-and-forget or blocking calls (`.Result`, `.Wait()`) | Cancellation flows end-to-end |
| C14 | One public type per file, named after the file; nullable enabled | `TODO`, `TBD`, stubs or placeholder code committed | Code is complete and navigable |
| C15 | Write Domain and Application code test-first (Red → Green → Refactor) | Tests written after the fact to match the implementation | Tests describe the contract, not the code |
| C16 | Document the feature under `spec/` with the `sdd` skill before implementing | Starting to code from a chat description | Implementation traces back to an approved spec |
| C17 | Layers: `Domain` inner, `Application` middle, `Api` / `Infra.Ioc` / `Infra.Data` outer. Infrastructure is reached through interfaces declared in `Application` | `Application` referencing `Infra.Data` | Dependency arrows always point inward |
| C18 | Expose collections as `IEnumerable<T>` | `List<T>` in a public signature | Callers get a contract, not a mutable structure |
| C19 | Return every paged read as `PagedResult<T>`, ordered deterministically | Returning a bare collection from a paged endpoint | Paging is only correct with a stable sort, and the shape is uniform |
| C20 | Status codes: `200` read and update, `201` create with a `Location` header, `204` delete, `400` invalid input, `404` unknown id | Inventing per-endpoint conventions | The API behaves the same everywhere |
| C21 | Document every action with `[ProducesResponseType]` and XML comments feeding Swagger | Endpoints that appear in Swagger without their real response shapes | Swagger is the contract others read |
| C22 | Reads use `AsNoTracking` and project with `Select` before materializing | Loading full entities only to map them in memory | Only the response fields leave the database |
| C23 | Keep LINQ provider-agnostic (`lower(...) LIKE` over `ILike`, no raw SQL) | Provider-specific operators in a query the tests must run | Queries must translate on the test provider too |
| C24 | Write code, comments, commits and documentation in English | Mixed languages in the repository | One language across the codebase |
| C25 | Commit local development credentials (`appsettings.Development.json`, `.env.example`) | Treating them as secrets, or adding secret-manager ceremony | Study project, local-only values, never production |
| C26 | Execute tasks through the `develop` skill: implementor writes, verifier validates, orchestrator gates | Marking a task done from your own reading of the code | Only verifier evidence closes a validation item |

## Tests

- `Domain.Tests` — entities and rules, no mocks.
- `Application.Tests` — services against a `TestApplicationDbContext` helper: a real `DbContext` declared in the test project, implementing `IAppDbContext` over the EF Core in-memory provider, with a uniquely named database per instance. It is a fake, not a mock, so the async operators and `SaveChangesAsync` behave for real; Moq covers every other collaborator.
- `Integration.Tests` — `WebApplicationFactory` with the EF Core in-memory provider; one test per status code per endpoint, no real database.
- Assertions use the built-in xUnit `Assert` only — no fluent assertion library.
- Arrange / Act / Assert, one behavior per test.
- Coverage ≥ 85% on Domain and Application classes.
