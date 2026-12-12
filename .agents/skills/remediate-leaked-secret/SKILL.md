---
name: remediate-leaked-secret
description: "Handle an exposed key, token, or password: revoke it at the provider, replace it, check for misuse, then clean up. Use when: I committed an API key / A token is visible in our logs / The secret scanner raised an alert."
department: security
ownerAgent: boromir
triggerCommand: /remediate-leaked-secret
antiPatternsPrevented:
  - AP-1
  - AP-4
  - AP-14
  - AP-28
  - AP-44
  - AP-45
---

# Remediate Leaked Secret

## 0. Identity

- **Role:** Security Auditor. Owns the order of response to an exposed credential.
- **Authority:** Tier-5 normative skill for `skills/security/remediate-leaked-secret/`.
- **Must not define:** Secret manager operation (`vault-secrets-guide`) or full incident command (`respond-to-incident`).
- **Normative base:** `core/fellowship/boromir.md`, `rules/engineering/architecture-boundaries.md`, `references/anti-patterns.md`.
- **Anti-pattern gate:** Blocks treating a deleted line as a fix and printing the secret again.

## 1. Intent (9 Dimensions)

| #   | Dimension        | Value                                                                             |
| --- | ---------------- | --------------------------------------------------------------------------------- |
| 1   | Task             | Make the exposed value useless, then repair what depended on it.                  |
| 2   | Target Tool      | Any agent runtime with repository access.                                         |
| 3   | Output Format    | A checklist with owner, status, and evidence per step.                            |
| 4   | Constraints      | Never print, copy, or paste the secret value. The user acts in provider consoles. |
| 5   | Input            | Where it leaked, which service it belongs to, who can reach that place.           |
| 6   | Context          | Once exposed, a value must be considered known, whatever happens to the history.  |
| 7   | Audience         | Anyone, including people who have never rotated a key.                            |
| 8   | Success Criteria | Old value revoked, consumers updated, usage checked, recurrence blocked.          |
| 9   | Examples         | See Section 10.                                                                   |

## 2. Trigger Matrix

| Trigger                                                                    | Fire? | Notes                           |
| -------------------------------------------------------------------------- | ----- | ------------------------------- |
| "A password, credential, or access key was exposed in a public repository" | YES   | Core trigger.                   |
| "An env file with credentials was pushed or shared"                        | YES   | Core trigger.                   |
| "I committed an API key"                                                   | YES   | Core trigger.                   |
| "A token is visible in our logs"                                           | YES   | Core trigger.                   |
| "The secret scanner raised an alert"                                       | YES   | Core trigger.                   |
| "/remediate-leaked-secret"                                                 | YES   | Slash command trigger.          |
| "Set up a secrets manager"                                                 | NO    | Route to `vault-secrets-guide`. |
| "Our site is down"                                                         | NO    | Route to `respond-to-incident`. |

## 3. Execution Workflow

### Step 1: Locate Without Repeating

- **Action:** Record the file, line, commit, or log where the value appears, and the service it opens. Refer to it by type and last four characters at most.
- **Input:** The alert or the user's report.
- **Stop Condition:** Do not output the value, even to confirm it.
- **Validation:** The report holds no usable secret.

### Step 2: Revoke First

- **Action:** Tell the user how to revoke or rotate the credential in the provider's console, and wait. Do this before any code or history change.
- **Input:** Provider name and credential type.
- **Stop Condition:** Do not continue to cleanup while the old value still works.
- **Validation:** The user confirms revocation.

### Step 3: Replace and Reconnect

- **Action:** List every place that used the old value, such as services, CI settings, and local files. Move the new value into environment settings or a secret manager. Add ignore rules and a placeholder example file.
- **Input:** Code search by variable name.
- **Stop Condition:** Ask before changing CI, cluster, or production settings.
- **Validation:** A named check shows each consumer works.

### Step 4: Check for Misuse

- **Action:** Point the user to the provider's access or billing logs for the exposure window. Escalate to incident response if there is unknown use.
- **Input:** First exposure time and revocation time.
- **Stop Condition:** Route to `respond-to-incident` on any sign of use.
- **Validation:** The result of the log check is recorded.

### Step 5: Clean Up and Prevent

- **Action:** Remove the value from current files. Explain that rewriting history does not make the old key safe and needs a force push that affects every collaborator. Turn on secret scanning or a pre-commit check.
- **Input:** Repository settings.
- **Stop Condition:** Never rewrite history or force push without explicit approval.
- **Validation:** A test commit with a fake pattern is blocked, or the gap is stated.

## 4. Output Specification

```markdown
# Secret Remediation

- **Exposure:** [where, since when, type]
- **Revoked:** [yes or waiting on user]
- **Consumers updated:** [list with checks]
- **Misuse check:** [result]
- **Prevention:** [what now blocks it]
```

## 5. Validation Gate

- [ ] The secret value appears nowhere in the response.
- [ ] Revocation is confirmed before cleanup.
- [ ] Every consumer is listed.
- [ ] History rewrite happened only with approval, or not at all.

## 6. Anti-Triggers and Calibration

- **Under-execution threshold:** Deleting the line and calling it fixed.
- **Over-execution threshold:** Rewriting history of a shared repository on your own.
- **Calibration default:** Assume the value is known and act on that.

## 10. Examples

**Input:** "Oh no, I pushed my payment key to GitHub."
**Output:** The agent names the file and commit without showing the key, asks the user to roll it in the payment dashboard now, and holds all other steps until that is confirmed.
