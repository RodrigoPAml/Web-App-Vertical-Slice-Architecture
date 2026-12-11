# Tasks Manager

A template web app using VSA.

- [`Backend/`](Backend): a C# / .NET REST API built with **Vertical Slice Architecture**.
- [`FrontEnd/`](FrontEnd): a React single-page app that consumes the API.

The domain is intentionally generic, with no business rules of its own, so you can rename it and grow it into your own product.

## The application

- **Authentication:** email and password. The JWT lives in an HttpOnly cookie, and logout revokes the token on the server.
- **Home:** a welcome banner and a dashboard (totals and charts) over the tasks of the boards you can see.
- **Boards:** create, rename, describe and delete boards. Each board starts with the steps "To do", "In progress" and "Done", and steps can be added, renamed, reordered and removed.
- **Tasks:** title, description, assignee and due date. Drag a card between steps or inside a step to move and reorder it.
- **Board access:** the owner (or any admin) decides who can use each board, as read-only or read and write.
- **Admin area:** manage users (create, edit, deactivate, delete), browse the audit log and the HTTP request log, with filters and details.
- **Profile:** every user can change their own name and password.

Two profiles exist. An **admin** sees and edits every board. A **normal user** only sees the boards they were given access to (the creator of a board gets write access automatically).

<img width="1893" height="942" alt="1" src="https://github.com/user-attachments/assets/1677a348-1655-4d01-96cd-e62d0c368dd6" />

<img width="1907" height="940" alt="2" src="https://github.com/user-attachments/assets/70626274-3951-47ab-bbbf-0809c546878e" />
<img width="1910" height="945" alt="3" src="https://github.com/user-attachments/assets/70a4990d-03ad-4e48-b517-d59aa4ad2089" />




## Vertical Slice Architecture

Instead of layers (controllers, services, repositories spread across the project), the back-end is organized **by feature**. Everything one use case needs lives together in a single folder, a *slice*:

```
Backend/src/TasksManager.API/Features/
└── Boards/
    └── CreateBoard/
        ├── CreateBoard.Endpoint.cs     # the minimal API route
        ├── CreateBoard.Handler.cs      # MediatR handler: checks access, runs the use case
        ├── CreateBoard.Repository.cs   # all EF Core access for this slice
        ├── CreateBoard.Models.cs       # request and response models
        └── CreateBoard.Validator.cs    # FluentValidation rules
```

Why this shape:

- **Changes stay local.** A feature change touches one folder, not five layers.
- **Slices do not depend on each other.** Duplicating a few lines is preferred over coupling two slices. Code moves to `Shared` only when it is clearly reusable.
- **One slice, one screen.** A slice is shaped for one use case, usually one screen of the front-end, with its own response model and filters. Reuse across screens is reserved for small, generic lookups such as "who is the current user".
- **Easy to read and to test.** A new developer opens a slice and sees the whole flow, from the route to the database.

The back-end solution has three projects: `TasksManager.API` (slices, middleware, DI), `TasksManager.Database` (EF Core entities, SQL migrations) and `TasksManager.Shared` (logging, security, common types).

Other choices worth knowing:

- Migrations are plain SQL files (`V<n>__<name>.sql`) applied by Postgres on the first start.
- Every change is recorded in an audit log, and every request in an HTTP request log.
- Deletes are soft: records are flagged as deleted and hidden, not removed.

## Tech stack

| Part | Technology |
| --- | --- |
| Back-end | .NET 10, ASP.NET Core minimal APIs, MediatR, FluentValidation, EF Core, Npgsql |
| Database | PostgreSQL 17 |
| Front-end | React 19, TypeScript, Vite, Tailwind CSS 4, React Router, React Hook Form |

## Getting started

**Requirements:** .NET 10 SDK, Node.js, and Docker (for Postgres).

1. **Start the database.** From the repository root:

   ```
   docker compose -f Backend/src/TasksManager.Database/Scripts/docker-compose.yml up -d
   ```

2. **Trust the development certificate** (once). The auth cookie is marked `Secure`, so the front-end talks to the API over HTTPS:

   ```
   dotnet dev-certs https --trust
   ```

3. **Run the API.**

   ```
   dotnet run --project Backend/src/TasksManager.API --launch-profile https
   ```

   It listens on `https://localhost:7001`, with Swagger at `/swagger`.

4. **Run the front-end.**

   ```
   cd FrontEnd
   npm install
   npm run dev
   ```

   Open `http://localhost:5173`.

If you use VS Code, `.vscode/launch.json` has the configurations "Back-end (API)", "Front-end (Vite)" and the compound **"Full stack (API + Front-end)"**, and `.vscode/tasks.json` has the `db-up` task for Postgres.

### Default admin (development only)

The migration `V8__seed_default_admin_user.sql` creates an admin user so you can sign in the first time. Check that file for the credentials. **Change or remove it before any real deployment.**

## Running the tests

From the repository root:

```
dotnet test Backend/tests/TasksManager.UnitTests          # unit tests, no database needed
dotnet test Backend/tests/TasksManager.IntegrationTests   # integration tests, need Postgres running
dotnet test Backend/TasksManager.slnx                     # everything
```

- **Unit tests** cover the validators, the validation pipeline, the security services (hash, JWT, encryption), the logging services and the access rules. They use an in-memory database, so they run anywhere and take a few seconds.
- **Integration tests** start the real API in memory (`Testing` environment, `appsettings.Testing.json`) and call it over HTTP against a real Postgres, so start the database first (see "Getting started"). They use the **same database** as development but a separate schema, `tests`: on every run the schema is dropped and rebuilt from the real migration files, and every test starts from an empty schema with three seeded users (an admin and two normal users). Your development data in `public` is never touched. Rate limits are raised in the test settings, since all requests come from one IP.

In VS Code you can also use the Testing panel, or `dotnet test --filter "FullyQualifiedName~Validators"` to run a subset.

## Repository layout

```
.
├── Backend/    # .NET API (Vertical Slice Architecture), database migrations, tests
├── FrontEnd/   # React app
├── .claude/    # Claude Code skills: /task, /dev, /qa (see "Working with Claude Code")
├── .mcp.json   # Playwright MCP server used by /qa
├── README.md   # this file
└── CLAUDE.md   # guidance for AI coding assistants (also a good summary of the conventions)
```

The root [CLAUDE.md](CLAUDE.md) holds the project-wide rules and the access model. Each project has its own `CLAUDE.md` with its conventions: [Backend](Backend/CLAUDE.md) and [FrontEnd](FrontEnd/CLAUDE.md).

## Working with Claude Code

The repository ships three [Claude Code](https://claude.com/claude-code) skills, in `.claude/skills/`, that take a request from idea to a tested pull request. You start each one yourself, in this order:

```
/task  →  GitHub issue  →  /dev  →  pull request  →  /qa  →  QA report on the PR  →  you review and merge
```

| Skill | Step | What it does |
|-------|------|--------------|
| `/task <description>` | Plan | Reads the code and creates a GitHub issue with context, what to do, a technical plan, what is out of scope and test scenarios. It does not touch the code. |
| `/dev <issue number>` | Build | Reads the issue, creates a branch from the default branch, implements it with tests, commits in small steps (Conventional Commits, `Refs #n`) and opens a pull request (`Closes #n`). It never merges. |
| `/qa <issue or PR number> [chrome\|playwright]` | Test | Runs the issue's test scenarios in the browser against your local environment and comments on the pull request what passed, failed or was blocked, with screenshots. It reports bugs, it does not fix them. |

Examples:

```
/task let users filter tasks by assignee on a board
/dev 12
/qa 13 playwright
```

**Requirements**

- The [GitHub CLI](https://cli.github.com/) signed in to the repository (`gh auth login`).
- For `/qa`, one of the two browser tools:
  - **Playwright**: configured in [`.mcp.json`](.mcp.json) and started with `npx`, so only Node.js is needed. Claude Code asks you to approve the server the first time (check it with `/mcp`).
  - **Claude in Chrome**: the browser extension, signed in, with Chrome open.
- For `/qa`, the app running locally (the skill reuses what is running or starts the API and the front-end itself) and Postgres up. It only ever tests against `localhost`.

**Good to know**

- The pull request is always reviewed and merged by a person. No skill merges, approves or closes anything.
- `/qa` stores its screenshots on a branch called `qa-evidence` (folder `pr-<number>/`) and links them from the comment. The branch only holds images: delete it with `git push origin --delete qa-evidence` when you no longer need them.
- `/qa` can pick the time zone and language in Playwright, so date and time scenarios can be tested in several zones. Claude in Chrome uses your own browser settings.
- The tests it creates stay in your local database (for example a task named after the PR).

## Using it as a template

1. Copy the repository and rename the projects and namespaces to your own.
2. Replace the seeded admin user and the database credentials.
3. Keep the contract in sync: the front-end `types/` mirror the back-end request and response models, so a model change means updating both sides.
4. Add features as new slices, each with its unit and integration tests (see "Running the tests"), and keep the back-end and the front-end free of shared code.
5. Keep or adapt the Claude Code skills (see "Working with Claude Code"): they are generic, but they read your `CLAUDE.md` files, so update those first. Remove `.mcp.json` if you do not use Playwright, and the `qa-evidence` branch if you start from a fresh repository.
