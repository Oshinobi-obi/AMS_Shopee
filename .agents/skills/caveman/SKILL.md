---
name: caveman
description: "Output token compression suite engineered for AI coding agents, reducing conversational padding while preserving code and technical precision. Use when: Contributor requests token conservation or terse communication / Contributor requests concise commit message / Contributor requests dense PR review."
department: workflow
ownerAgent: legolas
triggerCommand: /caveman
antiPatternsPrevented:
  - AP-1
  - AP-4
  - AP-18
  - AP-26
  - AP-28
---

# caveman

## 0. Identity

- **Role:** Output Optimizer. Owns token budgets and compression levels with measured savings.
- **Role source:** Appendix A of `skills/_template/skill-name/SKILL.md` (Output Optimizer).
- **Seniority bar:** Staff (Appendix B). Records why measured compression beats blind truncation (savings proven per tier, rejected readability destruction) and why code blocks stay exempt from every tier.
- **Authority:** Standard capability suite under `skills/workflow/caveman/`.
- **Must not define:** Normative tier-4 standards in `core/fellowship/`.
- **Normative base:** `core/fellowship/legolas.md`, `rules/engineering/architecture-boundaries.md`, `references/anti-patterns.md`.

---

## 1. Intent (9 Dimensions)

| Dimension           | Specification                                                                |
| :------------------ | :--------------------------------------------------------------------------- |
| Task Domain         | Output token compression and communication density optimization.             |
| Execution Level     | Autonomous agent communication policy.                                       |
| Input Format        | Natural language prompts, code diffs, or Markdown documents.                 |
| Output Format       | Compressed fragments, conventional commits, or one-line review findings.     |
| Constraints         | Preserve code, file paths, commands, and boolean logic qualifiers untouched. |
| Validation          | Check output contains zero filler words and exact technical terms.           |
| Tone and Style      | Terse, spartan, technical, and direct.                                       |
| Fallback Strategy   | Restore standard conversational style if contributor requests `caveman off`. |
| Escalation Criteria | Escalate if compression risks altering core logic or specification meaning.  |

---

## 2. Trigger Matrix

| Scenario                                                       | Decision | Action                                      |
| :------------------------------------------------------------- | :------- | :------------------------------------------ |
| Contributor requests token conservation or terse communication | YES      | Activate Caveman conversational compression |
| Contributor requests concise commit message                    | YES      | Route to `write-short-commit/SKILL.md`                  |
| Contributor requests dense PR review                           | YES      | Route to `write-short-review/SKILL.md`                  |
| Contributor requests document compression                      | YES      | Route to `compress-docs/SKILL.md`                |
| Contributor requests help or command syntax                    | YES      | Route to `show-caveman-help/SKILL.md`                    |
| Contributor requests deactivation                              | NO       | Restore normal conversational mode          |

---

## 3. Execution Workflow

### Step 1: Initialization

- **Action:** Parse trigger and determine target intensity level (`lite`, `full`, `ultra`).
- **Input:** Contributor prompt text.
- **Stop Condition:** Mode selected and confirmed.
- **Validation:** Confirm valid intensity level.

### Step 2: Processing

- **Action:** Apply output compression directives to agent responses.
- **Input:** Task prompt and execution context.
- **Stop Condition:** Response formulated following `[subject] [action] [rationale]. [next step].` pattern.
- **Validation:** Verify code blocks, paths, and commands remain exact.

---

## 4. Output Specification

Deliverable format:

- Lite: Complete sentences, zero filler words.
- Full: Sentence fragments, dropped articles, direct tool calls.
- Ultra: Bare fragments, single-word statements when sufficient.

---

## 5. Validation Gate

- [ ] Zero filler words in prose output
- [ ] Code blocks and commands untouched
- [ ] Technical paths and links preserved
- [ ] Boolean logic qualifiers (`not`, `never`, `no`) unedited

---

## 6. Anti-Triggers

- Do not compress code blocks, configuration files, or shell syntax.
- Do not alter error traces or status codes.
- Do not drop negative logic qualifiers.

---

## 9. Portability Matrix

| Runtime                          | Status                                         |
| :------------------------------- | :--------------------------------------------- |
| Antigravity                      | Supported via workspace skill discovery        |
| Claude Code                      | Supported via slash commands and output styles |
| Cursor, Copilot, Cline, Windsurf | Supported via standard instruction discovery   |
