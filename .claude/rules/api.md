---
paths:
  - "src/Api/**/*.cs"
---

# Api layer rules (presentation)

The Implementor agent must follow these constraints non-negotiably when touching this layer.

## 1. Isolation and Dependencies (Dependency Rule)
- This project talks to `Application` through its services and DTOs, and to `Infra.Ioc` for wiring. It never queries the database itself.
- It is strictly forbidden to inject `IAppDbContext`, `AppDbContext`, or any EF Core type into a controller, filter, or middleware.
- Domain entities never cross this boundary: what enters and leaves an action is always an Application DTO.

## 2. Thin Controllers
- An action does three things: bind the request, call the service, return the result. Nothing else.
- **Forbidden:** business rules, mapping logic, `if` chains deciding what the answer means, or building a response object by hand.
- One controller per resource, plural route (`api/movies`), attribute routing, and the HTTP verb matching the operation.
- Model validation is declarative, carried by the request DTO's annotations. Do not re-validate input by hand in the action.

## 3. Result to HTTP Translation
- Translating a `Result` into a response happens **only** in the result filter. A controller never picks a status code, and a service never knows one exists.
- Default mapping: success `200`, `NotFoundError` `404`, any other error `400`.
- An action that answers with a different success code declares it with `[ResultStatus(...)]` — `201` for a creation, which also returns the `Location` header, `204` for a deletion.

## 4. Errors
- Unexpected exceptions are handled by the exception middleware and become `500`. No stack trace, no exception message, and no internal detail is ever written to the response body.
- `try/catch` inside a controller is forbidden: an expected failure already arrives as a failed `Result`, and an unexpected one belongs to the middleware.

## 5. API Documentation
- Every action declares `[ProducesResponseType]` for each status code it can answer, with the real response type.
- XML documentation comments are enabled and describe the endpoint and each parameter; Swagger is generated from them.
- Enums are published as strings, so their values are readable and selectable in the Swagger UI.
- An endpoint that is not visible and correct in Swagger is not finished.

## 6. Composition and Configuration
- `Program.cs` stays thin: it calls the `Infra.Ioc` extension methods and builds the pipeline. Individual `services.Add...` calls for application or infrastructure types do not belong here.
- Configuration is read from `IConfiguration`, never from hard-coded values. Environment variables override `appsettings`, which is what makes the containerized run work.
- Local development credentials in `appsettings.Development.json` are intentional and committed; nothing from a real environment ever is.

## 7. Tests
- This layer has no unit tests. It is covered by the integration suite, which drives the real pipeline through `WebApplicationFactory` over an in-memory database.
- One integration test per status code each endpoint can answer — enough to prove the wiring and the mapping, not to re-test rules the Application suite already covers.
