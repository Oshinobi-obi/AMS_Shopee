# File Splitting Reference

> **Purpose:** Split one large file into single-responsibility modules without changing behavior, and update every consumer. Small modules keep an agent's context cheap and avoid truncation.
> **Use when:** A file exceeds 300 lines, holds several distinct domains, or the user asks to make it easier to edit.
> **Does not cover:** Rewriting logic, fixing bugs, or adding features.

---

## 1. Fit

| Request | Split? |
| :--- | :--- |
| File exceeds 300 lines | Yes |
| File holds several distinct domains | Yes |
| "Make this file easier for AI to edit" | Yes |
| Move the logic to a new paradigm | No. Structure only |
| Fix a bug inside a large file | No. Split first, then fix in the new module |
| Add a feature | No |

## 2. Constraints

- Preserve logic, side effects, and return values exactly.
- Each new file is under 250 lines and has one job.
- No barrel exports (`export *`).
- The original file is deleted and every consumer import is updated.
- Responsibility boundaries come before line counts.
- Never mix a refactor with feature work.

## 3. Steps

| Step | Action | Stop when | Done when |
| :--- | :--- | :--- | :--- |
| Analyze | Find the boundaries: classes, utility functions, UI components, unrelated types | The file is one cohesive domain under 250 lines. Do not split | Each unit has a named responsibility |
| Design | Plan the new files, one job each, under 250 lines | A planned file pairs unrelated jobs. Split again | Every file has one responsibility |
| Extract | Create the files and copy logic exactly | A logic change would be needed to compile. Report it | Modules compile and behave as before |
| Wire | Update imports between the new files | A cycle appears. Partition again | The import graph is acyclic |
| Update consumers | Delete the original and point every consumer at the new modules | A consumer cannot be located. Ask | Search finds no reference to the old file |

## 4. Report

- **New file structure:** tree of created modules.
- **Import updates:** each path change in each consumer.
- **Executed:** files created and the original deleted.

## 5. Gate

- [ ] Each new file under 250 lines with one clear responsibility.
- [ ] Zero behavior change.
- [ ] Original file deleted, with no dangling references.
- [ ] All consumer imports updated explicitly.
- [ ] Zero barrel exports.
- [ ] Import graph acyclic and the project builds.

## 6. Calibration

- A split is purely structural. If behavior must change, that is a separate task.
- Too little: splitting the obvious first domain and leaving a 400-line remainder.
- Too much: rewriting logic, fixing bugs, adding features or patterns, or adding barrels.

## 7. Examples

**Request:** "Refactor `utils.ts` (800 lines) to keep the context cheap."
**Result:** Three domains are found (math, strings, dates). `math.ts`, `strings.ts`, and `dates.ts` receive the logic unchanged, `utils.ts` is deleted, and every importer is updated.

**Failure case:** The logic depends on an internal closure the split cannot reproduce without a logic change. Stop and report the conflict.
