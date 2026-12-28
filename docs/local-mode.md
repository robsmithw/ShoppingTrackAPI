# Running locally without AWS

`docker-compose.yml` sets `ASPNETCORE_ENVIRONMENT=Local`, which automatically loads
`ShoppingTrackAPI/appsettings.Local.json` and enables AWS-free local mode. No
`~/.aws/credentials` mount or AWS token is needed.

## What local mode replaces

| Production | Local mode |
| --- | --- |
| AWS Systems Manager Parameter Store config (`Program.cs`) | `appsettings.json` / `appsettings.Local.json` / environment variables |
| `CognitoUserManagement` (`ICognitoUserManagement`) | `LocalCognitoUserManagement`: in-memory users with password checks, group/disable/delete support, and locally signed JWT access tokens |
| Cognito JWKS token validation (`Startup.cs`) | HMAC-signed JWT validation using `LocalMode:SigningKey` |

`RegisterHandler`, `LoginHandler`, and `[Authorize]` controllers are unchanged:
registering a user, logging in, and sending `Authorization: Bearer <accessToken>`
work end-to-end against the local MySQL container. Swagger, CORS, and the developer
exception page are also enabled in local mode (the Docker image runs a Release build
with `Local` environment, so `IsDevelopment()` is false there).

## Configuration

Local mode is on when `LocalMode:Enabled` is `true`, or by default in the `Local`
and `UnitTesting` environments. Set `LocalMode:Enabled=false` to force production
AWS wiring in any environment, or `LocalMode:Enabled=true` to force local mode
elsewhere.

`LocalMode:SigningKey` (at least 32 bytes) signs local access tokens; if omitted,
a random ephemeral key is generated at startup. The key in `appsettings.Local.json`
is development-only — do not enable local mode in a deployed environment.

## Caveats

- Local users live in memory only and reset when the API restarts, while MySQL user
  rows persist. Re-register after a restart, or clear the `User` table.
- Local mode is an auth stand-in for development, not a production identity provider.
