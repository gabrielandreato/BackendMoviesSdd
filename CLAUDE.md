# BackendMoviesSdd

Movie catalog REST API, built with Spec-Driven Development (SDD).

## Commands

```bash
dotnet run --project src/Api                # start the API
dotnet watch --project src/Api              # start with hot reload
dotnet test                                 # run every suite
dotnet test tests/Domain.Tests              # run one suite
dotnet build                                # compile the solution
dotnet ef migrations add <Name> --project src/Infra.Data --startup-project src/Api
dotnet ef database update --project src/Infra.Data --startup-project src/Api
```

## Session start (mandatory)

1. Read `memory/conventions.md` before any task — always.
2. Do **not** preload `memory/memory.md` or `memory/topics/*`. Load them lazily (see [Memory](#memory)).

---

## Stack

| Concern | Choice |
| --- | --- |
| Runtime | .NET 10 |
| Architecture | Clean Architecture + DDD |
| Persistence | EF Core + PostgreSQL |
| Result flow | FluentResults (no exceptions for expected failures) |
| Tests | xUnit + Moq |

---

## Project structure

```
src/
  Api/           Presentation: controllers, middlewares (response/error handling), host startup
  Application/   Use cases: services, workflows, request/response DTOs, infrastructure interfaces
  Domain/        Core: entities, value objects, enums, business rules
  Infra.Data/    EF Core: DbContext implementing the Application interfaces, entity mappings, migrations
  Infra.Ioc/     ServiceCollection extension classes wiring dependency injection
tests/
  Application.Tests/   Unit tests for services and workflows
  Domain.Tests/        Unit tests for entities and rules (no mocks)
  Integration.Tests/   API + database, end-to-end
spec/                  SDD documents per feature (SPEC / DESIGN / TASKS / contract)
memory/                Project conventions and accumulated lessons
```

### Layer rules

- Layers: `Domain` (inner) → `Application` (middle) → `Api`, `Infra.Ioc`, `Infra.Data` (outer).
- Dependency direction: `Api → Infra.Ioc → { Application, Infra.Data }`, `Infra.Data → Application → Domain`. Never the reverse.
- `Application` never references `Infra.Data`. Whatever it needs from infrastructure is an interface declared in `Application` — such as `IAppDbContext` — and implemented outside; `Infra.Ioc` binds the two.
- No repository layer: services query `IAppDbContext` directly (C02).
- `Domain` references no EF Core, no ASP.NET, no infrastructure package.
- Business rules live in the entity. A rule found in a service is an architectural violation.
- Services return `Result` / `Result<T>`; only `Api` middleware maps a result to an HTTP status code.

---

## Memory

```
memory/
  conventions.md   Project rules (C01…). READ-ONLY — edit only when the user explicitly asks.
  memory.md        Index: headers of the main decisions, one line each, pointing to a topic file.
  topics/          One file per lesson learned (kebab-case.md). Every file must be indexed in memory.md.
```

**Read policy (lazy):**
- `conventions.md` — every session, upfront.
- `memory.md` — only when the task touches a past decision, or before recording a new lesson.
- `topics/<file>.md` — only when its index entry matches the task at hand.

**Write policy:**
- Never edit `conventions.md` on your own initiative.
- When something durable is learned (a decision taken, a pitfall, a fix that needed more than one attempt): create `memory/topics/<slug>.md`, then add one indexed line to `memory.md`.
- Keep each topic file short: context → decision/lesson → why.

---

## Workflow

- Feature documentation uses the `sdd` skill: SPEC → DESIGN → TASKS → contract. One document per response, explicit user approval between phases.
- TDD is mandatory for Domain and Application tasks: Red → Green → Refactor.
- `implementor` agent writes code and never validates it; `verifier` agent audits build, tests and architecture.
