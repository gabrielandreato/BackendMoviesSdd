---
name: develop
description: Executes the tasks of an approved TASKS.md through the orchestrator → implementor → verifier cycle, in batch or sequential mode, with TDD. Use when the user says "develop the tasks", "implement T3", "start the development", "run the tasks".
---

# Task Development Workflow

Turns an approved `TASKS.md` into working code. One task at a time, always through the same three roles.

---

## Roles

| Role | Who | Responsibility |
| --- | --- | --- |
| **Orchestrator** | you, the main agent | Reads the task, delegates, routes failures, gates, ticks the checkboxes, reports |
| **Implementor** | `implementor` subagent | Owns the whole TDD cycle: baseline check → tests (Red) → code (Green) → build. Writes and runs |
| **Verifier** | `verifier` subagent | Checks the task's validation items and the acceptance criteria, and reports failures back |

The orchestrator writes no code and judges no result. The implementor never declares its own work approved.

---

## Start

1. Read the feature's `TASKS.md`, plus the project's convention and instruction files.
2. Identify the first task with unchecked validation items and confirm its dependencies are done.
3. **Ask the execution mode before touching anything:**

> Batch or sequential?
> - **Batch** — run every pending task in order, stopping only on a blocking failure, and report at the end.
> - **Sequential** — one task, then stop for your validation before the next.

Wait for the answer. Do not assume a default.

---

## Per-task cycle

1. **Frame** — read the task from the file: objective, scope, validation items. Never work from memory.
2. **Implement** — hand the task to the **implementor**, which runs the full cycle and returns what it changed and what its commands reported.
3. **Verify** — hand the same task to the **verifier**, which checks every validation item and the acceptance criteria behind them, and returns `PASS` or `FAIL` with evidence.
4. **Fix loop** — on `FAIL`, send the verifier's exact findings to the implementor, then send it back to the verifier. Repeat. After **two** rounds on the same finding, stop and bring it to the user.
5. **Close** — tick only the checkboxes the verifier confirmed, and report.

---

## Gates

- **Sequential mode:** after step 5, **STOP** and ask *"Task closed. Approve and move to the next one?"* Explicit approval is required.
- **Batch mode:** continue to the next task; stop only on a blocking failure.
- **Either mode:** stop and ask whenever the task contradicts the design, a dependency is missing, or a choice would change the feature's behavior.

---

## Reporting

```
T3 — <title>
Built:    <files created or changed>
Verified: <what the verifier ran>
Result:   PASS · N tests · <anything the user must know>
```

A task is done when the verifier says so, not when the code looks finished. Report failures with the same honesty as successes.
