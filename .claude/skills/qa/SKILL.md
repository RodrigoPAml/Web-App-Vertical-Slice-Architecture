---
name: qa
description: QA an issue and its pull request. Reads the issue's test scenarios and the PR diff, runs the app locally, executes each scenario in the browser (Claude in Chrome or Playwright, your choice) and comments the results on the PR with screenshots as evidence. Never edits code, approves, merges or closes anything.
argument-hint: <issue or PR number> [chrome|playwright]
disable-model-invocation: true
---

# /qa: scenarios → run → report with evidence

Input (`$ARGUMENTS`): an issue or PR number (usually both are still open), optionally followed by the browser tool: `chrome` (Claude in Chrome) or `playwright` (Playwright MCP). Natural wording also counts ("4 no chrome", "4 with playwright"). You are the tester, not the developer: **do not change code, do not push code, do not approve, merge or close.** Bugs are reported, not fixed.

Everything written (comments, bug reports) is in English.

## 0. Preconditions

1. `gh auth status` must succeed (on Windows try `C:\Program Files\GitHub CLI\gh.exe` if it is not in `PATH`).
2. Local environment only. Never point tests at a deployed environment. The seeded dev admin is in the root `CLAUDE.md` ("Local dev login"); create extra users through the app (Admin area) when a scenario needs a normal user.
3. Remember the current branch and whether tracked files are modified. If tracked files are modified, stop and ask: switching branches must not lose work. Untracked files (for example `.claude/`, `.mcp.json`) may stay.

## 1. Choose the browser tool

1. Read the choice from `$ARGUMENTS`. If it is missing, ask the user once which to use (Chrome or Playwright) before doing anything else.
2. Make sure the chosen tool is available, and **never silently switch to the other one**:
   - **Chrome** (`mcp__claude-in-chrome__*`): load the tools with ToolSearch (one call, comma-separated select; if only `enable__mcp__claude-in-chrome` shows up, call it first), then read the `chrome-browser` skill guidance. Start with `tabs_context_mcp` and work in a tab you create. It runs in the user's real Chrome with the user's sessions, so stay on `localhost` and close the tabs you opened at the end. The browser time zone and language are the user's and cannot be changed.
   - **Playwright** (Playwright MCP, configured in `.mcp.json`, tools usually named `mcp__playwright__*`): load the tools with ToolSearch. It runs an isolated browser with a clean profile, so log in with the seeded users. Its `browser_run_code_unsafe` tool gives a full Playwright `page`, which is how to do the harder parts (see "Playwright techniques" in section 4).
3. If the chosen tool has no tools in the session, stop and tell the user how to enable it (Chrome: extension installed, logged in, Chrome open, reload the VS Code window; Playwright: reload the window and approve the `playwright` server from `.mcp.json`, check `/mcp`). Offer the other tool as an option and wait for the answer.
4. Prefer batching actions (`browser_batch` for Chrome) to keep the run fast.

## 2. Gather

- Resolve the number: `gh pr view <n>` (if it is a PR, the linked issue is in `closingIssuesReferences`) or `gh issue view <n>` (then find its PR with `gh pr list --search "<n> in:body"`). If there is no PR yet, stop and tell the user to run `/dev` first.
- Read the issue (`--comments`): "Test scenarios" are the checklist. Read the PR description and diff (`gh pr diff <n>`) to know what really changed and where regressions could hide.
- Build the test plan: every scenario from the issue, plus extra checks suggested by the diff (neighbouring screens, access rules, validation, empty states). Mark which scenarios need the browser and which the API. Mark up front the ones the chosen tool cannot do (for example another time zone in Chrome).

## 3. Prepare the app

1. If the PR branch is not checked out: `git fetch origin` then `gh pr checkout <n>`. If it already is, stay on it.
2. Database: check Postgres is up (`docker ps`); otherwise task `db-up`. A new migration in the PR must be applied by hand to an existing database (see `Backend/CLAUDE.md`); check the diff for `Migrations/`.
3. API (`https://localhost:7001`) and front-end (`http://localhost:5173`): check the ports first. If they are already running, reuse them and do not stop them (the Vite dev server serves the checked-out branch). Otherwise start them as background processes, wait until they respond, and stop only what you started. If the API locks `bin/`, build elsewhere as described in `Backend/CLAUDE.md`.
4. Back-end-only PRs: scenarios run against the API (Swagger or `curl` with the auth cookie) instead of the browser, and the evidence is the request and response text.

## 4. Execute and collect evidence

- Run each scenario exactly as written: record the steps done, what was expected and what happened.
- **Take screenshots as evidence**, saved to disk in `<scratchpad>/qa/pr-<n>/`, named `<NN>-<short-scenario-slug>.<ext>` (for example `02-recent-tasks-hours-old.jpg`; keep the extension the tool produces, Chrome saves `.jpg`). Rules:
  - Every scenario that runs in the browser gets at least one screenshot taken at the moment that proves the result. Every **failed** scenario also gets a screenshot of the failure, plus the console or network error as text.
  - Chrome: `computer` with `action: screenshot` and `save_to_disk: true` (the result gives the path; copy or move it to the evidence folder with the right name; use `zoom` on a region when only part of the screen matters). Playwright: take the screenshot with the file name inside the evidence folder, or copy the file the tool returns.
  - Capture only what is needed. The screenshot must not show anything unrelated to the test or anything private (for example other tabs, a browser profile menu, real personal data). Seeded and test accounts are fine.
- **Playwright techniques** (use them instead of marking a scenario Blocked):
  - Time zone or locale: `page.context().browser().newContext({ timezoneId, locale, viewport, ignoreHTTPSErrors: true, storageState })`, then close the context. Pass `storageState: await page.context().storageState()` from the logged-in page so you do not log in again: the API limits login to 5 per minute and a failed login looks like a timeout on the page.
  - Data that does not exist locally (old dates, empty or huge lists): rewrite one API response in the browser with `page.route(url, async route => { const resp = await route.fetch(); const json = await resp.json(); /* change json */ await route.fulfill({ response: resp, json }) })`, only for `GET`. The database is not touched; say in the report that the response was altered.
  - Screenshots: `page.screenshot({ path: '<absolute evidence path>' })` inside `browser_run_code_unsafe` (use a tall viewport such as 1400x1250 so lists are not cut off) or `browser_take_screenshot`. Look at one or two images (Read tool) before publishing, to be sure they show what they should.
  - Compare in one script: read the relevant API response with `fetch` inside `page.evaluate` and compute what the page should show, next to what it shows.
  - It writes `.playwright-mcp/` (snapshots, logs) in the workspace root; it is git-ignored, delete it at the end.
- Also check: console errors and failed network requests during the flow, the access rules (a user without access is refused, hiding UI is not enough: try the API too), and that previously working neighbouring behavior still works.
- Do not skip a scenario silently. If one cannot be run, mark it **Blocked** and say why.
- Test data you create stays in the local database; list it in the report. Never delete or edit data you did not create.
- The javascript tool of the extension may hide values that look like cookies or query strings; do not try to work around that.

## 5. Publish the evidence

GitHub's CLI cannot attach images to a comment, so the screenshots are stored on a dedicated branch of the same repository and embedded in the comment by URL. This never touches the user's working tree or current branch.

1. Get the repository: `gh repo view --json nameWithOwner,url -q .nameWithOwner` (`<owner>/<repo>`).
2. Prepare a separate worktree in the scratchpad directory (not in the repo):
   - If the branch exists: `git fetch origin qa-evidence` then `git worktree add <dir> -B qa-evidence origin/qa-evidence`.
   - Otherwise: `git worktree add --orphan -b qa-evidence <dir>` (git 2.42+). If that is unavailable, make a temporary repo with `git init` in `<dir>`, `git remote add origin <url>` and `git switch -c qa-evidence`.
3. Copy the evidence folder to `<dir>/pr-<n>/` (for a re-run or another tool use a subfolder such as `pr-<n>/playwright/`, never overwrite earlier evidence), then commit with the message in a file (`git commit -F <file>`, never inline quotes; create the file with the Write tool, because PowerShell 5.1 `Set-Content -Encoding utf8` adds a BOM to the first line) and the attribution line from the session's system reminder, and `git push origin qa-evidence`.
4. Remove the worktree (`git worktree remove <dir> --force`). Check the files are served: `gh api repos/<owner>/<repo>/contents/pr-<n>?ref=qa-evidence --jq '.[].name'`.
5. Image markdown for the comment: `![<description>](https://github.com/<owner>/<repo>/blob/qa-evidence/pr-<n>/<file>?raw=true)` (file name with its real extension). This renders in comments for people who can read the repository, also when it is private.

The branch only holds QA screenshots. Say in the final message that it exists and that the images can be deleted by deleting the branch (`git push origin --delete qa-evidence`).

## 6. Report

Write the report to the scratchpad directory and post it with `gh pr comment <n> --body-file <file>`. If there is an issue, add a one-line comment pointing to it (`gh issue comment`). The comment must make clear **what passed and what did not**, with evidence. Format:

```
## QA report: <PR title> (#<pr>, issue #<issue>)

**Result: PASSED / FAILED / PASSED WITH REMARKS**
✅ <x> passed · ❌ <y> failed · ⚠️ <z> blocked
Tested on branch `<branch>` at commit `<short sha>`, local environment, <Claude in Chrome | Playwright>, time zone <tz> .

| # | Scenario | Result | Notes |
|---|----------|--------|-------|
| 1 | <name> | ✅ Passed / ❌ Failed / ⚠️ Blocked | <short evidence> |

### Evidence
#### 1. <scenario name>: ✅ Passed
Steps: <what was done>. Expected: <...>. Actual: <...>.

![<what it proves>](<image url>)

#### 2. <scenario name>: ❌ Failed
Steps / Expected / Actual, the console or API error as a text block, and the screenshot.

### Bugs found
For each: title, steps to reproduce, expected vs actual, severity (blocker / major / minor), screenshot, console or API error if any.

### Extra checks
What else was verified beyond the scenarios (regressions, access rules, console clean).

### Not tested
What was not covered and why (blocked scenarios, tool limits).

### Test data left behind
What was created in the local database.
```

Rules for the result: any failed scenario ⇒ FAILED. Only minor remarks or blocked scenarios that do not hide a likely failure ⇒ PASSED WITH REMARKS. For a blocker or major bug, open a separate issue with the `bug` label only if the user asked; otherwise list it in the report.

End the comment with the attribution line required by the session's system reminder. After posting, re-open the comment (`gh pr view <n> --comments`) to check it was posted and the image links are in place.

## 7. Clean up

Close the browser (Chrome: the tabs you opened; Playwright: `browser_close`), stop only the processes you started (stopping `npm run dev` can leave the Vite `node` child listening: check the port and stop that PID if it was free before), delete `.playwright-mcp/`, remove the temporary worktree, and switch back to the branch the user was on before `gh pr checkout`, leaving the working tree as you found it.

## 8. Final message

Short: result with the pass/fail/blocked counts, link to the comment, bugs found (one line each), what was blocked or not tested, and the `qa-evidence` branch note. Then stop.
