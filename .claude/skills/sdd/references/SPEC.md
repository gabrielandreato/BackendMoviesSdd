# SPEC.md

## Feature
Implement JWT authentication in the ASP.NET Core API.

---

## Objective

Add JWT-based authentication and authorization
to protect the application's endpoints.

---

## Business Requirements

- Users must be able to log in
- Protected endpoints must require authentication
- Tokens must have an expiration
- Only authenticated users can access protected routes

---

## Constraints

- Use JWT Bearer Authentication
- Do not use OAuth
- Do not use ASP.NET Identity
- Do not change existing CRUD functionality

---

## Acceptance Criteria

- The /login endpoint returns a valid JWT token
- Protected routes return 401 without a token
- A valid token grants access to the endpoints
- An expired token must be rejected
