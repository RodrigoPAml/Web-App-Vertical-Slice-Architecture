# Tasks Manager: Backend (VSA)

C# back-end using Vertical Slice Architecture. Read the [root README](../README.md) for the architecture and motivation. Project-wide rules (language, front-end/back-end contract) are in the root [../CLAUDE.md](../CLAUDE.md). How to run it and the test commands are also in the root [README](../README.md); keep both in sync. Paths below are relative to `Backend/`.

## Projects

- `src/TasksManager.API`: features (slices), endpoints, middleware, DI.
- `src/TasksManager.Database`: EF Core entities, enums, `TasksManagerDbContext`, SQL migrations.
- `src/TasksManager.Shared`: reusable code (logging services, security, common types).
- `tests/`: unit tests (`TasksManager.UnitTests`, no database needed) and integration tests (`TasksManager.IntegrationTests`, real Postgres).

## Slice rules (API)

Each slice lives in `Features/<Area>/<Slice>/` and has:

- `<Slice>.Endpoint.cs`: minimal API route. Paged GETs bind the query class with `[AsParameters]`.
- `<Slice>.Handler.cs`: MediatR handler. Checks access first (`UserContext`), then calls the repository.
- `<Slice>.Repository.cs`: all EF Core access. Registered in `ServicesDependencyInjection`.
- `<Slice>.Models.cs`: every request and response model of the slice, in this one file.
- `<Slice>.Validator.cs`: FluentValidation. Every slice has one, even if empty.

Every slice ships with tests: validator unit tests in `tests/TasksManager.UnitTests/Validators` and integration tests in `tests/TasksManager.IntegrationTests/Features/<Area>` (see Commands below for how they work).

Prefer duplicated code over coupling between slices. Only extract to Shared when it is clearly reusable.

### One slice, one screen

A slice (feature) is built for one use case, usually one screen of the front-end, and shaped for it (its own response model, filters and sorting). So a front-end screen should not call another screen's endpoint just because it returns similar data: create a new slice for it, even if it looks like a copy.

The exception is a small, generic, stable lookup that many screens need as-is, such as "who is the current user" (`/auth/me`). Reusing it from several screens is fair use. If a screen needs a different shape, filter or permission rule, it gets its own slice instead of bending the shared one.

## Conventions

- Handlers return `Response<T>`; endpoints return `result.ToApiResult()`.
- Admin-only slices check `userContext.IsAdmin()`. Board access goes through `userContext.GetBoardAccessAsync` (admin = write on every board, others = their `UserBoards` row).
- Other users are never trusted from the body: assignees must be active and have an explicit `UserBoards` row (admins only when the requester is an admin).
- Deletes are soft (`Deleted = true`); every listing filters them out. Emails are unique in the database even for soft-deleted users, so duplicate checks must include them.
- Timestamps are written as `DateTime.UtcNow` (`timestamp without time zone`). Dates without a time (`DueDate`) are `DateOnly`.
- Enums are serialized as integers. A route id goes on the command with `[JsonIgnore]` and is set by the endpoint.
- Handlers that change data write an audit log (`*LogService`). Never put secrets (passwords) in a log, mark them `Sensitive`.
- Auth: the JWT lives in the HttpOnly cookie `auth_token`. Logout revokes the token (`RevokedTokens`, by `jti`) and the JWT validation checks it on every request.
- Use interfaces only when needed. Use dependency injection. Follow SOLID.
- Security matters: authentication, hashing, encryption, rate limiting.

## Database

- Migrations are plain SQL in `src/TasksManager.Database/Migrations/V<n>__<name>.sql`.
- Entities and `TasksManagerDbContext` are written by hand to match the migrations (do not run `scaffold.ps1`).
- Tables: `Users` (Profile 0 = normal, 1 = admin), `Boards`, `UserBoards` (AccessLevel 0 = read, 1 = write), `BoardSteps`, `Tasks` (entity `TaskItem`; `Position` orders tasks inside a step, `AssigneeId`, `DueDate`), `Logs`, `LogDetails`, `HttpRequestLogs`, `RevokedTokens`.
- The Home dashboard recognizes "done" and "in progress" by common step names (see `GetMyDashboardHandler`), because step names are free text.
- Logging goes through `LogService`, `FieldChangeLogService` and the services in `Shared/Services/Logging/EntityLogs`.

## Commands

- Features arrive through the skills `/task` (issue with plan and test scenarios) and `/dev` (implementation with the tests described here); `/qa` then checks the pull request (see "Claude workflow" in the root [../CLAUDE.md](../CLAUDE.md)).
- Build: `dotnet build TasksManager.slnx`
- Run API: use the "Back-end (API)" launch config in `.vscode/launch.json`.
- Tests, from `Backend/`:
  - `dotnet test tests/TasksManager.UnitTests`: unit tests only, no database.
  - `dotnet test tests/TasksManager.IntegrationTests`: needs Postgres up (task `db-up`) and uses `appsettings.Testing.json`.
  - `dotnet test TasksManager.slnx`: both.
  - Run a subset with `--filter "FullyQualifiedName~<text>"`.
  - If the API is running (debug), it locks `bin/` and the build fails: add `--artifacts-path <some folder>` to build elsewhere.
- Integration tests (`tests/TasksManager.IntegrationTests`):
  - Same database as development, but the schema `tests` (connection string has `Search Path=tests`). `TestDatabase` drops and recreates it on every run and applies the real `Migrations/*.sql` (copied to the test output), so a new migration is picked up with no extra step. The schema name must never be `public`.
  - `WebApiSetup` is the one shared host. `IntegrationTest` is the base class: each test starts from an empty schema (Respawn) with the seeded `Admin`, `Alice` and `Bob` (password `TestUser.Password`).
  - Sign in with `AsAdmin`, `AsAlice`, `AsBob` or `Anonymous`: the token is made directly with `JwtService`, not through `/auth/login`. Only `LoginTests` uses the login endpoint.
  - `Arrange` builds boards, steps, tasks and access through the real API. `WithDbAsync` reads or changes the database directly.
  - Test settings are pushed with `UseSetting` (see `WebApplicationFactory`) because `Program.cs` reads some settings (JWT key, rate limits) before `ConfigureAppConfiguration` runs. Rate limits come from `RateLimiting:*` and default to 100 per minute globally and 5 on login.
  - Tests are grouped by feature folder, one class per area. Assert status codes and the visible effect (what the API returns next), and check that access rules refuse the wrong user.
- Unit tests (`tests/TasksManager.UnitTests`) cover what needs no real database: every validator, `ValidationBehavior`, the security services (hash, JWT, encryption), `Response`/`Result`, the logging services (sensitive values must never be stored) and `UserContext` (admin and board access rules) on an EF Core in-memory database (`TestDb`). Tests are grouped by area in folders. Handlers and repositories are covered by the integration tests.
- Database: task `db-up` (docker compose) starts Postgres. Migrations only run on a fresh volume, so a new `V<n>` must also be applied by hand to an existing database.
- Checking a change while the API is running: the normal build fails because the running API locks `bin/`. Build to another folder (`dotnet build <csproj> -o <dir>`) and run that copy on another port.
