# Design Principles Reference

> **Purpose:** Structural axioms for modules, components, and hierarchies, with the rent every abstraction must pay.
> **Use when:** Reviewing a module structure or settling an abstraction debate.
> **Does not cover:** Product backlog ranking or marketing requirements.

---

## 1. SOLID, checked per decision

| Axiom | Check on the structure under review |
| :--- | :--- |
| Single responsibility | It has one owner and one reason to change |
| Open to extension | It is extended by composition |
| Substitution | A substitute works wherever the original works |
| Narrow interfaces | No caller depends on members it does not use |
| Dependency direction | Dependencies point the intended way |

Cite the axiom behind each decision. A decision with no cited axiom is not finished.

## 2. The price of an abstraction

| Rule | Detail |
| :--- | :--- |
| Single responsibility beats DRY when they conflict | One owner is better than shared coupling. Clever sharing is rejected |
| Duplication beats hasty coupling | Mild duplication is cheap to carry. A wrong abstraction is not |
| New surface needs YAGNI evidence | Require a current requirement. Stop on speculative features |
| Every abstraction pays rent or is deleted | Record a keep or delete call for each one |

## 3. Data and behavior

| Rule | Detail |
| :--- | :--- |
| Law of Demeter | Limit calls to direct collaborators |
| Tell, do not ask | Send commands instead of pulling data out to decide |
| True encapsulation | State is reached only through the owner |
| Data or object, not both | An anemic hybrid is split |
| Pure core, imperative shell | Side effects stay at the edges |

## 4. Review record

```markdown
# Design Review

- **Verdicts:** [Axiom per decision]
- **Abstractions:** [Rent audit]
- **Boundaries:** [Data and behavior notes]
```

## 5. Gate

- [ ] Axioms cited per decision.
- [ ] Abstractions pay rent or die.
- [ ] Data and behavior separated.
- [ ] Zero em dashes in the deliverable.
- [ ] Approval recorded before deleting files, adding dependencies, changing schemas, pushing or publishing, or applying infrastructure, cluster, or production changes.

## 6. Calibration

- Simple structures first. Abstractions earn their entry.
- Too little: structuring code without cited axioms.
- Too much: refactoring a codebase nobody asked to refactor.
- When asked to build or fix, apply the plan and run the project checks. When asked only for a plan or review, stop at the deliverable.

## 7. Example

**Question:** "Should we abstract these three similar flows?"
**Answer:** Keep the duplication until the third repeat, and schedule the rent audit.
