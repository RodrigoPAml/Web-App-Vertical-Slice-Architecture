---
name: dev
description: Implement a GitHub issue. Reads the issue (created by /task), works on a new branch based on the default branch, implements with tests, commits in small steps and opens a pull request for manual review. Never merges.
argument-hint: <issue number or URL>
disable-model-invocation: true
---

# /dev: issue → branch → implement → PR

Input (`$ARGUMENTS`): an issue number or URL. The issue is the spec: its "What to do", "Plan" and "Test scenarios" drive the work. Planning issues is `/task`'s job; testing is `/qa`'s job.

Follow the root `CLAUDE.md` and the guidelines of the project being changed (`Backend/CLAUDE.md`, `FrontEnd/CLAUDE.md`). Everything written (commits, PR, code) is in English.

## 0. Preconditions

1. `gh auth status` must succeed. If `gh` is missing or not authenticated, stop and tell the user (`winget install GitHub.cli`, then `gh auth login`). On Windows the current shell may not have it in `PATH` yet: try `C:\Program Files\GitHub CLI\gh.exe`.
2. The working tree must have no changes to tracked files (`git status --porcelain`). Untracked files that are not part of the work (for example `.claude/`) may stay, never stage them. If tracked files are modified, stop and ask. Never stash or discard anything on your own.
3. Detect the default branch: `gh repo view --json defaultBranchRef -q .defaultBranchRef.name` (the user may say "master", use what this returns).

## 1. Read the issue

- `gh issue view <n> --comments`. It must be open.
- If it has no clear "What to do" or "Test scenarios", or the request is a loose sentence, stop and tell the user to run `/task` first. Do not invent the spec.
- Check nothing is already in progress: `gh pr list --search "<n> in:body" --state open` and `git branch -a --list "*/<n>-*"`. If a PR or branch exists, tell the user and stop.
- Follow the issue's plan. If exploring shows the plan is wrong or incomplete, adapt and say what changed in the PR; if it changes the scope, stop and ask.

## 2. Branch

```
git fetch origin
git switch -c <type>/<n>-<short-slug> origin/<default-branch>
```

`<type>` is `feat`, `fix`, `refactor`, `docs` or `chore`. Never commit on the default branch.

## 3. Implement

- Follow the architecture rules of the touched project. Keep the template generic (no project-specific names or business rules).
- Back-end change ⇒ tests in the same change (validator unit tests; integration tests for success, validation errors, and refusal without access). Back-end and front-end contracts stay in sync (`<Slice>.Models.cs` ⇄ front-end types, enums as integers).
- New behavior, commands or architecture ⇒ update `README.md` and `CLAUDE.md` together.
- Commit in small, logical steps while working, using Conventional Commits and referencing the issue:

  ```
  feat(boards): add due date filter

  Refs #<n>
  ```

  End every commit message with the attribution line required by the session's system reminder.
- Do not commit secrets, `.env`, build output or scratch files. Stage files by name, not `git add -A`.

## 4. Verify (fix, never weaken tests)

Run what applies and fix failures in the code instead of editing the test to match:

- Back-end (from `Backend/`): `dotnet build TasksManager.slnx`, then `dotnet test TasksManager.slnx` (integration tests need Postgres: task `db-up`). If the API is running and locks `bin/`, use `--artifacts-path`.
- Front-end (from `FrontEnd/`): `npm run build` and `npm run lint`.

If something cannot be run (for example no database), say so explicitly in the PR instead of claiming it passed. Browser testing of the scenarios is `/qa`'s job.

## 5. Pull request

1. `git push -u origin HEAD`
2. `gh pr create --base <default-branch> --title ... --body-file <file>` (body file in the scratchpad directory) with:

```
Closes #<n>

## Summary
What changed and why, in a few bullets.

## How to test manually
Steps for the reviewer, mirroring the issue's test scenarios.

## Verification
Commands run and their result (honest: passed / failed / not run, with the reason).

## Notes for the reviewer
Deviations from the issue's plan, migrations to apply, contract changes, anything non-obvious.
```

End the PR body with the attribution line required by the session's system reminder.

3. **Never merge, approve or close the PR.** The user reviews and merges manually.

## 6. Final message

Short: issue link, PR link, branch name, what was verified (and what was not), deviations from the plan, and anything that needs the user's decision. Suggest `/qa <pr number>` as the next step. Then stop.
