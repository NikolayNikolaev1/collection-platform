# Collection Platform App

Angular 22 client for Collection Platform.

## Prerequisites

- Node.js and npm
- The API running at `https://localhost:7111`
- A Google OAuth Web client ID that matches the API `Google:ClientId`

## Install and run

```bash
cd collection-platform-app
npm install
npm start
```

The client runs at `http://localhost:4200`. The development build reads `apiBaseUrl` and `googleClientId` from `src/environments/environment.development.ts`. Set `googleClientId` to the same public Client ID stored in the API user secrets. The Google Cloud OAuth client must allow the JavaScript origin `http://localhost:4200`.

Format the project with:

```bash
npm run format
```

Imports use absolute `environments/...` and `app/...` paths. Prettier keeps `@angular` packages and other third-party packages together, then separates project files with a blank line.

## Architecture

The client follows the API vertical slices:

- `src/environments` — build-time API base URL and public Google Client ID
- `src/app/core` — session, HTTP, i18n, notifications, generated API types
- `src/app/layout` — application chrome such as the navbar
- `src/app/features` — home, authentication slices, not-found
- `src/app/shared/ui` — presentational components

Route shells own pages. Login, register, and forgot-password open as Angular Material dialogs from the home page and navbar. Password reset is a page at `/reset-password`. Unknown routes render the 404 page.

The layout navbar owns session display, dialog opening, logout, and language switching. `App` renders the navbar and the router outlet.

Every component has a separate `.html` template. Styles live in `.scss` files when needed. Component styles nest selectors under the component root. Global `src/styles.scss` stays un-nested.

Forms use Angular Signal Forms.

## Conventions

- Prefer guard clauses: return early on the reverse condition.
- Check non-boolean values against their type, such as `=== null` or `length === 0`.
- Check boolean values as booleans: `if (ok)`, `if (!ok)`, `@if (signedIn())`.
- Keep `??` and `?.` for nullish values.

## API contracts

A Debug API build writes `openapi/openapi.json` and regenerates TypeScript types in `src/app/core/api`. Feature slices import request and response types from that folder.

The client calls:

- `POST /api/auth/register`
- `POST /api/auth/login`
- `POST /api/auth/google`
- `POST /api/auth/refresh`
- `POST /api/auth/logout`
- `POST /api/auth/password/forgot` (`204`, success copy comes from the UI)
- `POST /api/auth/password/reset`

## Session and language

- Access and refresh tokens are stored in `sessionStorage` for the current tab
- The auth interceptor attaches the bearer token and refreshes once after a `401`
- UI language defaults to English and the user's choice is stored in `localStorage`
- All visible text comes from `public/i18n/en.json` and `public/i18n/bg.json` through ngx-translate

## Authentication UI

- Navbar: sign in, register, language switch, sign out
- Login dialog: forgot-password and register links, plus Google sign-in
- Register dialog with Google sign-in
- Forgot-password dialog
- Reset-password page using `email` and `token` query parameters from the development reset URL
- Material snackbars for success and failure notices

Google sign-in lives in `features/authentication/google-login`. GIS types and script loading live in `google-identity.types.ts` and `google-identity.util.ts`. The login and register dialogs keep the email/password form and render the Google button beside it. Registering with an email that already has an account shows that the email is already in use.

## Tests

```bash
ng test
```

Unit tests use Vitest and cover session storage, language persistence, the auth interceptor, ProblemDetails mapping, auth stores, dialog switching, and the main pages. HTTP tests use `AUTH_API_ROUTES` and translated messages from `translate.instant`.

## Build

```bash
ng build
```
