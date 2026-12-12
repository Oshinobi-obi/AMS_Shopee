# Naming Rules Reference

> **Purpose:** Naming precision and identifier meaning across frontend, backend, and database layers, enforced by lint.
> **Use when:** Declaring variables, functions, types, components, or tables, reviewing negative boolean flags, or configuring linter naming rules.
> **Applies to:** TypeScript, Python, Go, SQL. Tooling: ESLint, Biome, Ruff, golangci-lint.
> **Does not cover:** Function complexity (see [function-shape.md](function-shape.md)), networking protocols, or storage tuning.

---

## 1. Casing

| Item | Style | Examples |
| :--- | :--- | :--- |
| Files and folders, all languages | lowercase `kebab-case` | `order-service.ts`, `auth-wizard/` |
| Classes, types, interfaces | `PascalCase` | `OrderProcessor`, `UserProfile` |
| Variables and functions in TypeScript, Go, Java | `camelCase` | `userSession`, `calculateTotal` |
| Variables and functions in Python, Rust, SQL | `snake_case` | `user_session`, `calculate_total` |
| Global constants, all stacks | `UPPER_SNAKE_CASE` | `MAX_RETRY_ATTEMPTS`, `DEFAULT_PAGE_SIZE` |

## 2. Meaning

**Positive booleans.** Name a boolean with positive intent and an auxiliary verb: `isEnabled`, `isVisible`, `hasPermission`, `canSubmit`. Never use a negative name (`isNotActive`, `disabled`), which leads to `!isDisabled`. At most one negation keeps a condition readable.

**One verb per operation.**

| Verb | Use for |
| :--- | :--- |
| `fetch` | Asynchronous network or remote calls |
| `get` | Synchronous in-memory access |
| `delete` | Permanent destruction of a resource |
| `remove` | Detaching an element from a collection |

**Symmetric pairs.** `open`/`close`, `start`/`stop`, `enable`/`disable`, `subscribe`/`unsubscribe`, `show`/`hide`.

**Scope and length.** Single letters only in loops of 1 to 3 lines. Global and exported symbols are spelled out without cryptic abbreviations.

**Domain language.** The same domain term is used in the UI, the API, and the database schema.

**Layer prefixes** beat guessing from suffixes across a codebase with several languages.

## 3. Steps

| Step | Action | Done when |
| :--- | :--- | :--- |
| Casing and scope audit | Check casing against the language idiom and length against scope | Exported symbols are fully spelled out |
| Boolean normalization | Invert negative flags into positive ones | No double negatives such as `!isUnverified` |
| Domain vocabulary | Compare names with the domain terms | Terms match across UI, API, and schema |

## 4. Linter configuration

```json
// biome.json (Enforcing Naming Conventions via Linter)
{
  "$schema": "https://biomejs.dev/schemas/1.8.0/schema.json",
  "linter": {
    "enabled": true,
    "rules": {
      "style": {
        "useNamingConvention": {
          "level": "error",
          "options": {
            "strictCase": true,
            "conventions": [
              {
                "selector": { "kind": "variable" },
                "formats": ["camelCase", "CONSTANT_CASE"]
              },
              {
                "selector": { "kind": "function" },
                "formats": ["camelCase"]
              },
              {
                "selector": { "kind": "typeLike" },
                "formats": ["PascalCase"]
              }
            ]
          }
        }
      }
    }
  }
}
```

## 5. Good and bad

```typescript
// FAIL: Cryptic abbreviations, negative boolean, inconsistent verb
const uData = await getRemoteUsers();
if (!uData.isNotActive) {
  delUser(uData.id);
}

// PASS: Descriptive names, positive boolean, canonical verb
const userProfile = await fetchRemoteUser(userId);
if (userProfile.isActive) {
  await deleteUser(userProfile.id);
}
```

## 6. Gate

- [ ] Source files and directories use lowercase `kebab-case`.
- [ ] Variables and functions follow the language casing.
- [ ] Booleans start with `is`, `has`, `can`, or `should`.
- [ ] No negative boolean names or double negatives.
- [ ] `fetch` versus `get` and `delete` versus `remove` are applied consistently.
- [ ] Linter rules enforce naming in CI.
