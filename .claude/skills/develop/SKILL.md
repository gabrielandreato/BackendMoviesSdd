---
name: develop
description: Executes the tasks of an approved TASKS.md through the orchestrator → implementor → verifier cycle, in batch or sequential mode, with TDD. Use when the user says "develop the tasks", "implement T3", "start the development", "run the tasks".
---

# Task Development Workflow

Turns an approved `TASKS.md` into working code. One task at a time, always through the same three roles.

---

## Roles

| Role | Who | Responsibility | Never |
| --- | --- | --- | --- |
| **Orchestrator** | you, the main agent | Reads the task, decides the cycle, delegates, gates, reports, updates the task checkboxes | Writes production code itself |
| **Implementor** | `implementor` subagent | Writes and edits exactly the code the task specifies, tests included | Runs builds, tests or any command; expands scope; claims the code works |
| **Verifier** | `verifier` subagent | Runs the build and the test suite, reads the logs, audits architecture and requirement coverage, returns `PASS` or `FAIL` with evidence | Edits any file |

The separation is the point: the agent that writes the code never judges it.

---

## Start

1. Read the feature's `TASKS.md`, plus any project instruction or convention file the repository provides.
2. Identify the first task with unchecked validation items and confirm its dependencies are done.
3. **Ask the execution mode before touching anything:**

> Batch or sequential?
> - **Batch** — run every pending task in order, stopping only on a blocking failure, and report at the end.
> - **Sequential** — one task, then stop for your validation before the next.

Wait for the answer. Do not assume a default.

---

## Per-task cycle

Run these steps for every task, in this order:

1. **Frame** — restate the task objective, its scope, and its validation items. Never work from memory of the file.
2. **Red** — delegate to the **implementor**: write only the tests of the task's `Validation — Tests`.
3. **Confirm Red** — delegate to the **verifier**: run the suite and confirm the new tests fail *for the expected reason*, not from a compile error in unrelated code.
4. **Green** — delegate to the **implementor**: write the minimum code that satisfies those tests and the task scope.
5. **Verify** — delegate to the **verifier**: build, full suite, architectural compliance, and every `Validation — Behavior` item. It answers `PASS` or `FAIL` with the failing evidence.
6. **Refactor** — only on `PASS`, and only if it improves the code; re-verify afterwards.
7. **Close** — tick the validation checkboxes that the verifier confirmed, and report the task in three lines: what was built, what the verifier ran, what it returned.

Tasks with no `Validation — Tests` (setup, infrastructure, configuration, documentation) skip steps 2 and 3 and are judged only by their `Validation — Behavior` items.

---

## Gates

- **Sequential mode:** after step 7, **STOP**. Show the report and ask: *"Task closed. Approve and move to the next one?"* An explicit approval is required — silence or a question is not approval.
- **Batch mode:** move straight to the next task; stop only on a blocking failure or a decision that is not yours to make.
- **Either mode:** stop and ask whenever the task contradicts the design, a dependency is missing, or a choice would change the feature's behavior.

---

## When the verifier fails

1. Send the verifier's exact findings back to the implementor — never a summary, never your own diagnosis of the fix.
2. Re-verify.
3. After **two** failed rounds on the same finding, stop and bring it to the user with what was tried and what the logs say.

Never mark a validation item as done on your own reading of the code. Only the verifier's evidence closes an item.

---

## Reporting

Keep it short and factual:

```
T3 — <title>
Built:    <files created or changed>
Verified: <commands the verifier ran>
Result:   PASS · N tests · <anything the user must know>
```

Report failures with the same honesty as successes. A task is done when the verifier says so, not when the code looks finished.
