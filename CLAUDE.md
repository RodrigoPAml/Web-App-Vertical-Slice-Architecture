# Tasks Manager

Template project for a task management app (boards, steps, tasks, per-board user access), split in two independent projects. It is meant to be reused as a starting point, so keep it generic: no project-specific names or business rules.

- `Backend/`: C# / .NET API using Vertical Slice Architecture. Rules and conventions in [Backend/CLAUDE.md](Backend/CLAUDE.md).
- `FrontEnd/`: React 19 + TypeScript + Vite + Tailwind 4 + React Router + React Hook Form. Rules and conventions in [FrontEnd/CLAUDE.md](FrontEnd/CLAUDE.md).

The [README](README.md) is the public overview (what the app does, the architecture, how to run and test it). Keep it and this file in sync: when behavior, commands or the architecture change, update both.

Each folder has its own tooling and commands. Run them from inside that folder. When working in one project, follow that project's guidelines.

## Language

Everything is in English: code, comments, error and validation messages, log messages, docs.

## What the app does

- **Auth:** email + password login (HttpOnly cookie). Logout is real: the token is revoked server-side.
- **Home:** welcome banner and a dashboard (cards and charts) over the tasks of the boards the user can see.
- **Boards:** trello-style. Boards have steps (columns, free names; new boards start with "To do", "In progress", "Done") and tasks (title, description, assignee, due date). Tasks move between steps and reorder by drag and drop.
- **Board access:** each board lists who can use it, as read or write ("Manage access" in the board's Options menu).
- **Admin area:** users CRUD, audit logs, HTTP request logs.
- **Profile:** a user edits their own name and password.

## Access model

- Two profiles: normal and admin. An admin sees and edits every board. A normal user only sees boards they were explicitly given access to (the creator of a board gets write access automatically).
- Task assignee: only a user with an explicit access row on that board. Admins count only when explicitly added, and are listed only to other admins.
- A normal user cannot lower their own access to a board. An admin cannot demote, deactivate or delete themselves.

## Working across both projects

- The API is the source of truth for contracts. Frontend types must mirror the backend request/response models (`<Slice>.Models.cs`). If a model changes, update both sides.
- Access rules (admin profile, board read/write level) are enforced by the backend. The frontend may hide UI for them, but never relies on that for security.
- Keep the projects decoupled: no shared code between `Backend/` and `FrontEnd/`.
- Enums travel as integers. Keep the front-end `as const` objects in sync with the back-end enums.
- Soft deletes everywhere (`Deleted` flag): deleted rows stay in the database and disappear from every listing.

## Tests

- The back-end has unit tests (no database) and integration tests (real Postgres, schema `tests` of the same database). Details and commands: [Backend/CLAUDE.md](Backend/CLAUDE.md#commands) and the "Running the tests" section of the [README](README.md).
- A back-end change comes with tests in the same change: a new or changed slice gets validator unit tests and integration tests (success, validation errors, and refusal for a user without access). Run the suite before calling the work done and fix what breaks instead of editing the test to match.
- The front-end has no automated tests yet. Check it with `npm run build` and `npm run lint`.

## Claude workflow (skills)

Work goes through three skills in `.claude/skills/`, always started by the user (they are never run automatically), in this order: `/task` → `/dev` → `/qa`. They need the GitHub CLI (`gh auth login`).

- `/task <description>`: reads the code and creates a GitHub issue (context, what to do, plan, out of scope, test scenarios, notes). Read-only on the code: no branch, no commit.
- `/dev <issue>`: reads the issue, creates `<type>/<n>-<slug>` from the default branch (never commits on it), implements following this file and the project's `CLAUDE.md`, adds tests, commits in small Conventional Commits that reference the issue (`Refs #n`), runs the build, lint and tests, and opens a pull request with `Closes #n`. It never merges, approves or closes the PR. If the issue has no clear scope or scenarios it stops and asks for `/task` first.
- `/qa <issue or PR> [chrome|playwright]`: checks out the PR, runs the issue's test scenarios in the browser against the local environment only (Claude in Chrome, or the Playwright MCP configured in `.mcp.json`; it never switches tool silently), and comments on the PR which scenarios passed, failed or were blocked, with screenshots. It reports bugs, it does not fix them, and it never approves or merges. Screenshots are stored on the `qa-evidence` branch (`pr-<n>/`), which only holds QA images.

Rules for editing the skills: write issue, commit and PR text in English; keep the skills generic like the rest of the template; when the workflow changes, update the skills, this section and the README section "Working with Claude Code" together.

## Commands

- Backend (build, run, tests): see [Backend/CLAUDE.md](Backend/CLAUDE.md#commands).
- Frontend: see [FrontEnd/CLAUDE.md](FrontEnd/CLAUDE.md#commands).
- Run from VS Code (`.vscode/launch.json`): "Back-end (API)", "Front-end (Vite)", or the compound "Full stack (API + Front-end)". The API needs Postgres (task `db-up`).
- Local URLs: API `https://localhost:7001` (Swagger at `/swagger`), front-end `http://localhost:5173`. The API auth cookie is HttpOnly, so the front-end uses `credentials: 'include'` and its origin must be in `Cors:AllowedOrigins`.

## Local dev login

Seeded by `V8__seed_default_admin_user.sql` (admin profile). Local development only: change or remove it before any real deployment.

- Email: `rpamaral@inf.ufsm.br`
- Password: `teste12345`
