# Verifiable goals

Turn each requirement into something you can check, then work until the check passes.

## Choose the check first

| Kind of work | What proves it |
| --- | --- |
| New rule on incoming data | Bad data is rejected and good data passes, shown by a test |
| Defect | The failure is shown on demand before the fix and cannot be shown after it |
| Restructuring | The same test run is green on both sides of the edit |
| Anything else | A named command or observation and its expected result |

## No test framework

Do not add one without approval. Use a command or an observation instead.

## Multi-step work

Write a short plan first. Give every step its own check, and do not start the next step while the
current check fails.

## When there is no check

If you cannot name how to tell that a requirement is met, ask the user what done looks like. Do not
report it as done on the strength of reading the code.
