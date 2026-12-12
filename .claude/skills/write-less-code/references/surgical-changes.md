# Surgical changes

The reuse ladder decides how much new code to write. These rules decide how much existing code to
touch. Apply them whenever you edit a file that already exists.

## Rules

1. Each edit must answer to a requirement. Undo any edit you cannot tie to one.
2. Keep your hands off nearby code that merely looks improvable, including its comments and layout.
3. Working code stays as written unless the task is to restructure it.
4. Write the way the file already reads, even if your habit differs.
5. Clean up after yourself: anything your edit orphaned goes.
6. Older unused code is not yours to clear. Report it and wait to be asked.

## Check before reporting

Read the diff, including files a formatter or generator touched. For each hunk, name the
requirement it serves. Revert the hunks that serve none, and list anything you noticed but left
alone. Keep hunks produced by the project's required formatter or code generator, and list them.

## When a wider change is needed

If the task cannot be done without changing unrelated code, stop and say why, then wait for the
user's decision.
