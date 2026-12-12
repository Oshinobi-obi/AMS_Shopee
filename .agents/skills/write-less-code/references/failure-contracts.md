# Failure Contracts Reference

> **Purpose:** Owned error types, chained causes, and one logging point, so failures are predictable and readable.
> **Use when:** Designing error contracts, or fixing swallowed errors, duplicate logs, or vendor exceptions leaking into domains.
> **Does not cover:** Business domain rules or log transport setup.

---

## 1. Why

| Rule | Instead of | Reason |
| :--- | :--- | :--- |
| Contract first | Scattered catches | Callers depend on documented throws. Surprise failures are rejected |
| Adapter translation | Leaked vendor types | A provider can be swapped. Foreign exceptions stay out of domains |
| Log at one boundary | Log and rethrow | Each failure is recorded once |

## 2. Contract failures first

- Define the thrown types for each function, with tests that assert the throws, before the logic exists.
- Keep algorithms linear, with handling at a single boundary.
- Stop when throws are undocumented.

## 3. Translate at boundaries

- Wrap third-party exceptions in domain types behind adapters, keeping the cause chained.
- Narrow caught unknown values explicitly.
- Never swallow silently. No empty catch.
- Stop when a vendor type escapes into a domain.

## 4. Log once

- Log only at the boundary that stops the error.
- No log-and-rethrow duplicates.
- Throw for real breakage. Use a result type for an expected absence.
- Stop on duplicate log points or on throws used for control flow.

## 5. Plan record

```markdown
# Error Plan

- **Contracts:** [Throw map]
- **Translation:** [Adapter map]
- **Logging:** [Single-point notes]
```

## 6. Gate

- [ ] Contracts documented per function.
- [ ] Causes chained on every rethrow.
- [ ] One logging point per boundary.
- [ ] Zero em dashes in the deliverable.
- [ ] Approval recorded before deleting files, adding dependencies, changing schemas, pushing or publishing, or applying infrastructure, cluster, or production changes.

## 7. Calibration

- Contract first, handle once.
- Too little: throwing without a contract.
- Too much: redesigning domains nobody asked to change.
- When asked to build or fix, apply the plan and run the project checks. When asked only for a plan or review, stop at the deliverable.

## 8. Example

**Request:** "Our logs triple-count errors and vendor types leak everywhere."
**Result:** A plan with documented throws, adapter translation, and one logging point.
