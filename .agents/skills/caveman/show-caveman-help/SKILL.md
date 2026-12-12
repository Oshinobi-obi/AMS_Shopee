---
name: show-caveman-help
description: "Quick reference cheatsheet for Caveman commands, intensities, and sub-skills. Use when: User asks how to invoke Caveman modes or sub-skills."
department: workflow
ownerAgent: legolas
triggerCommand: /show-caveman-help
antiPatternsPrevented:
  - AP-1
  - AP-6
  - AP-18
---

# Caveman Help Reference

## 0. Identity

- **Role:** Reference cheat sheet for Caveman suite under `skills/workflow/caveman/`.
- **Authority:** Sub-skill of `skills/workflow/caveman/`.
- **Must not define:** Normative tier-4 standards in `core/fellowship/`.
- **Normative base:** `core/fellowship/legolas.md`, `references/anti-patterns.md`.

---

## 1. Intent

- Provide a compact operator reference for Caveman modes and sub-skills.

---

## 2. Trigger Matrix

| Scenario                                            | Decision | Action                                             |
| --------------------------------------------------- | -------- | -------------------------------------------------- |
| User asks how to invoke Caveman modes or sub-skills | YES      | Return quick-reference command mapping             |
| User asks for deep implementation details           | NO       | Route to relevant technical skill or documentation |

---

## 3. Execution Workflow

- Identify whether user needs command list, intensity behavior, or routing help.
- Return only the relevant command set and invariants.
- Keep guidance concise and operational.

---

## 4. Output Specification

- Return Markdown command table plus required invariants.

---

## 5. Validation Gate

- [ ] Commands are accurate and current
- [ ] Guidance remains concise and direct
- [ ] Output includes key invariants

---

## 6. Anti-Triggers

- Do not provide speculative commands that are not defined.

---

## 10. Commands Reference

| Command              | Action                                           |
| :------------------- | :----------------------------------------------- |
| `caveman lite`       | Activate zero-filler complete sentences          |
| `caveman full`       | Activate default compressed style with fragments |
| `caveman ultra`      | Activate maximum compression mode                |
| `caveman off`        | Deactivate compression and restore normal tone   |
| `write-short-commit` | Generate concise Conventional Commit message     |
| `write-short-review` | Generate one-line review findings                |
| `compress-docs`      | Compress targeted Markdown document              |

---

## 11. Invariants

- Code blocks, commands, and paths remain untouched.
- Critical logic qualifiers (`not`, `never`, `no`) are never dropped.
- Writing standards from `references/anti-patterns.md` remain in effect.
