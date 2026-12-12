# Pattern Choice Reference

> **Purpose:** Decide the shape of one code-level design problem and record the trade-off.
> **Use when:** A change is hard to make because of how the code is shaped.
> **Companions:** [smell-catalog.md](smell-catalog.md), [idioms-by-language.md](idioms-by-language.md), and [pattern-sources.md](pattern-sources.md).
> **Does not cover:** Distributed and cloud patterns such as circuit breakers and retries (`resilience-guide` and `serverless-guide` skills), domain modeling (`domain-driven-design-guide`), layer boundaries (`clean-architecture-guide`), function-level structure (see [function-shape.md](function-shape.md)), or language style rules.
> **Also asked here:** "Which design pattern fits?", "Refactor this switch into a pattern" (first check that the switch is a problem), "Is this Singleton a problem?", and "Is this over-engineered?" (use the removal signals). One design problem per run, never the whole codebase. "Implement it now" gets the record first.

---

## 1. Principles of judgment

- Give the target language and version, the code or its description, the hard change, and the tests that cover it.
- The smell comes before the pattern. A pattern chosen without a named force adds indirection with no payoff.
- The language feature is tried first. Many classic patterns cover a missing feature, so a closure, a module, or a sum type often replaces the class structure.
- Prefer the smaller construct. "No pattern" is a valid and complete result.
- A catalog-first search is rejected: it starts from a solution and looks for a place to use it.

## 2. Steps

| Step                 | Action                                                                                                                                                                                             | Stop and ask or halt when                                                                                       | Done when                                                                 |
| :------------------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | :-------------------------------------------------------------------------------------------------------------- | :------------------------------------------------------------------------ |
| Narrow the context   | Record language and version, the target, and the change that is hard today. Read the target and its direct collaborators only, then the matching rows of the two tables                            | The language is unknown, no concrete hard change is named, or the request holds more than one design problem    | Language, target, and hard change are written down                        |
| Name smell and force | Name the smell with its lines. Name what varies, how often it changed, and the next known change. Count variants                                                                                   | No smell, one variant with no second scheduled, or the only reason is possible future need. Decide "no pattern" | The smell cites file and line. The force cites a past or scheduled change |
| Compare options      | In order: 1. leave as is, 2. rename or extract a function, 3. a language feature, 4. one pattern. Stop at the first that removes the smell. If an abstraction is the problem, consider inlining it | Two options tie on a product fact only the user knows. Never combine two patterns in one record                 | At least two options compared, the cheapest that works chosen             |
| Write the decision   | Use the target language's constructs. List participants, refactoring steps, and the test proving behavior is unchanged after each. Say when to revisit                                             | No test covers the code. Report it and recommend characterization tests first                                   | Each step can be verified alone                                           |
| Hand off             | Check the gate, present the record, wait for approval                                                                                                                                              | Modify no file before approval                                                                                  | Approval or revision recorded                                             |

## 3. Decision record

```markdown
# Pattern Decision Record: [Target type or module]

- **Language and version:** [Value]
- **Decision:** [No pattern | Language feature: name | Pattern: name | Remove abstraction: name]

## Problem

- **Smell:** [Name], at [file:line]
- **Force:** [What varies, how often it changed, next known change]
- **Variants today:** [Count]

## Options considered

| #   | Option | Cost | Verdict and reason |
| --- | ------ | ---- | ------------------ |

## Chosen structure

- **Participants:** [Types, functions, or modules with their roles]
- **Idiom used:** [Construct of the target language]

## Refactoring steps

1. [Step]. Verified by [test or command].

## Trade-off accepted

- [What gets harder]

## Revisit when

- [Observable condition]
```

## 4. Gate

- [ ] Language and version stated.
- [ ] One design problem and one decision.
- [ ] Smell cites file and line. Force cites a real or scheduled change.
- [ ] At least two options compared in rising order of cost, including "leave as is".
- [ ] The structure uses the idiom of the target language.
- [ ] Each refactoring step names its verification.
- [ ] Trade-off and revisit condition present.
- [ ] No claim about a pattern or language cites a source outside the source list without a link.
- [ ] No files modified while deciding. Zero em dashes.

## 5. Calibration

- Too little: naming a pattern with no smell, force, or comparison.
- Too much: recommending several patterns, redesigning neighbors, or writing the implementation.

## 6. Example

**Input:** "This TypeScript 5 function has a switch on `paymentMethod` with card, bank, and wallet. We add a fourth method next sprint. Which pattern?"

**Output:**

```markdown
# Pattern Decision Record: processPayment

- **Language and version:** TypeScript 5
- **Decision:** Language feature: lookup map of functions

## Problem

- **Smell:** Switch Statements, at src/payments/process-payment.ts:14
- **Force:** The payment method varies. Three variants exist. A fourth is scheduled next sprint.
- **Variants today:** 3

## Options considered

| #   | Option                                                                | Cost   | Verdict and reason                                                           |
| --- | --------------------------------------------------------------------- | ------ | ---------------------------------------------------------------------------- |
| 1   | Leave as is                                                           | None   | Lost. Each new method edits the same function.                               |
| 2   | Extract one function per branch                                       | Low    | Partial. Removes length, keeps the switch.                                   |
| 3   | Map from method to handler function, typed as a Record over the union | Low    | Won. Adding a method adds one entry, and the compiler reports a missing one. |
| 4   | Strategy with an interface and three classes                          | Medium | Lost. Handlers hold no state, so classes add structure with no gain.         |

## Refactoring steps

1. Extract each branch into a named function. Verified by the existing payment tests.
2. Build the Record and replace the switch with a lookup. Verified by the same tests and the type check.

## Trade-off accepted

- Handlers must share one signature.

## Revisit when

- A handler needs its own state or lifecycle. Move that handler to a class behind the same signature.
```

**Failure case:** The user says "make this class a Singleton so it is easy to reach everywhere". The review names the force as shared access, compares passing the instance as a parameter and constructor injection first, and records why global state lost. It does not return a Singleton without that comparison.
