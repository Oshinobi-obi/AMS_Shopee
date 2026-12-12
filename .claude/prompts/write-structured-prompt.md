# Structured prompt template

Copy the block, fill in what applies and delete the rest. Short requests ("fix the typo on the login page") don't need it.

```text
Goal: [the one result you want]
Deliverable: [what you get: a page change, a SQL script, an answer only]
Context: [site and page, what happens now, screenshot or error text]
Constraints: [what must not change, rules to follow]
Tasks: [numbered, only when there is more than one]
Done when: [how we can tell it works]
```

## Example

```text
Goal: Make the login title readable in dark mode.
Deliverable: CSS change only.
Context: e-PINS login page. The title is navy on a dark card.
Constraints: Light mode stays the same. Use a color the site already has.
Done when: The title is readable in both modes on desktop and phone.
```

## What saves tokens

- Name the site, page or file, so the agent doesn't have to search for it.
- Paste only the error lines that matter, not the whole log.
- Put unrelated tasks in separate sessions.
- Say it once. When two statements conflict, the later one is used.

## For the agent: when a request arrives unstructured

1. Read the whole message first. The real goal is often in the middle.
2. Sort it into the fields above. List details that don't affect the work as "Parked", so nothing is dropped silently.
3. When instructions conflict, use the later one and say so.
4. Routine work: show the sorted version in one or two lines, then continue.
   High stakes or unclear: show it, ask at most three questions, and wait.

Based on the `write-structured-prompt` skill from https://github.com/iging/sauron (skills/prompting).
