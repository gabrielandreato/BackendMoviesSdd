# Movie Catalog — Design

## Architecture

Five endpoints, all flowing through the same layers:

```
GET    /api/movies?title=&genre=&page=&pageSize=   → MoviesController → MovieService → IAppDbContext → PostgreSQL
GET    /api/movies/{id}                            → MoviesController → MovieService → IAppDbContext → PostgreSQL
POST   /api/movies                                 → MoviesController → MovieService → IAppDbContext → PostgreSQL
PUT    /api/movies/{id}                            → MoviesController → MovieService → IAppDbContext → PostgreSQL
DELETE /api/movies/{id}                            → MoviesController → MovieService → IAppDbContext → PostgreSQL
```

| Layer | Added in this feature |
| --- | --- |
| `Domain` | `Movie` entity, `MovieGenre` enum |
| `Application` | `IAppDbContext`, `MovieService`, request DTOs, `MovieResponse`, `PagedResult<T>`, error types |
| `Infra.Data` | `AppDbContext` implementing `IAppDbContext`, `MovieConfiguration`, initial migration, `MigrationHostedService` |
| `Infra.Ioc` | Service and DbContext registration extensions |
| `Api` | `MoviesController`, result-to-HTTP filter, exception middleware, Swagger configuration |
| Deployment | `Dockerfile`, `docker-compose.yml`, `.env.example` |
| Documentation | `README.md` at the repository root |

### Layers and dependency direction

```
                 outer:  Api  ·  Infra.Ioc  ·  Infra.Data
                                    │
                 middle:        Application            (interfaces for everything external)
                                    │
                 inner:            Domain
```

```
Api → Infra.Ioc → { Application, Infra.Data }
Infra.Data → Application → Domain
```

- `Application` never references `Infra.Data`. Everything it needs from the infrastructure is declared there as an interface and implemented outside.
- `Infra.Ioc` is the only project that sees both sides, binding `IAppDbContext` to `AppDbContext`.
- `Domain` depends on nothing.

No repository layer: `MovieService` queries the database through `IAppDbContext` (C02), not through repository classes.

## Data Structure

**`Domain/Entities/Movie.cs`**

| Member | Type | Notes |
| --- | --- | --- |
| `Id` | `Guid` | Assigned on construction (C06) |
| `Title` | `string` | Required, max 200 |
| `Synopsis` | `string` | Required, max 2000 |
| `ReleaseYear` | `int` | Between 1888 and the current year plus 5 |
| `DurationInMinutes` | `int` | Greater than zero |
| `Genre` | `MovieGenre` | Exactly one genre per movie |

The entity exposes an `Update(title, synopsis, releaseYear, durationInMinutes, genre)` method that replaces the values. It carries no validation: every write path is validated in the Application layer before it reaches the entity.

**`Domain/Enums/MovieGenre.cs`** — `Action, Adventure, Animation, Comedy, Crime, Documentary, Drama, Family, Fantasy, Horror, Mystery, Romance, ScienceFiction, Thriller, War, Western`.

**`Application/Requests/SearchMoviesRequest.cs`** (C04)

| Field | Type | Annotation |
| --- | --- | --- |
| `Title` | `string?` | `[MaxLength(200)]` |
| `Genre` | `MovieGenre?` | `[EnumDataType(typeof(MovieGenre))]` |
| `Page` | `int` | `[Range(1, int.MaxValue)]`, default `1` |
| `PageSize` | `int` | `[Range(1, 50)]`, default `10` |

`SearchMoviesRequest` is the one exception to C04: it is bound with `[FromQuery]`, and ASP.NET Core's `[ApiController]` already validates data annotations on model-bound parameters and returns `400` automatically, before the action runs. A FluentValidation validator would duplicate that behavior for no benefit. `CreateMovieRequest` and `UpdateMovieRequest`, bound with `[FromBody]`, keep their FluentValidation validators.

**`Application/Requests/CreateMovieRequest.cs`** and **`Application/Requests/UpdateMovieRequest.cs`** — same shape, so the update is a full replacement of the movie data (C04):

| Field | Type | Rule in `CreateMovieRequestValidator` / `UpdateMovieRequestValidator` |
| --- | --- | --- |
| `Title` | `string` | required, at most 200 characters |
| `Synopsis` | `string` | required, at most 2000 characters |
| `ReleaseYear` | `int` | between `1888` and `2100` |
| `DurationInMinutes` | `int` | between `1` and `1000` |
| `Genre` | `MovieGenre` | required, must be a defined `MovieGenre` |

**`Application/Responses/PagedResult.cs`** — `PagedResult<T>` with `Items` (`IEnumerable<T>`), `Page`, `PageSize`, `TotalCount`, `TotalPages`. Generic and reusable by any future paged search.

**`Application/Responses/MovieResponse.cs`** — the single response type for every movie endpoint: `Id`, `Title`, `Synopsis`, `ReleaseYear`, `DurationInMinutes`, `Genre`.

Collections are always exposed as `IEnumerable<T>`; `List<T>` appears only as a local implementation detail.

## Components

- **`Movie`**: holds the movie data and guards its own invariants, on construction and on `Update`.
- **`MovieService`** (C03, C13):
  - `GetAsync(SearchMoviesRequest, CancellationToken)` → `Result<PagedResult<MovieResponse>>`
  - `GetByIdAsync(Guid, CancellationToken)` → `Result<MovieResponse>`
  - `CreateAsync(CreateMovieRequest, CancellationToken)` → `Result<MovieResponse>`
  - `UpdateAsync(Guid, UpdateMovieRequest, CancellationToken)` → `Result<MovieResponse>`
  - `DeleteAsync(Guid, CancellationToken)` → `Result`
- **`NotFoundError`** (`Application/Errors`): FluentResults error returned when the requested movie does not exist (C05).
- **`ValidationError`** (`Application/Errors`): FluentResults error carrying the failures reported by a validator.
- **Request validators** (`Application/Validators`): a FluentValidation `AbstractValidator<T>` for `CreateMovieRequest` and for `UpdateMovieRequest` — the two `[FromBody]` requests. `SearchMoviesRequest` is `[FromQuery]` and uses data annotations instead, validated automatically by `[ApiController]`.
- **`IAppDbContext`** (`Application/Interfaces`): the database contract the Application layer depends on — `DbSet<Movie> Movies { get; }` and `Task<int> SaveChangesAsync(CancellationToken)`. Only what the services actually need is exposed.
- **`AppDbContext`** (`Infra.Data`): the EF Core context, implements `IAppDbContext` and applies the mappings.
- **`MigrationHostedService`** (`Infra.Data`): an `IHostedService` that applies every pending migration when the host starts, only in the Development environment. Registered by `AddInfraData`, so `Program.cs` never references `Infra.Data` or EF Core directly.
- **`MovieConfiguration`**: `IEntityTypeConfiguration<Movie>` mapping table, lengths, and the genre column (C09).
- **`MoviesController`**: binds the request, calls the service, returns the result.
- **`ResultFilter`** (`Api/Middlewares`): converts a `Result` returned by an action into an HTTP response — success `200`, `NotFoundError` `404`, any other error `400`. An action may declare a different success code with `[ResultStatus(...)]`, used by the POST (`201`) and by the DELETE (`204`) (C11).
- **`ExceptionHandlingMiddleware`** (`Api/Middlewares`): last-resort handler turning unexpected exceptions into `500`.
- **`DependencyInjectionExtensions`** (`Infra.Ioc`): `AddApplication()` and `AddInfraData(IConfiguration)` (C12).

### Endpoint contract

| Endpoint | Success | Failures |
| --- | --- | --- |
| `GET /api/movies` | `200` with `PagedResult<MovieResponse>` | `400` invalid filter or paging |
| `GET /api/movies/{id}` | `200` with `MovieResponse` | `404` unknown id |
| `POST /api/movies` | `201` with `MovieResponse` and a `Location` header | `400` invalid body |
| `PUT /api/movies/{id}` | `200` with the updated `MovieResponse` | `400` invalid body, `404` unknown id |
| `DELETE /api/movies/{id}` | `204` with no body | `404` unknown id |

## Dependencies

`Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design`, `FluentResults`, `FluentValidation`, `Swashbuckle.AspNetCore`, `xunit`, `Moq`, `Microsoft.EntityFrameworkCore.InMemory` (Application and Integration test database), `Microsoft.AspNetCore.Mvc.Testing` (integration tests).

## API documentation — Swagger

- Swagger is mandatory: `Swashbuckle.AspNetCore` generates the OpenAPI document, served at `/swagger` and configured as the root page in the Development environment, so `docker compose up` lands the developer on a usable API explorer.
- Every action declares its contract with `[ProducesResponseType]` for each status code listed in the endpoint table, so the generated document shows the real response shapes.
- XML documentation comments are enabled in the `Api` project (`GenerateDocumentationFile`) and fed into Swagger, describing each endpoint and each query parameter.
- `MovieGenre` is published as a string enum in the document, so the available genres are visible and selectable in the UI.

## Deployment — Docker

Docker packaging is the last task of the feature. Day-to-day development runs the API directly on the machine against a local PostgreSQL, so nothing before that task depends on containers.

- **`src/Api/Dockerfile`** — multi-stage build: SDK image restores, builds, and publishes; a runtime-only ASP.NET image runs the published output as a non-root user.
- **`docker-compose.yml`** at the repository root, with two services:

| Service | Image | Ports | Notes |
| --- | --- | --- | --- |
| `db` | `postgres:17-alpine` | `5433:5432` | Host port **5433** on purpose, so the container never collides with a PostgreSQL already installed locally on 5432. Data kept in a named volume; health check with `pg_isready`. |
| `api` | built from `src/Api/Dockerfile` | `8080:8080` | `depends_on` the database being healthy; reads its configuration from environment variables only. |

- The API applies pending migrations at startup when the environment is Development, through `MigrationHostedService`, so both `dotnet run` and `docker compose up` produce a ready database without a manual migration step.
- `.dockerignore` excludes `bin`, `obj`, `.git`, and test projects from the build context.

## Project documentation — README

A `README.md` at the repository root is a deliverable of this feature, written in English, containing at least:

- **Requirements** — what must be installed to run the project: Docker and Docker Compose for the containerized setup, and the .NET 10 SDK plus a PostgreSQL instance for running it directly on the machine.
- **How to start the project** — the containerized path (`cp .env.example .env`, then `docker compose up`), the URL of the API and of the Swagger page, and the alternative path with `dotnet run --project src/Api` pointing at a local database.
- The environment variables table, noting that the database is published on host port `5433`.
- How to run the tests.

## Configuration and environment variables

Two ways to run the API, on purpose:

- **Development on the machine** — `appsettings.Development.json` carries the connection string of the PostgreSQL the developer already runs locally on port `5432` (`Host=localhost;Port=5432;Database=moviesdb;Username=postgres;Password=postgres1234`). These are local development credentials only; nothing from a real environment is ever committed.
- **Containerized** — the API reads its configuration from environment variables, which ASP.NET Core binds natively, and ignores `appsettings.Development.json` values that the variables override. **`.env.example`** is committed with working defaults; **`.env`** is git-ignored and is the file Docker Compose actually reads, so the setup is `cp .env.example .env` followed by `docker compose up`.

| Variable | Example (development) | Used by |
| --- | --- | --- |
| `POSTGRES_DB` | `moviesdb` | `db`, `api` |
| `POSTGRES_USER` | `movies` | `db`, `api` |
| `POSTGRES_PASSWORD` | `movies` | `db`, `api` |
| `POSTGRES_PORT` | `5433` | `db` (host side only) |
| `API_PORT` | `8080` | `api` |
| `ASPNETCORE_ENVIRONMENT` | `Development` | `api` |
| `ConnectionStrings__Default` | `Host=db;Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}` | `api` |

The API always reaches the database on the internal port `5432`; `POSTGRES_PORT` only affects what the host machine sees.

## Technical Decisions

- **Migrations applied by an `IHostedService`, not inline in `Program.cs`** — `MigrationHostedService` (`Infra.Data`) resolves `AppDbContext` from a scope and calls `MigrateAsync` in `StartAsync`, gated by an injected `IHostEnvironment` so it only acts in Development. It is registered unconditionally by `AddInfraData`, so `Program.cs` stays free of `Infra.Data` and EF Core references (a decision already made in T3), and the "Development only" policy lives next to the code it guards instead of in a pipeline `if`. The gate is required, not optional: the EF Core in-memory provider the Integration and Application tests run on does not support `Database.Migrate()`, and running it unconditionally would also migrate production and any other unwanted environment.
- **`IAppDbContext` instead of the concrete context** — the interface lives in `Application`, the implementation in `Infra.Data`, and `Infra.Ioc` binds them. This keeps the dependency arrow pointing inward without reintroducing repositories: the services still query the context directly (C02).
- **`Application` references the `Microsoft.EntityFrameworkCore` package, never the `Infra.Data` project** — `IAppDbContext` exposes `DbSet<T>` and the services use `ToListAsync`, `CountAsync` and `AsNoTracking`. Depending on the ORM abstraction is accepted; depending on the infrastructure project is not. `Domain` stays free of EF Core (C08).
- **One genre per movie** — `Genre` is a single `MovieGenre` column (stored as `integer`, indexed). Removes the join table and the array mapping, and makes the genre filter a plain equality comparison.
- **Title filter written as `Title.ToLower().Contains(term)`** instead of `EF.Functions.ILike` — `ILike` is PostgreSQL-only and would not run on the in-memory provider the tests use, while `ToLower().Contains(...)` executes in memory for the tests and translates to `lower(...) LIKE '%term%'` on PostgreSQL.
- **Deterministic ordering by `Title`, then `Id`** — paging is only correct with a stable sort. This is an implementation need, not the user-facing sorting excluded by the SPEC.
- **Two queries per search** — one `CountAsync` for `TotalCount`, one `ToListAsync` for the page.
- **Projection with `Select` before materializing, with `AsNoTracking` on reads** — only the response fields leave the database and nothing is tracked; the update path loads the tracked entity because it must be changed.
- **Empty and blank criteria are ignored** — a null, empty, or whitespace-only title applies no filter, which satisfies "no criterion informed returns the whole catalog, paged".
- **Two validation paths, chosen by how the request is bound** — `[FromBody]` requests (`CreateMovieRequest`, `UpdateMovieRequest`) are validated by a FluentValidation validator inside the service, which returns `Result.Fail(new ValidationError(...))` on failure for the `Api` filter to map to `400` (C03, C05). `[FromQuery]` requests (`SearchMoviesRequest`) use data annotations instead, since `[ApiController]` already validates and rejects them with `400` before the action runs — adding a FluentValidation pass on top would just duplicate that check.
- **The entity carries no validation** — `Movie` assigns what it is given. Guarding the same rules in the entity and in the validator duplicated code without adding protection, since every write path goes through a validated request. The database keeps the last-resort constraints (`not null`, `varchar(200)`, `varchar(2000)`).
- **Not found returns `Result.Fail(new NotFoundError(id))`** — no exception for an expected failure (C05).
- **`DELETE` removes the record permanently** — a hard delete, since no requirement asks for recovering or listing removed movies; a soft delete would change every read query.
- **`PUT` is a full replacement** — the update request carries every field, so there is no partial-update ambiguity; a `PATCH` would be a separate decision.

## Unit Tests

Unit tests live in `tests/Domain.Tests/Entities/MovieTests.cs` and `tests/Application.Tests/Services/MovieServiceTests.cs`. The Application tests run against `TestApplicationDbContext`, a real `DbContext` declared in the test project implementing `IAppDbContext` over the EF Core in-memory provider, with a uniquely named database per instance, seeded per test; Moq covers any other collaborator. Assertions use the built-in xUnit `Assert` API only — no fluent assertion library.

### Tests for `Movie`

1. Creating a movie with valid data
   - What it tests: the entity is created, receives a non-empty `Id`, and keeps every informed value, including the genre.
2. Updating a movie
   - What it tests: every field is replaced by the new values while the `Id` stays the same.

### Tests for the request validators

1. A valid request passes
   - What it tests: no failure is reported when every field respects its rule.
2. Missing or oversized title, missing or oversized synopsis
   - What it tests: each text rule reports a failure naming its own field.
3. Release year or duration out of range
   - What it tests: the numeric rules reject the value.
4. Genre outside the enum
   - What it tests: an undefined genre is reported as invalid.

### Tests for `MovieService.GetAsync`

1. Search by partial title
   - What it tests: a movie is returned when the informed text is contained in its title, so `Glad` finds `Gladiator`.
2. Search by title in a different letter case
   - What it tests: matching ignores letter case.
3. Search by title surrounded by blank space
   - What it tests: the informed text is trimmed before filtering.
4. Search by genre
   - What it tests: only movies of that genre are returned.
5. Search by title and genre together
   - What it tests: both filters are applied, not only one.
6. Search matching nothing
   - What it tests: a successful result with empty `Items` and `TotalCount` zero, not a failure.
7. Search with no criterion informed
   - What it tests: the whole catalog is returned, paged.
8. Search with more matches than the page size
   - What it tests: `Items` holds exactly one page while `TotalCount` reports every match, and `TotalPages` is calculated from both.
9. Search for the second page
   - What it tests: the correct slice is skipped and consecutive pages do not overlap.
10. Search for a page beyond the last one
    - What it tests: a successful result with empty `Items` and the real `TotalCount`.

### Tests for `MovieService.GetByIdAsync`

1. Existing movie
   - What it tests: the response carries every field of the stored movie, including its genre.
2. Unknown identifier
   - What it tests: the result fails with `NotFoundError` and no exception is thrown.

### Tests for `MovieService.CreateAsync`

1. Creating a movie with valid data
   - What it tests: the result succeeds, the response carries a generated `Id`, and the movie is readable from the database afterwards.
2. Created movie is returned by a later search
   - What it tests: the movie was really persisted, not only mapped.

### Tests for `MovieService.UpdateAsync`

1. Updating an existing movie
   - What it tests: the result succeeds, the response shows the new values, and the stored movie reflects them.
2. Updating an unknown identifier
   - What it tests: the result fails with `NotFoundError` and nothing is written to the database.
3. Updating does not change the identifier
   - What it tests: the movie keeps the same `Id` after a full replacement.

### Tests for `MovieService.DeleteAsync`

1. Deleting an existing movie
   - What it tests: the result succeeds and the movie is no longer found in the database afterwards.
2. Deleting an unknown identifier
   - What it tests: the result fails with `NotFoundError` and nothing is removed from the database.
3. Deleting one movie among several
   - What it tests: only the requested movie is removed and the remaining ones are still returned by a later search.

## Integration Tests

Integration tests live in `tests/Integration.Tests` and exercise the five endpoints end to end over HTTP, through the real ASP.NET pipeline — model binding, validation, the `ResultFilter`, and the service.

### Test database

- The tests never touch PostgreSQL. A `WebApplicationFactory<Program>` replaces the registered `AppDbContext` — and with it the `IAppDbContext` binding — with one pointing at an **in-memory database**, so the suite runs anywhere with no container and no connection string.
- The EF Core in-memory provider is enough for now; SQLite is not required. Each factory uses its own uniquely named in-memory database, created with `EnsureCreated` and never with the migrations.
- Every test class builds its own factory and seeds its own movies, so tests stay isolated and can run in parallel.
- Trade-off: the in-memory provider runs the queries in memory and generates no SQL, so these tests validate the API contract and the wiring, never the SQL translation. Anything provider-specific has to be checked by running the application against the real database.

### Applied tests

One test per status code each endpoint can answer — the filtering, paging, and validation rules themselves are already covered by the unit tests, so these only prove the endpoint is wired to the pipeline and maps the result correctly.

| Endpoint | Status | Scenario |
| --- | --- | --- |
| `GET /api/movies` | `200` | A search returns the paged payload with `Items`, `Page`, `PageSize`, `TotalCount`, and `TotalPages` |
| `GET /api/movies` | `400` | An out-of-range `pageSize` is rejected at model binding |
| `GET /api/movies/{id}` | `200` | An existing movie returns every field of `MovieResponse` |
| `GET /api/movies/{id}` | `404` | An unknown identifier is reported as not found |
| `POST /api/movies` | `201` | A valid body creates the movie and returns it with a `Location` header |
| `POST /api/movies` | `400` | A body without a title is rejected and nothing is created |
| `PUT /api/movies/{id}` | `200` | A valid body replaces the movie and returns the updated values |
| `PUT /api/movies/{id}` | `400` | An invalid body is rejected and the stored movie stays unchanged |
| `PUT /api/movies/{id}` | `404` | An unknown identifier is reported as not found |
| `DELETE /api/movies/{id}` | `204` | An existing movie is removed and answers with no body |
| `DELETE /api/movies/{id}` | `404` | An unknown identifier is reported as not found |

### Test for the API documentation

`GET /swagger/v1/swagger.json` returns `200` and a document listing the five endpoints.
