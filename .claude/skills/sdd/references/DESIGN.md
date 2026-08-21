# PLAN.md

## Architecture

- ASP.NET Core Web API
- Minimal APIs
- Entity Framework Core
- SQLite
- JWT Bearer Authentication

---

## Security Strategy

- Tokens signed with a symmetric key
- Default expiration of 1 hour
- Claims containing UserId and Email
- Endpoints protected with RequireAuthorization()

---

## Technical Structure

### Services
- JwtTokenService
- AuthService

### DTOs
- LoginRequestDTO
- LoginResponseDTO

### Endpoints
- POST /api/auth/login

### Middleware
- Authentication Middleware
- Authorization Middleware

---

## Dependencies

- Microsoft.AspNetCore.Authentication.JwtBearer

---

## Configuration

- JWT settings via IConfiguration
- JWT key stored in appsettings.json

---

## Technical Decisions

- Use PasswordHasher<T>
- Follow the Services and DTOs pattern
- Use Bearer Token-based authentication
