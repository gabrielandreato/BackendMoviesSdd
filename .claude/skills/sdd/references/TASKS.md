# TASKS.md

> **TDD convention:** classes and tests are developed together within each task.
> The **Validation — Tests** section (unit scenarios) exists only in the **Domain** and **Application** layers.
> Infrastructure, migration, configuration, and Controller tasks have no unit tests, but they still have **Validation — Behavior** with verifiable criteria.

---

## T1 — JwtToken entity  ← Domain

### Objective
Create the entity that represents a JWT token with its fields and domain rules.

### Validation — Tests
- [ ] Test file `JwtTokenTests` created
- [ ] Scenario: token created with valid claims → properties accessible with correct values
- [ ] Scenario: token created without a subject → throws a domain exception
- [ ] Scenario: expired token → the `IsExpired` property returns true
- [ ] Coverage of the `JwtToken` class ≥ 85%

### Validation — Behavior
- [ ] The `JwtToken` class exists in the domain with the fields: Subject, Claims, ExpiresAt, IsExpired
- [ ] All tests in the `JwtTokenTests` file pass

---

## T2 — Service: token generation  ← Application

### Objective
Generate valid JWT tokens containing the user's claims.

### Depends on
T1

### Validation — Tests
- [ ] Test file `JwtTokenServiceTests` created
- [ ] Scenario: valid user → token generated with the correct claims
- [ ] Scenario: null user → exception thrown before calling the provider
- [ ] Scenario: provider throws an exception → the Service propagates or wraps it correctly
- [ ] Coverage of `JwtTokenService` ≥ 85%

### Validation — Behavior
- [ ] The generated token contains the expected claims
- [ ] All tests in the `JwtTokenServiceTests` file pass

---

## T3 — Configure JWT in Program.cs  ← Infrastructure / Config

### Objective
Add JWT Bearer authentication to the application.

### Validation — Behavior
- [ ] The application starts without errors
- [ ] JWT middleware configured and active

---

## T4 — Login endpoint  ← Controller

### Objective
Expose a POST route that receives email/password and returns a token.

### Depends on
T2, T3

### Validation — Behavior
- [ ] Login with valid credentials returns a token
- [ ] Login with invalid credentials returns 401

---

## T5 — Migration: RefreshToken table  ← Infrastructure / Migration

### Objective
Create the refresh tokens table in the database.

### Depends on
T1

### Validation — Behavior
- [ ] Migration applied successfully in the local environment
- [ ] `RefreshToken` table created with all mapped fields
