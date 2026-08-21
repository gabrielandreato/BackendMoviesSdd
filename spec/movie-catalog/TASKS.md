# Movie Catalog — Tasks

Order follows the walking skeleton: the solution is created, the database becomes real, the API becomes runnable, and then one endpoint is delivered at a time, each one usable in Swagger as soon as its task ends.

---

## T1 — Create the solution, projects and dependencies  ← Setup

**Objective:** Produce the empty but compiling solution with every project, reference and package the feature needs.

**Scope:**
- Solution `BackendMoviesSdd.sln` targeting .NET 10.
- Projects `src/Api`, `src/Application`, `src/Domain`, `src/Infra.Data`, `src/Infra.Ioc`, `tests/Domain.Tests`, `tests/Application.Tests`, `tests/Integration.Tests`.
- References following the dependency direction: `Api → Infra.Ioc → { Application, Infra.Data }`, `Infra.Data → Application → Domain`. `Application` must not reference `Infra.Data`.
- Packages: `Npgsql.EntityFrameworkCore.PostgreSQL` and `Microsoft.EntityFrameworkCore.Design` in `Infra.Data`, `Microsoft.EntityFrameworkCore`, `FluentResults` and `FluentValidation` in `Application`, `Swashbuckle.AspNetCore` in `Api`, `xunit` and `Moq` in every test project, `Microsoft.EntityFrameworkCore.InMemory` in `Application.Tests` and in `Integration.Tests`, `Microsoft.AspNetCore.Mvc.Testing` in `Integration.Tests`.
- `Nullable` and `TreatWarningsAsErrors` enabled, `GenerateDocumentationFile` enabled in `Api`.

**Validation — Behavior:**
- [x] `dotnet build` succeeds with no warning.
- [x] `dotnet test` runs and reports zero tests, with no project failing to load.
- [x] `Domain.csproj` references no package other than the framework.
- [x] `Application.csproj` has no reference to `Infra.Data`.
- [x] No project references another one against the dependency direction.

---

## T2 — Set up the database, the connection and the initial migration  ← Domain + Infrastructure

**Objective:** Make the `Movie` table real and reachable, so every later task has somewhere to read from and write to.

**Depends on:** T1

**Scope:**
- `Domain/Enums/MovieGenre.cs` with the sixteen genres.
- `Domain/Entities/Movie.cs` with `Id`, `Title`, `Synopsis`, `ReleaseYear`, `DurationInMinutes`, `Genre`. No validation: the constructor assigns the values, and the rules live in the Application validators.
- `Application/Interfaces/IAppDbContext.cs` exposing `DbSet<Movie> Movies` and `SaveChangesAsync(CancellationToken)`.
- `Infra.Data/AppDbContext.cs` implementing `IAppDbContext`, and `Infra.Data/Mappings/MovieConfiguration.cs`.
- Initial migration creating the `Movies` table, with the genre stored as `integer` and indexed.
- `src/Api/appsettings.Development.json` with the connection string of the PostgreSQL already running locally in Docker:
  `Host=localhost;Port=5432;Database=moviesdb;Username=postgres;Password=postgres1234`.
- `Infra.Data/MigrationHostedService.cs`, an `IHostedService` that applies pending migrations at startup when the environment is Development, so `dotnet run` is enough to get a usable database.

**Validation — Tests:**
- [x] Test file `MovieTests` created in `tests/Domain.Tests/Entities`, using the built-in xUnit `Assert`.
- [x] Scenario: valid data → the movie is created with a non-empty `Id` and keeps every informed value.
- [x] `Movie` coverage ≥ 85%.

_The rejection scenarios moved to the request validators, delivered from T5 on._

**Validation — Behavior:**
- [x] `dotnet ef database update` succeeds against the local PostgreSQL on port `5432`.
- [x] The `Movies` table exists with the expected columns after `dotnet run --project src/Api`.
- [x] `Domain` still references no EF Core type.
- [x] `IAppDbContext` lives in `Application` and is implemented by `AppDbContext` in `Infra.Data`.

---

## T3 — Make the API runnable with Swagger and result mapping  ← Api + Configuration

**Objective:** Give the developer a running application with a documented, empty `Movies` endpoint surface.

**Depends on:** T2

**Scope:**
- `Application/Errors/NotFoundError.cs` and `Application/Errors/ValidationError.cs` — the result filter cannot compile without them.
- `Api/Middlewares/ResultFilter.cs` mapping a `Result` to `200`, `NotFoundError` to `404` and any other error to `400`, plus the `ResultStatusAttribute` that overrides the success code.
- `Api/Middlewares/ExceptionHandlingMiddleware.cs` turning unexpected exceptions into `500`.
- `Api/Controllers/MoviesController.cs` created with the route `api/movies` and no action yet.
- `Infra.Ioc/DependencyInjectionExtensions.cs` with `AddApplication()` and `AddInfraData(IConfiguration)`, registering `AppDbContext`, binding `IAppDbContext` to it, and registering `MigrationHostedService`, called from `Program.cs`.
- Swagger generation and UI, served at `/swagger` and set as the Development root page, with `MovieGenre` published as a string enum.

**Validation — Behavior:**
- [x] `dotnet run --project src/Api` serves `/swagger` and the page opens.
- [x] `GET /swagger/v1/swagger.json` returns `200`.
- [x] An action throwing on purpose returns `500` with no stack trace in the body.
- [x] The application resolves `IAppDbContext` from the container at startup and gets an `AppDbContext`.

---

## T4 — Deliver `GET /api/movies/{id}`  ← Application + Api

**Objective:** Return one movie by its identifier, and report `404` when it does not exist.

**Depends on:** T3

**Scope:**
- `Application/Responses/MovieResponse.cs`.
- `Application/Services/MovieService.cs` with `GetByIdAsync(Guid, CancellationToken)` returning `Result<MovieResponse>`.
- The controller action, documented with `[ProducesResponseType]`.
- Integration test fixture: `WebApplicationFactory<Program>` replacing `AppDbContext` with a uniquely named EF Core in-memory database, created with `EnsureCreated` and seeded per test class.

**Validation — Tests:**
- [x] Test file `MovieServiceTests` created in `tests/Application.Tests/Services`, running against `TestApplicationDbContext`, a real `DbContext` implementing `IAppDbContext` over the EF Core in-memory provider.
- [x] Scenario: existing movie → the response carries every field, including the genre.
- [x] Scenario: unknown identifier → the result fails with `NotFoundError` and nothing is thrown.
- [x] `MovieService.GetByIdAsync` coverage ≥ 85%.

**Validation — Behavior:**
- [x] Integration test: existing movie → `200` with the full `MovieResponse`.
- [x] Integration test: unknown identifier → `404`.
- [x] The endpoint appears in Swagger with both status codes.

---

## T5 — Deliver `GET /api/movies` with filters and paging  ← Application + Api

**Objective:** Search the catalog by title and genre and return the result in pages.

**Depends on:** T4

**Scope:**
- `Application/Requests/SearchMoviesRequest.cs`, with data annotations covering `Title`, `Genre`, `Page` and `PageSize` — it is bound `[FromQuery]`, so `[ApiController]` validates it automatically; no FluentValidation validator for this one.
- `Application/Responses/PagedResult.cs` — generic `PagedResult<T>` exposing `Items` as `IEnumerable<T>`.
- `MovieService.GetAsync(SearchMoviesRequest, CancellationToken)` returning `Result<PagedResult<MovieResponse>>`, filtering with `Title.ToLower().Contains(term)`, ordering by `Title` then `Id`, counting and paging in two queries.
- The controller action, documented with `[ProducesResponseType]`.

**Validation — Tests:**
- [x] Scenario: partial title → `Glad` finds `Gladiator`.
- [x] Scenario: different letter case → the movie is still found.
- [x] Scenario: title surrounded by blank space → the text is trimmed before filtering.
- [x] Scenario: genre → only movies of that genre are returned.
- [x] Scenario: title and genre together → both filters are applied.
- [x] Scenario: no match → success with empty `Items` and `TotalCount` zero.
- [x] Scenario: no criterion informed → the whole catalog, paged.
- [x] Scenario: more matches than the page size → one page in `Items`, every match in `TotalCount`, `TotalPages` calculated from both.
- [x] Scenario: second page → the expected slice, with no overlap.
- [x] Scenario: page beyond the last → success with empty `Items` and the real `TotalCount`.
- [x] `MovieService.GetAsync` coverage ≥ 85%.

**Validation — Behavior:**
- [x] Integration test: a search → `200` with `Items`, `Page`, `PageSize`, `TotalCount` and `TotalPages`.
- [x] Integration test: out-of-range `pageSize` → `400`.
- [x] An unknown genre value in the query string returns `400`.

---

## T6 — Deliver `POST /api/movies`  ← Application + Api

**Objective:** Create a movie and return it with the address of the new resource.

**Depends on:** T5

**Scope:**
- `Application/Requests/CreateMovieRequest.cs` and `Application/Validators/CreateMovieRequestValidator.cs` covering every field rule.
- `MovieService.CreateAsync(CreateMovieRequest, CancellationToken)` returning `Result<MovieResponse>`.
- The controller action marked with `[ResultStatus(StatusCodes.Status201Created)]` and returning the `Location` header.

**Validation — Tests:**
- [x] Scenario: valid data → success, the response carries a generated `Id`, and the movie is readable from the database afterwards.
- [x] Scenario: the created movie is returned by a later search — it was really persisted.
- [x] `MovieService.CreateAsync` coverage ≥ 85%.

**Validation — Behavior:**
- [x] Integration test: valid body → `201`, `Location` header, and the created movie in the body.
- [x] Integration test: body without a title → `400` and nothing created.

---

## T7 — Deliver `PUT /api/movies/{id}`  ← Domain + Application + Api

**Objective:** Replace the data of an existing movie.

**Depends on:** T6

**Scope:**
- `Movie.Update(title, synopsis, releaseYear, durationInMinutes, genre)` replacing the values, with no validation of its own.
- `Application/Requests/UpdateMovieRequest.cs` and `Application/Validators/UpdateMovieRequestValidator.cs`.
- `MovieService.UpdateAsync(Guid, UpdateMovieRequest, CancellationToken)` returning `Result<MovieResponse>`, loading the tracked entity.
- The controller action, documented with its three status codes.

**Validation — Tests:**
- [x] Scenario: `Movie.Update` with valid data → every field is replaced and the `Id` stays the same.
- [x] Scenario: `UpdateMovieRequestValidator` reports a failure for each broken rule.
- [x] Scenario: `UpdateAsync` on an existing movie → success, the response shows the new values, and the stored movie reflects them.
- [x] Scenario: `UpdateAsync` on an unknown identifier → fails with `NotFoundError` and writes nothing.
- [x] Scenario: the movie keeps the same `Id` after a full replacement.
- [x] `Movie.Update` and `MovieService.UpdateAsync` coverage ≥ 85%.

**Validation — Behavior:**
- [x] Integration test: valid body → `200` with the updated values.
- [x] Integration test: invalid body → `400` and the stored movie unchanged.
- [x] Integration test: unknown identifier → `404`.

---

## T8 — Deliver `DELETE /api/movies/{id}`  ← Application + Api

**Objective:** Remove a movie permanently.

**Depends on:** T7

**Scope:**
- `MovieService.DeleteAsync(Guid, CancellationToken)` returning `Result`.
- The controller action marked with `[ResultStatus(StatusCodes.Status204NoContent)]`.

**Validation — Tests:**
- [x] Scenario: existing movie → success and the movie is no longer found afterwards.
- [x] Scenario: unknown identifier → fails with `NotFoundError` and removes nothing.
- [x] Scenario: deleting one movie among several → only the requested one is removed.
- [x] `MovieService.DeleteAsync` coverage ≥ 85%.

**Validation — Behavior:**
- [x] Integration test: existing movie → `204` with no body, and a later `GET` on it returns `404`.
- [x] Integration test: unknown identifier → `404`.

---

## T9 — Package the application with Docker and Docker Compose  ← Infrastructure

**Objective:** Make the whole stack startable from a clean machine with a single command, without replacing the local development workflow.

**Depends on:** T8

**Scope:**
- `src/Api/Dockerfile` — multi-stage build, runtime image running as a non-root user.
- `.dockerignore` excluding `bin`, `obj`, `.git` and the test projects.
- `docker-compose.yml` at the repository root with `db` (PostgreSQL published on host port `5433`, named volume, `pg_isready` health check) and `api` (`depends_on` the healthy database).
- `.env.example` committed with the development defaults, `.env` git-ignored, and the configuration read from environment variables: `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_PORT`, `API_PORT`, `ASPNETCORE_ENVIRONMENT`, `ConnectionStrings__Default`.
- Inside the network the API reaches the database on port `5432`; `5433` is the host port only, chosen so the stack never collides with the PostgreSQL already running locally.

**Validation — Behavior:**
- [x] `cp .env.example .env` followed by `docker compose up` starts both containers with no further step.
- [x] The API answers on `/swagger` from the container.
- [x] The containerized database answers on host port `5433` while the local PostgreSQL keeps answering on `5432`.
- [x] Stopping and starting the stack again preserves the data, and `appsettings.Development.json` is not used by the container.

---

## T10 — Write the README  ← Documentation

**Objective:** Let someone who never saw the repository run it and understand it.

**Depends on:** T9

**Scope:**
- `README.md` at the repository root, in English, with a **Requirements** section (the .NET 10 SDK plus a PostgreSQL instance for the local path, or Docker and Docker Compose for the containerized one).
- A **How to start the project** section covering both paths: `dotnet run --project src/Api` against the local database described in `appsettings.Development.json`, and `cp .env.example .env` followed by `docker compose up`.
- The API and Swagger URLs, and the environment variables table, stating that the containerized database is published on host port `5433` to avoid colliding with a local PostgreSQL.
- How to run the tests.

**Validation — Behavior:**
- [x] Following only the README, on a machine with no previous setup, the API answers on `/swagger`.
- [x] Every command in the README was executed and works.
- [x] No credential is written in the README beyond the local development defaults.

---

## T11 — Seed the catalog with sample data  ← Infrastructure

**Objective:** Give the catalog ten real movies out of the box, so `GET /api/movies` returns something without a manual insert.

**Depends on:** T2

**Scope:**
- A `SeedMovies` migration in `src/Infra.Data/Migrations`, inserting ten fixed-id `Movies` rows via `migrationBuilder.InsertData`, with a matching `DeleteData` in `Down`.
- No change to the entity, the mapping, or any service — this is data only.

**Validation — Behavior:**
- [x] `dotnet ef database update` applies the migration against the local PostgreSQL.
- [x] The `Movies` table holds 10 rows after the update.
- [x] `dotnet ef migrations remove` / the migration's `Down` deletes exactly those 10 rows and nothing else.
- [x] The full test suite (`dotnet test`) stays green — no test assumes an empty catalog.
