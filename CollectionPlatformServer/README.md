# Collection Platform Server

ASP.NET Core API for Collection Platform.

## Solution layout

- `CollectionPlatformServer.slnx` — API and tests
- `CollectionPlatform.Api` — .NET 10 Minimal API
- `CollectionPlatform.Tests` — API integration tests

The API uses vertical feature slices under `Features/` and shared infrastructure under `Shared/`.

## Prerequisites

- .NET 10 SDK
- SQL Server reachable as `Server=.`
- smtp4dev listening on `localhost:25` for development password-reset and welcome mail
- A Google OAuth Web client ID for Google sign-in

## Local API setup

1. Restore local tools:

```bash
cd CollectionPlatformServer
dotnet tool restore
```

2. Store secrets for the API project. Development already expects `ConnectionStrings:DefaultConnection`. Add a JWT signing key if it is not already present. Add the Google Client ID as well. The Google Client Secret can stay in user secrets, but the current ID-token flow does not use it.

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=CollectionPlatform;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True" --project CollectionPlatform.Api
dotnet user-secrets set "Jwt:Key" "<long-random-signing-key>" --project CollectionPlatform.Api
dotnet user-secrets set "Google:ClientId" "<google-oauth-web-client-id>" --project CollectionPlatform.Api
```

Non-secret JWT issuer, audience, and token lifetimes live in `CollectionPlatform.Api/appsettings.json`. Development mail settings live under `EmailConfig` and target the local smtp4dev catcher.

3. Apply migrations:

```bash
dotnet ef database update --project CollectionPlatform.Api --startup-project CollectionPlatform.Api
```

Visual Studio Package Manager Console can also run `Add-Migration` and `Update-Database` with `CollectionPlatform.Api` as the default project.

Development startup also applies pending migrations, except during OpenAPI document generation.

4. Run the API:

```bash
dotnet run --project CollectionPlatform.Api --launch-profile https
```

HTTPS: `https://localhost:7111`  
HTTP: `http://localhost:5022`

A Debug build writes `collection-platform-app/openapi/openapi.json` and regenerates TypeScript contracts in `collection-platform-app/src/app/core/api`.

## Tests

```bash
cd CollectionPlatformServer
dotnet test
```

Integration tests use SQL Server database `CollectionPlatform_Tests`.

## Authentication

Identity stores accounts in `Users`. `UserClaims`, `UserLogins`, and `UserTokens` are also created because the default Identity stores require them. Refresh tokens are hashed and stored in `UserTokens`. Google sign-in stores the Google subject in `UserLogins`.

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| POST | `/api/auth/register` | Anonymous | Create an account, send a welcome email, and return access + refresh tokens |
| POST | `/api/auth/login` | Anonymous | Sign in and return access + refresh tokens |
| POST | `/api/auth/google` | Anonymous | Sign in with a Google ID token and return access + refresh tokens |
| POST | `/api/auth/refresh` | Anonymous | Rotate the refresh token and issue a new token pair |
| POST | `/api/auth/logout` | Bearer access token | Revoke the stored refresh token |
| POST | `/api/auth/password/forgot` | Anonymous | Start password reset without revealing whether the email exists |
| POST | `/api/auth/password/reset` | Anonymous | Set a new password with the reset token |

Login, register, Google login, and refresh return:

```json
{
  "accessToken": "...",
  "accessTokenExpiresAt": "...",
  "refreshToken": "...",
  "refreshTokenExpiresAt": "..."
}
```

Register returns `409 Conflict` with `This email is already in use.` when the email already has an account.

Google login accepts `{ "idToken": "..." }`. The API validates the token against `Google:ClientId`, requires a verified email, links the Google login to an existing account with the same email, or creates a passwordless account and sends a welcome email.

Forgot password returns `204 No Content` for both known and unknown emails.

In Development, password-reset and welcome mail are sent through MailKit to smtp4dev on `localhost:25`. Reset links use `http://localhost:4200/reset-password?email=...&token=...`. If smtp4dev is unavailable, registration and forgot-password still succeed and the API logs the send failure.

## Account

All account endpoints require a bearer access token.

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/account` | Return the signed-in user's email, optional names, and whether a password is set |
| PUT | `/api/account` | Update optional first and last name. Blank values are stored as null |
| POST | `/api/account/password` | Change the password, or set the first password for a Google-only account, then return a new token pair |
| POST | `/api/account/email` | Start an email change and send a confirmation token to the new address |
| POST | `/api/account/email/confirm` | Confirm the new email and return a new token pair |
| GET | `/api/account/invitations` | List pending tenant invitations for the signed-in user |

Password accounts must send `currentPassword` when changing password or requesting an email change. Google-only accounts can omit it. Email change keeps the current email until confirmation.

## Tenants

All tenant endpoints require a bearer access token. Tenant names are unique. Callers who are not active members receive `404` for tenant resources. Active members without the required role receive `403`.

| Method | Route | Description |
| --- | --- | --- |
| POST | `/api/tenants` | Create a tenant and an active owner membership |
| GET | `/api/tenants` | List tenants where the caller is an active member |
| GET | `/api/tenants/{tenantId}` | Get tenant details and the caller's role |
| PUT | `/api/tenants/{tenantId}` | Rename a tenant. Owner or Admin |
| DELETE | `/api/tenants/{tenantId}` | Delete a tenant. Owner only |
| POST | `/api/tenants/{tenantId}/memberships` | Invite an existing user as Admin or Member |
| POST | `/api/tenants/{tenantId}/memberships/respond` | Accept or decline a pending invitation |
| GET | `/api/tenants/{tenantId}/memberships?status=` | List memberships. Defaults to `Active`. Other statuses require Owner or Admin |
| PUT | `/api/tenants/{tenantId}/memberships/{userId}/role` | Change an active member role to Admin or Member |
| DELETE | `/api/tenants/{tenantId}/memberships/{userId}` | Remove a member, or leave when `userId` is the caller |

The owner cannot leave or be removed until ownership transfer exists. Declined or removed memberships can be reopened by a later invite.

## Feature changelog

Update this README after each implemented server feature.

### Authentication

- EF Core + ASP.NET Identity with SQL Server
- JWT access tokens and rotating refresh tokens
- Register, login, refresh, logout, forgot password, and reset password endpoints
- Forgot password returns 204 No Content
- OpenAPI metadata for the auth endpoints and generated Angular TypeScript contracts
- Integration tests for the auth flows and Identity schema
- Shared conventions: primary constructors, `Result<T>`, global exception handling, `AuthRoutes`, relative usings, and endpoint/service discovery
- Feature-mirrored integration tests in `CollectionPlatform.Tests/Features`
- Google ID-token login with account linking through `UserLogins`
- Development password-reset mail delivered to smtp4dev through MailKit
- Compile-time `LoggerMessage` logging for API events
- Duplicate registration returns a specific email-already-in-use conflict
- Welcome email sent when a password or Google account is created
- Host registration split into `AddDatabase`, `AddIdentity`, `AddJwt`, `AddGoogle`, `AddEmail`, and `AddApiHost`

### Result mapping and style

- One-line `if` statements when the body is a single statement
- Implicit `Error` conversion for shorter `Result` failure returns
- Generic `ResultHttpMapper` and shared endpoint helpers for validation and HTTP mapping
- Error messages extracted to slice and shared constants
- OpenAPI generation skips database, Identity stores, and JWT signing setup
- EF tools use the API startup project; Package Manager Console uses `Microsoft.EntityFrameworkCore.Tools`

### Account and tenants

- Optional `FirstName` and `LastName` on `Users`
- Tenant and tenant membership tables with owner, status, and role
- Account get/update, password change, email change request/confirm, and invitation inbox
- Tenant create, list, get, update, and delete
- Membership invite, respond, list, role update, and remove/leave
- `403 Forbidden` result mapping for authenticated permission failures
- Integration tests for account, tenant, and membership flows
