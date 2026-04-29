# training.a.medic.auth.api

ASP.NET Core **10** Web API for authentication: ASP.NET Core Identity on **PostgreSQL**, JWT access tokens, HttpOnly refresh cookies, and `/auth/login`, `/auth/refresh`, `/auth/logout` as described in the parent workspace `Knowledge/LoginUserStory.md`.

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- PostgreSQL (local instance or Docker)
- Optional: [Docker](https://www.docker.com/) if you use the compose file at the workspace root

## Database

1. Create a database (or use the one from [docker-compose.yml](../docker-compose.yml) in the parent folder: user `medic`, password `medic`, database `medic_auth`).
2. **Plain SQL for other teams:** see the [`SQL/`](SQL/) folder — [`SQL/README.md`](SQL/README.md) explains the idempotent [`001_InitialCreate.sql`](SQL/001_InitialCreate.sql) script generated from EF migrations and how to regenerate it after new migrations.
3. Set the connection string (do **not** commit real secrets to shared repos):
   - **User secrets (recommended for dev):**  
     `dotnet user-secrets set ConnectionStrings:Default "Host=...;Port=5432;Database=...;Username=...;Password=..." --project src/Training.A.Medic.Auth.Api.csproj`
   - Or override environment variable `ConnectionStrings__Default`.
4. The API applies EF Core migrations on startup (`MigrateAsync`). Ensure the account can create tables.

For local development, copy [`src/appsettings.Development.Example.json`](src/appsettings.Development.Example.json) to `src/appsettings.Development.json` and set your real database user, password, and JWT signing key. **`src/appsettings.Development.json` is gitignored** so credentials are not pushed by mistake. [`src/appsettings.json`](src/appsettings.json) is safe to commit (empty connection string and placeholder signing key only).

## JWT signing key

Set a long random `Jwt:SigningKey` (minimum 32 characters), for example:

`dotnet user-secrets set Jwt:SigningKey "your-local-dev-secret-at-least-32-chars" --project src/Training.A.Medic.Auth.Api.csproj`

## Run the API

From this repository root:

```bash
dotnet restore Training.A.Medic.Auth.slnx
dotnet run --project src/Training.A.Medic.Auth.Api.csproj
```

Or from the `src` folder:

```bash
cd src
dotnet run
```

- HTTP profile: `http://localhost:5037` (see `src/Properties/launchSettings.json`).
- Swagger UI: `http://localhost:5037/swagger`

## CORS

`Frontend:Origin` defaults to `http://localhost:5173` (Vite). In Development, `http://localhost:5174` is also allowed when Vite picks the next port.

## Dev users (Development only)

On startup in the **Development** environment, roles **Admin** and **User** are created if missing, along with:

| Email             | Password   | Role  |
|-------------------|------------|-------|
| admin@local.dev   | Admin123!  | Admin |
| user@local.dev    | User123!   | User  |

## Endpoints

| Method | Path            | Description                                      |
|--------|-----------------|--------------------------------------------------|
| POST   | /auth/login     | JSON body `{ "email", "password" }`; sets refresh cookie; returns access JWT |
| POST   | /auth/refresh   | Uses refresh cookie; rotates refresh; returns new access JWT |
| POST   | /auth/logout    | Revokes refresh token; clears cookie             |
| GET    | /api/me         | Bearer JWT; returns id, email, roles           |

Access tokens include `sub` (user id) and role claims for the UI.

## Solution layout

- `Training.A.Medic.Auth.slnx` — solution (Visual Studio / `dotnet` CLI).
- `src/` — web project (`net10.0`): `Training.A.Medic.Auth.Api.csproj`, `Program.cs`, `appsettings*.json`, Identity + EF Core, auth endpoints, migrations.
- `SQL/` — PostgreSQL DDL handoff (`001_InitialCreate.sql`, generated from migrations; see `SQL/README.md`).
