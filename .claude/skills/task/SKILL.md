---
name: task
description: Turn a request into a well-planned GitHub issue (context, plan, what to do, test scenarios). Only reads the code and creates the issue; it never edits files, creates branches or opens PRs. Run /dev on the issue afterwards.
argument-hint: <what should be done>
disable-model-invocation: true
---

# /task: request → planned issue

Input (`$ARGUMENTS`): what the user wants done. Output: one GitHub issue that `/dev` can implement and `/qa` can test without further questions. **Read-only on the code base**: no edits, no branch, no commits.

Follow the root `CLAUDE.md` and the guidelines of the project(s) involved (`Backend/CLAUDE.md`, `FrontEnd/CLAUDE.md`). Everything written is in English, whatever language the request came in.

## 0. Preconditions

`gh auth status` must succeed. If `gh` is missing or not authenticated, stop and tell the user (`winget install GitHub.cli`, then `gh auth login`). On Windows the current shell may not have it in `PATH` yet: try `C:\Program Files\GitHub CLI\gh.exe`.

## 1. Understand

- Explore the code that the request touches (slices, models, screens, migrations, existing tests). Read, do not guess.
- Check for duplicates: `gh issue list --state all --search "<keywords>"`. If one covers it, tell the user and stop.
- If the request is ambiguous in a way that changes the plan or the acceptance criteria, ask the minimum questions needed before creating the issue. Otherwise do not stop to ask. A big request may become several issues; say so and create them one by one, each independently shippable.

## 2. Create the issue

Write the body to the scratchpad directory (not the repo) and run `gh issue create --title ... --body-file <file>`. Add labels only if they exist (`gh label list`): `bug` for defects, `enhancement` for features, `documentation` for docs.

Title: short, imperative, no prefix.

Body template:

```
## Context
Why this is needed, in 1-3 sentences.

## What to do
- Concrete, checkable items. Back-end and front-end listed separately when both are touched.

## Plan
Technical approach, in the order it should be implemented:
1. Files, slices, screens or migrations involved (real paths found while exploring).
2. Contract changes (`<Slice>.Models.cs` ⇄ front-end types, enums as integers).
3. Access rules that apply (admin vs normal user, board read/write).
4. Tests to add or update (validator unit tests, integration tests, which cases).

## Out of scope
- What this issue deliberately does not cover.

## Test scenarios
Written so a QA person can run them in the browser or API, and so they map to automated tests.
1. **<Scenario name>**: Given ... / When ... / Then ...
2. ...
Always cover: happy path, validation errors, edge cases, and refusal for a user without access (when access rules are involved). Mention which seeded user to use when it matters.

## Notes
Risks, migrations to apply by hand, open questions, docs to update (`README.md` and `CLAUDE.md` together).
```

## 3. Final message

Short: the issue link, a 2-3 line summary of the plan, and any assumption the user should confirm. Say that the next step is `/dev <issue number>`. Then stop.
