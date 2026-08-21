# BackendMoviesSdd

A movie catalog REST API, built with .NET 10 following Clean Architecture and Spec-Driven Development (SDD).

## Requirements

Choose one of the two ways to run the project:

- **Containerized** — Docker and Docker Compose.
- **Local** — the .NET 10 SDK, plus a PostgreSQL instance running locally on port `5432`.

## How to start the project

### Containerized

```bash
cp .env.example .env
docker compose up -d --build
```

This builds the API image and starts two containers: the PostgreSQL database and the API. Pending migrations are applied automatically at startup.

- API: `http://localhost:8080`
- Swagger UI: `http://localhost:8080/swagger`

### Local

Make sure a local PostgreSQL instance is running and reachable with the credentials in `src/Api/appsettings.Development.json` (`Host=localhost;Port=5432;Database=moviesdb;Username=postgres;Password=postgres1234`), or edit that file to match your own local database. Then run:

```bash
dotnet run --project src/Api
```

Pending migrations are applied automatically at startup, so no manual migration step is needed.

- API: `http://localhost:5090`
- Swagger UI: `http://localhost:5090/swagger`

## Environment variables

The containerized setup reads its configuration from environment variables (`.env`, copied from `.env.example`), which override anything in `appsettings.Development.json`:

| Variable | Example (development) | Used by |
| --- | --- | --- |
| `POSTGRES_DB` | `moviesdb` | `db`, `api` |
| `POSTGRES_USER` | `movies` | `db`, `api` |
| `POSTGRES_PASSWORD` | `movies` | `db`, `api` |
| `POSTGRES_PORT` | `5433` | `db` (host side only) |
| `API_PORT` | `8080` | `api` |
| `ASPNETCORE_ENVIRONMENT` | `Development` | `api` |
| `ConnectionStrings__Default` | `Host=db;Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}` | `api` |

The containerized database is published on host port `5433` on purpose, so it never collides with a PostgreSQL already installed locally on `5432`. Inside the Docker network, the API always reaches the database on the internal port `5432`; `POSTGRES_PORT` only affects what the host machine sees.

## How to run the tests

```bash
dotnet test
```

This runs the whole solution: `Domain.Tests`, `Application.Tests` and `Integration.Tests`. None of them needs a database or a container — they all run against the EF Core in-memory provider.

## API endpoints

All routes are under `/api/movies`:

| Endpoint | Success | Failures |
| --- | --- | --- |
| `GET /api/movies` | `200` with `PagedResult<MovieResponse>` | `400` invalid filter or paging |
| `GET /api/movies/{id}` | `200` with `MovieResponse` | `404` unknown id |
| `POST /api/movies` | `201` with `MovieResponse` and a `Location` header | `400` invalid body |
| `PUT /api/movies/{id}` | `200` with the updated `MovieResponse` | `400` invalid body, `404` unknown id |
| `DELETE /api/movies/{id}` | `204` with no body | `404` unknown id |
