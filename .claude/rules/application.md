---
paths:
  - "src/Application/**/*.cs"
---

# Application layer rules (use cases & orchestration)

The Implementor agent must follow these constraints non-negotiably when touching this layer.

## 1. Isolation and Dependencies (Dependency Rule)
- This project references **`Domain`** and the **`Microsoft.EntityFrameworkCore`** package. Nothing else from the solution.
- It is strictly forbidden to reference `Infra.Data`, `Infra.Ioc`, or `Api`. Anything the layer needs from the outside is declared here as an interface and implemented in an outer layer.
- No presentation types ever appear here: no `HttpContext`, no `IActionResult`, no status codes, no attributes from ASP.NET.

## 2. Orchestration, not Business Rules
- A service validates the request, loads, delegates to the entity, and persists. Calculations and state transitions belong to the Domain.
- **Forbidden:** assigning entity properties from a service (`movie.Title = request.Title`). Call the entity's own method (`movie.Update(...)`).
- A conditional expressing a business rule inside a service is an architectural violation, not a shortcut.
- **Input validation belongs here**, not to the Domain: one FluentValidation `AbstractValidator<T>` per request DTO in `Application/Validators`. The service validates the request before acting and returns `Result.Fail(new ValidationError(...))` when it fails.

## 3. Data Access
- The database is reached **only** through `IAppDbContext`, declared in `Application/Interfaces` and exposing just the `DbSet<T>` properties and `SaveChangesAsync` the services actually use.
- **No repository classes** and no reference to the concrete `AppDbContext`. The interface is what keeps the dependency arrow pointing inward.
- Reads use `AsNoTracking` and project with `Select` into a response DTO before materializing; the update path loads the tracked entity because it must change.
- Keep LINQ provider-agnostic — `lower(...) LIKE` instead of `EF.Functions.ILike`, and never raw SQL. The same query must translate on the provider used by the tests.
- Paged reads return `PagedResult<T>`, always with a deterministic sort, and count the total in a separate query.

## 4. Result Flow
- Every public service method returns `Result` or `Result<T>` (FluentResults). Never `void`, never a bare entity, never a `bool` meaning "it worked".
- Expected failures are `Result.Fail(...)` carrying a typed error (`NotFoundError`, and its siblings). **Never `throw`** for a not-found resource or invalid input.
- The layer never decides an HTTP status code. It states what happened; the `Api` translates it.

## 5. Contracts
- Input is a request DTO in `Application/Requests`, plain and attribute-free; its rules live in the matching validator in `Application/Validators`.
- Output is a response DTO in `Application/Responses`. An entity is never returned to the caller.
- Public signatures expose `IEnumerable<T>`; `List<T>` stays a local implementation detail.
- One public type per file, in the folder of its category — `Services/`, `Requests/`, `Responses/`, `Validators/`, `Interfaces/`, `Errors/`.

## 6. Asynchrony
- Every method touching the database is `async`, suffixed with `Async`, and accepts a `CancellationToken` that is passed down to every EF Core call.
- `.Result`, `.Wait()`, and `async void` are forbidden.

## 7. Tests
- Application code is written test-first: Red → Green → Refactor.
- The database is substituted by `TestApplicationDbContext`, a real `DbContext` declared in the test project implementing `IAppDbContext` over the EF Core in-memory provider, with a uniquely named database per instance. Moq covers every other collaborator.
- Assertions use the built-in xUnit `Assert` only, one behavior per test.
