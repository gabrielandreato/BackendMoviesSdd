---
name: sdd
description: Guides you through writing simple, objective Spec-Driven Design documentation (SPEC → DESIGN → TASKS). Use when starting or documenting a feature: "spec this feature", "write spec", "write design", "create tasks", "sdd". Reference files show concrete examples of each document.
---

# Spec-Driven Design — Documentation Guide

Produce lean, traceable docs in three phases. Each phase answers one question:

```
SPEC   → What and why?      (requirements, no implementation decisions)
DESIGN → How?               (technical decisions, components, structure)
TASKS  → Which steps?       (atomic tasks with validation criteria)
```

**Golden rule:** If the sentence starts with "Develop", "Create class", "Use EF Core" — it's DESIGN, not SPEC.

---

## Flow

```
┌──────┐     ┌────────┐     ┌───────┐
│ SPEC │  →  │ DESIGN │  →  │ TASKS │
└──────┘     └────────┘     └───────┘
```

---

## SPEC.md

Answers: *What the system must do and why.*  
**Does not contain:** class names, tables, frameworks, layers.

```markdown
# [Feature Name]

## Objective
[One sentence: which business problem this solves]

## Functional Requirements
- The system must [action observable by the user/business]
- The system must [...]

## Constraints
- [Business rule or limit that cannot be violated]

## Acceptance Criteria
- Given [context], when [action], then [expected result]

## Out of Scope
- [What explicitly will not be done in this delivery]

## Open Questions
1. [Question that needs an answer before implementing]
```

See the full example: [references/SPEC.md](references/SPEC.md)

---

## DESIGN.md

Answers: *How this will be built.*  
**Does not contain:** business requirements (those belong in the SPEC).

`DESIGN.md` must contain an explicit **Unit Tests** section, describing in simple terms:
- where the unit tests will be defined;
- which test scenarios will be created;
- what each test actually validates about the feature's behavior.

This section does not need to detail the test code, but it must make explicit the expected unit coverage scope for the implementation.

```markdown
# [Feature Name] — Design

## Architecture
[Which layers/components are affected and how they relate]

## Data Structure
[Models, entities, enums — with relevant fields and types]

## Components
- **[ComponentName]**: [one-line responsibility]

## Dependencies
[Required external packages or services]

## Technical Decisions
- [Decision made] — [reason]

## Unit Tests
[Where the tests will be created]

### Tests for [Component/Class]
1. [Simple scenario name]
   - What it tests: [validated behavior]
2. [Simple scenario name]
   - What it tests: [validated behavior]
```

See the full example: [references/DESIGN.md](references/DESIGN.md)

---

## TASKS.md

Answers: *In which order, and how to know each step is done.*  
Each task must be independently implementable.

**TDD convention:** classes and tests are developed together within each task.  
The **Validation — Tests** section (unit scenarios) exists only in the **Domain and Application** layers (entities, value objects, services, validators, use cases, etc.).  
Infrastructure, migration, configuration, and Controller tasks **have no unit tests**, but they still have **Validation — Behavior** with verifiable criteria.

### Mandatory TDD execution

Every task involving testable code must follow the cycle below:

1. Write the test for the expected behavior first.
2. Run the test and confirm it fails for the expected reason (`Red`).
3. Implement the minimum code necessary (`Green`).
4. Run the tests again until they pass.
5. Refactor the implementation while keeping the tests passing (`Refactor`).
6. Run the related suite before finishing the task.

The test must validate the contract and the desired behavior, and must not be artificially adapted to the implementation. A task can only be considered complete after the full cycle is evidenced.

### Sequencing principle: walking skeleton

Task order must prioritize whatever becomes **testable/visible as early as possible**, delivering a thin skeleton and fleshing it out with each task. Never leave the user without something to open/run until the last task.

- **Frontend:** T1 creates the screen skeleton (route + empty page, already navigable). T2 adds the table (even with mocked/empty data). T3 adds the button/action. T4 adds the modal/form the button opens (even without a working submit). T5+ connects the form to the real integration (submit, validations, API call). Each task must result in something the user can open on screen and see the difference.
- **Backend (CRUD):** start with the simplest method that closes an end-to-end cycle first — usually the **GET** (Controller → Service → Repository), since it's the easiest to test manually. Then POST, PUT/PATCH, DELETE, in that order of increasing complexity.
- Dependencies between tasks (`Depends on`) must reflect this order — a task must never depend on something that only exists after it.
- **Human gate for complex flows:** if a layer (typically a Service) is too complex to break down into a single testable task, **stop and ask the user** how they prefer to slice that step before writing the task. Do not decide the slicing of complex flows on your own — propose 2-3 alternative cuts and ask them to choose.

```markdown
# [Feature Name] — Tasks

## T1 — [Short title]  ← Domain or Application
**Objective:** [One sentence]

**Validation — Tests:**
- [ ] Test file `[ClassNameTests]` created
- [ ] Scenario: [situation] → [expected result]
- [ ] Scenario: [edge/boundary situation] → [expected result]
- [ ] Class coverage ≥ 85%

**Validation — Behavior:**
- [ ] [Observable, binary criterion: passes or not]

---

## T2 — [Short title]  ← Infrastructure / Migration / Config / Controller
**Objective:** [One sentence]
**Depends on:** T1

**Validation — Behavior:**
- [ ] [Verifiable criterion]
```

See the full example: [references/TASKS.md](references/TASKS.md)

---

## How to use this skill

This skill is **sequential and gated by validation**. You produce **one document at a time** and **STOP** at the end of each phase, waiting for the user's explicit approval before moving on. Never write the DESIGN before the SPEC is approved, nor the TASKS before the DESIGN is approved.

### Mandatory flow

```
SPEC ──▶ [🛑 STOP: validation] ──▶ DESIGN ──▶ [🛑 STOP: validation] ──▶ TASKS ──▶ [🛑 STOP: validation]
              ↑ iterate until OK              ↑ iterate until OK                  ↑ iterate until OK
```

### Step by step

1. **Identify the scope** — small (≤3 files) → the SPEC alone may be enough; medium/large → SPEC + DESIGN + TASKS. Confirm with the user which path to follow.

2. **SPEC phase**
   - Ask the business questions before writing: "What is the business problem? Who uses it? What is not included?"
   - Write **only** the SPEC.md.
   - 🛑 **STOP.** Present the document and ask explicitly: *"Is the SPEC approved? Can I move on to the DESIGN?"*
   - **Iterate** on the SPEC based on the feedback. Only move forward when the user approves explicitly.

3. **DESIGN phase** (only starts after the SPEC is approved)
   - Ask the technical questions: "Which components exist? Are there patterns to follow? What are the technical constraints?"
   - Define in `DESIGN.md` a **Unit Tests** section with the expected test file and an objective list of the scenarios that will be covered.
   - Write **only** the DESIGN.md.
   - 🛑 **STOP.** Ask: *"Is the DESIGN approved? Can I move on to the TASKS?"*
   - **Iterate** on the DESIGN based on the feedback. Only move forward when the user approves explicitly.

4. **TASKS phase** (only starts after the DESIGN is approved)
   - Ask the sequencing questions: "Which steps have dependencies? How do we validate each one?"
   - Apply the **Sequencing principle: walking skeleton** (see the section above) — order the tasks by what becomes testable earliest, not by the layer that is "most logical" to implement first.
   - If you identify a step too complex to become an isolated testable task (e.g. a Service with a heavily branched flow), **stop and open a human gate**: describe the reason for the complexity and ask the user how they prefer to slice that step before continuing to write the tasks.
   - Write **only** the TASKS.md.
   - 🛑 **STOP.** Ask: *"Are the TASKS approved?"*
   - **Iterate** based on the feedback.

5. **CONTRACT phase** (after the TASKS are approved)
   - Create `contract.md` in the feature's folder.
   - `contract.md` must consolidate, simply and objectively, all requirements, Design decisions, and criteria needed for an independent QA validation.
   - Include preconditions, execution steps, expected result, and approval criteria for each functional requirement, integration, security concern, configuration, and relevant behavior.
   - The document must be executable by a new agent without depending on the context of this conversation.
   - The contract's final result must contain only the status `Approved` or `Rejected`.
   - The QA agent must produce, at the end, an objective mini-report containing the status and the improvement points or failures found.

### Gate rules
- **Never** skip a gate, and never generate two documents in the same response.
- **Approval must be explicit.** Silence, an ambiguous "ok cool", or a question do not count as approval — if in doubt, ask.
- If the user asks to "do it all at once", confirm that they are waiving the gates before proceeding.
- **Flag when something from the SPEC is leaking into the DESIGN** and vice versa (see the Golden rule at the top).

### Activation triggers
- "spec this feature", "write the spec", "document this"
- "write the design", "how to implement"
- "create the tasks", "break it into tasks"
- "sdd [feature description]"
