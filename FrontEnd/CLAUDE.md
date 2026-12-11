# Tasks Manager: Front-end

React 19 + TypeScript + Vite + Tailwind CSS 4 + React Router 7 + React Hook Form. Project-wide rules (language, API contract, access model) are in the root [../CLAUDE.md](../CLAUDE.md). How to run it and the project overview are in the root [../README.md](../README.md); keep both in sync. Paths below are relative to `FrontEnd/src`.

## Structure

- `services/`: API calls, one file per area. `api.ts` wraps `fetch` (`credentials: 'include'`), unwraps the `{ data, message, success, code }` envelope, throws `ApiError`, and fires an `api:unauthorized` event on 401 (the auth context sends the user to the login).
- Each endpoint is built for one screen (see "One slice, one screen" in [../Backend/CLAUDE.md](../Backend/CLAUDE.md)). Do not call a screen's endpoint from another screen just because the data looks similar: ask for a new slice. Reusing a small generic lookup (for example the current user from `/auth/me`) is fine.
- `types/`: mirrors the back-end models, one folder per area like `services/` (`auth`, `boards`, `dashboard`, `admin` with one file per sub-area), plus `api.ts` for the envelope. Import from the folder (`@/types/boards`). A type lives in the area of the slice that owns it; do not collect unrelated types in one file. Enums are `as const` objects plus a derived type (integers, same values as the back-end).
- `context/`: `AuthContext` (current user) and `ToastContext`.
- `hooks/`: `useAsync` (fetch with deps, keeps the previous data while reloading, ignores stale responses) and `useDismiss`.
- `routes/`: router, `RequireAuth`, `RequireAdmin`. Route paths live in `constants/routes.ts`.
- `layouts/RootLayout`: top bar (logo, user menu) and the collapsible tree sidebar (`components/ui/Sidebar`).
- `components/ui` (Button, Modal, ConfirmModal, Menu, FilterPanel, Pagination, badges, icons...), `components/forms`, `components/feedback`, `components/charts` (hand-built SVG).
- `pages/<area>/`: one folder per screen group (auth, home, profile, boards, admin).
- `utils/`: formatters, labels, initials, board cover colors.

## Conventions

- All UI text is English.
- **Feedback:** results and errors of actions go through toasts (`useToast`), not inline blocks. Loading failures of a whole page stay inline (`ErrorMessage`).
- **Forms:** React Hook Form. Validation messages mirror the back-end validators.
- **Dropdowns:** use `components/ui/Menu`, which renders in a portal with a high z-index so scrolling containers never clip it.
- **Admin lists** (Users, Logs, HTTP requests): collapsible `FilterPanel`, table inside a rounded card, `Pagination`, details or forms in a `Modal`. Filter changes go back to page 1.
- **Charts:** hand-built SVG, no chart library. Colors come from a validated palette; every chart has an empty state.
- **Dates:** API timestamps are UTC without an offset (`2026-12-11T10:00:00`). Format them only through `utils/formatters` (`formatDateTime`, `formatRelative`, `parseServerDate`), never with `new Date(value)` directly, or they are read as local time. Date-only values (`DueDate`) use `formatDueDate`/`getDueStatus`.
- **Security:** hiding UI is only a convenience. The API enforces admin and board access.
- No shared code with `Backend/`.

## Commands

From `FrontEnd/`:

- `npm run dev`: Vite on `http://localhost:5173`.
- `npm run build`: type-check and production build.
- `npm run lint`: ESLint. A few `react-refresh` warnings are known and accepted.
- `npx tsc --noEmit`: quick type check.
- The front-end has no automated tests: the scenarios of an issue are checked in the browser by the `/qa` skill (see "Claude workflow" in the root [../CLAUDE.md](../CLAUDE.md)).
