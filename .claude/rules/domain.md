---
paths:
  - "src/Domain/**/*.cs"
---

# Domain layer rules (DDD & Clean Architecture)

The Implementor agent must follow these constraints non-negotiably when touching this layer.

## 1. Isolation and Dependencies (Dependency Rule)
- **Zero Infrastructure:** the Domain must know absolutely nothing about databases, web frameworks, ORMs, or external APIs.
- It is strictly forbidden to reference infrastructure or presentation namespaces, or persistence libraries (such as Entity Framework Core), from this project. `Domain.csproj` must have no `ProjectReference` and no package other than the base framework.

## 2. Entity Modeling (Fighting the Anemic Model)
- **Logic in the Entities:** business logic, calculations, and state validations must live inside the Entities (`Movie`, `Actor`, etc.), never leak into Application services. Application services orchestrate use cases; they must not assign entity properties directly (e.g. `movie.Title = request.Title` or `movie.Actors.Add(actor)` outside the entity are forbidden).
- **Invariant Protection:** entities are solely responsible for protecting their own invariants (e.g. a `Movie` must always have a non-empty `Title` and a valid `Genre`).
- **Safe Creation:** the parameterless constructor is reserved for the ORM and must be `private`. Public entity construction must go through an explicit constructor or *Static Factory Method* (e.g. `public static Movie Create(string title, MovieGenre genre)`) that validates its arguments before returning the instance, so an entity can never exist in an invalid state.
- **State Changes:** property setters must be `private` (or `init` for values set only at creation time). Any state change must go through descriptive domain methods (e.g. `Rename`, `AddActor`, `RemoveActor`) that validate the business rules before applying the change.

## 3. Aggregates and References
- Keep aggregates small: an Aggregate Root plus the minimal cluster of objects it must own consistently (e.g. `Movie` owning its `Actors` collection).
- Reference other Aggregate Roots only by their `Id`, never through direct object graphs that cross aggregate boundaries.

## 4. Value Objects
- Concepts that measure, quantify, or describe something (e.g. a runtime duration, a rating score) must be modeled as strictly immutable Value Objects, not as primitive fields scattered across entities.
- Value Objects must implement structural equality (override `Equals`/`GetHashCode` or inherit from a shared `ValueObject` base) so comparisons are by value, never by reference.

## 5. Identity and Tests
- Every entity is identified by a `Guid` assigned at creation, never by a database-generated sequence.
- Domain code is written test-first, and its tests use no mocks and no test doubles: an entity is exercised directly, with the built-in xUnit `Assert`.
