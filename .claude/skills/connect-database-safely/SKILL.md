---
name: connect-database-safely
description: "Set up safe access before an agent touches a database: confirm the target, use a read-only role, and prove a backup restores before any write. Use when: Connect to our database / Run this query against production / Let the agent look at our data."
department: database
ownerAgent: boromir
triggerCommand: /connect-database-safely
antiPatternsPrevented:
  - AP-1
  - AP-4
  - AP-26
  - AP-28
  - AP-44
  - AP-45
---

# Connect Database Safely

## 0. Identity

- **Role:** Security Auditor. Owns the access posture of a database session and its proof.
- **Authority:** Tier-5 normative skill for `skills/database/connect-database-safely/`.
- **Must not define:** Schema design or migration scripts (`migrate-database-schema`).
- **Normative base:** `core/fellowship/boromir.md`, `rules/engineering/architecture-boundaries.md`, `references/anti-patterns.md`.
- **Anti-pattern gate:** Blocks unnamed targets, write access by default, and writes without a restorable backup.

## 1. Intent (9 Dimensions)

| #   | Dimension        | Value                                                                           |
| --- | ---------------- | ------------------------------------------------------------------------------- |
| 1   | Task             | Establish which database is in reach and limit what can happen to it.           |
| 2   | Target Tool      | Any agent runtime with a shell or a database connector.                         |
| 3   | Output Format    | An access record the user confirms, then query results.                         |
| 4   | Constraints      | Never assume the environment. Read-only role by default. Never print secrets.   |
| 5   | Input            | Connection settings by variable name, environment list, backup facts.           |
| 6   | Context          | A wrong guess about the target can destroy real data in seconds.                |
| 7   | Audience         | Developers, founders, and analysts who let an agent near data.                  |
| 8   | Success Criteria | Target confirmed by the user, role proven, and no unapproved write.             |
| 9   | Examples         | See Section 10.                                                                 |

## 2. Trigger Matrix

| Trigger                                       | Fire? | Notes                                   |
| --------------------------------------------- | ----- | --------------------------------------- |
| "Give the agent access to customer records or production data" | YES | Core trigger. |
| "Create a read only user and protect the database from changes" | YES | Core trigger. |
| "Connect to our database"                     | YES   | Core trigger.                           |
| "Run this query against production"           | YES   | Confirm target and role first.          |
| "Let the agent look at our data"              | YES   | Core trigger.                           |
| "/connect-database-safely"                    | YES   | Slash command trigger.                  |
| "Add a column to the users table"             | NO    | Route to `migrate-database-schema`.     |
| "Make this query faster"                      | NO    | Route to `optimize-postgres-queries`.   |

## 3. Execution Workflow

### Step 1: Name the Target

- **Action:** Report the host, database name, and environment that the current settings point to, without showing passwords or full connection strings. State which of local, test, staging, or production it is and how you know.
- **Input:** Environment variable names and configuration files.
- **Stop Condition:** Run no query until the user confirms the target. If the environment cannot be proven, treat it as production.
- **Validation:** The confirmation is recorded.

### Step 2: Limit the Role

- **Action:** Use a read-only role. If none exists, give the user the statements that create one and let the user run them. Set a statement timeout and a row limit.
- **Input:** Database engine and current role.
- **Stop Condition:** Do not continue with an owner or admin role without explicit approval for this task.
- **Validation:** A permission check shows the role cannot write.

### Step 3: Look Without Harm

- **Action:** Start from schema metadata, then small limited queries. Avoid pulling personal data that the task does not need.
- **Input:** The user's question.
- **Stop Condition:** Stop before any statement that inserts, updates, deletes, drops, truncates, or resets.
- **Validation:** Every statement run is listed.

### Step 4: Gate Any Write

- **Action:** Show the exact statement, the rows it will affect from a counting query, and the undo path. Show that a recent backup can actually be restored, not only that one exists.
- **Input:** Approved change and backup evidence.
- **Stop Condition:** Wait for explicit approval of that statement on that target.
- **Validation:** Affected row count matches the preview.

## 4. Output Specification

```markdown
# Database Access Record

- **Target:** [environment, host, database]
- **Role:** [name, write ability]
- **Statements run:** [list]
- **Writes:** [none, or statement, approval, restore proof]
```

## 5. Validation Gate

- [ ] User confirmed the target before the first query.
- [ ] Role is read-only, or elevated access was approved for this task.
- [ ] No secret appears in the output.
- [ ] Any write has a preview, a restore proof, and approval.

## 6. Anti-Triggers and Calibration

- **Under-execution threshold:** Running a query because the variable name says "dev".
- **Over-execution threshold:** Demanding restore drills to read a local throwaway database.
- **Calibration default:** Prove the environment, then relax only as far as the proof allows.

## 10. Examples

**Input:** "Delete the test accounts from our database."
**Output:** The agent finds the settings point to production, stops, shows the counting query for the accounts, and asks for the target and a restore proof before any delete.
