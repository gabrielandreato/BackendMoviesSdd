---
paths:
  - "src/Domain/**/*.cs"
---

# Domain layer rules (DDD & Clean Architecture)

The Implementor agent must follow these constraints non-negotiably when touching this layer.

## 1. Isolation and Dependencies (Dependency Rule)
- **Zero Infrastructure:** the Domain must know absolutely nothing about databases, web frameworks, ORMs, or external APIs.
- It is strictly forbidden to reference infrastructure or presentation namespaces, or persistence libraries (such as Entity Framework Core), from this project. `Domain.csproj` must have no `ProjectReference` and no package other than the base framework.

## 2. Entity Modeling
- **Rules and behavior in the Entities:** business rules, invariants and calculations must live inside the Entities (`Movie`, `Actor`, etc.), never leak into Application services. Application services orchestrate use cases; they must not assign entity properties directly (e.g. `movie.Title = request.Title` or `movie.Actors.Add(actor)` outside the entity are forbidden).
- **No input-shape validation in the Domain:** checking that text is present, that a length fits, or that a number sits in a range is not a business rule — it lives in the Application validators (FluentValidation), so the same rule is never written twice and the entity stays concise. A rule that expresses what the business means still belongs here, and the entity may reject a state that breaks it.
- **Creation:** the parameterless constructor is reserved for the ORM and must be `private`. Public construction goes through an explicit constructor that assigns the values.
- **State Changes:** property setters must be `private` (or `init` for values set only at creation time). Any state change must go through descriptive domain methods (e.g. `Rename`, `AddActor`, `RemoveActor`) rather than public setters.

## 3. Aggregates and References
- Keep aggregates small: an Aggregate Root plus the minimal cluster of objects it must own consistently (e.g. `Movie` owning its `Actors` collection).
- Reference other Aggregate Roots only by their `Id`, never through direct object graphs that cross aggregate boundaries.

## 4. Value Objects
- Value Objects are not required in this project. A simple bounded scalar — a duration in minutes, a release year, a rating score — stays a primitive property on the entity, with its rule guarded by the entity's own validation.
- Promoting a concept to an immutable Value Object with structural equality is allowed when it carries its own behavior or more than one field, but it is a deliberate decision recorded in the feature's DESIGN, never the default.

## 5. Identity and Tests
- Every entity is identified by a `Guid` assigned at creation, never by a database-generated sequence.
- Domain code is written test-first, and its tests use no mocks and no test doubles: an entity is exercised directly, with the built-in xUnit `Assert`.
