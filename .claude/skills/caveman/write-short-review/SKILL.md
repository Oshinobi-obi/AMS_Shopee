---
name: write-short-review
description: "Generate dense one-line PR review findings formatted as L<line>: <severity>: <problem>. <fix>. Use when: User requests concise code review findings."
department: workflow
ownerAgent: legolas
triggerCommand: /write-short-review
antiPatternsPrevented:
  - AP-1
  - AP-6
  - AP-18
---

# Caveman Review Generator

## 0. Identity

- **Role:** One-line code review finding generator under `skills/workflow/caveman/`.
- **Authority:** Sub-skill of `skills/workflow/caveman/`.
- **Must not define:** Normative tier-4 standards in `core/fellowship/`.
- **Normative base:** `core/fellowship/legolas.md`, `references/anti-patterns.md`.

---

## 1. Intent

`L<line>: <severity>: <problem>. <fix>.`

- **Severity Levels:** `bug`, `risk`, `style`, `nit`
- **Rule:** Exactly one line per finding. Zero conversational padding.

---

## 2. Trigger Matrix

| Scenario                                   | Decision | Action                                                       |
| ------------------------------------------ | -------- | ------------------------------------------------------------ |
| User requests concise code review findings | YES      | Emit one-line findings with line, severity, problem, and fix |
| User asks for long-form narrative review   | NO       | Route to standard review mode                                |

---

## 3. Execution Workflow

- Parse the diff or snippet for concrete issues.
- Classify each issue severity.
- Emit one finding per line in the required format.

---

## 4. Output Specification

```text
L14: style: banned word detected. Replace with direct phrasing.
L42: risk: null reference possible before check. Add guard condition.
L88: nit: long function spans multiple domains. Extract helper function.
```

---

## 5. Validation Gate

- [ ] Each finding includes line, severity, problem, and fix
- [ ] One finding per line
- [ ] No conversational filler

---

## 6. Anti-Triggers

- Do not emit findings without a concrete code location.
