# Collection Platform Server

ASP.NET Core API for Collection Platform.

## Solution layout

- `CollectionPlatformServer.slnx` — API and tests
- `CollectionPlatform.Api` — .NET 10 Minimal API
- `CollectionPlatform.Api.Tests` — API integration tests

The API uses vertical feature slices under `Features/` and shared infrastructure under `Shared/`.

## Prerequisites

- .NET 10 SDK
- SQL Server reachable as `Server=.`

## Local API setup

1. Restore local tools:

```bash
cd CollectionPlatformServer
dotnet tool restore
```

2. Store secrets for the API project. Development already expects `ConnectionStrings:DefaultConnection`. Add a JWT signing key if it is not already present:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=CollectionPlatform;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True" --project CollectionPlatform.Api
dotnet user-secrets set "Jwt:Key" "<long-random-signing-key>" --project CollectionPlatform.Api
```

Non-secret JWT issuer, audience, and token lifetimes live in `CollectionPlatform.Api/appsettings.json`.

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

Identity stores accounts in `Users`. `UserClaims`, `UserLogins`, and `UserTokens` are also created because the default Identity stores require them. Refresh tokens are hashed and stored in `UserTokens`.

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| POST | `/api/auth/register` | Anonymous | Create an account and return access + refresh tokens |
| POST | `/api/auth/login` | Anonymous | Sign in and return access + refresh tokens |
| POST | `/api/auth/refresh` | Anonymous | Rotate the refresh token and issue a new token pair |
| POST | `/api/auth/logout` | Bearer access token | Revoke the stored refresh token |
| POST | `/api/auth/password/forgot` | Anonymous | Start password reset without revealing whether the email exists |
| POST | `/api/auth/password/reset` | Anonymous | Set a new password with the reset token |

Login, register, and refresh return:

```json
{
  "accessToken": "...",
  "accessTokenExpiresAt": "...",
  "refreshToken": "...",
  "refreshTokenExpiresAt": "..."
}
```

Forgot password returns `204 No Content` for both known and unknown emails.

In Development, password-reset tokens and links are written to the API log. SMTP delivery is not configured yet. Reset links use `http://localhost:4200/reset-password?email=...&token=...`.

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
- Feature-mirrored integration tests in `CollectionPlatform.Api.Tests/Features`

### Result mapping and style

- One-line `if` statements when the body is a single statement
- Implicit `Error` conversion for shorter `Result` failure returns
- Generic `ResultHttpMapper` and shared endpoint helpers for validation and HTTP mapping
- Error messages extracted to slice and shared constants
- OpenAPI generation skips database, Identity stores, and JWT signing setup
- EF tools use the API startup project; Package Manager Console uses `Microsoft.EntityFrameworkCore.Tools`
