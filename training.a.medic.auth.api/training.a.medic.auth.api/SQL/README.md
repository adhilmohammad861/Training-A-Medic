# SQL scripts (handoff for other teams)

This folder contains **PostgreSQL DDL** generated from the same **EF Core migrations** that the API uses ([`src/Data/Migrations/`](../src/Data/Migrations/)). It is for DBAs, platform teams, or tools (Flyway, Liquibase, manual review) that prefer plain SQL.

## Important

- **Do not edit these `.sql` files by hand** as the primary schema source. When the model changes, add or update EF migrations in the project, then **regenerate** the script(s) here and commit.
- The API still runs **`Database.MigrateAsync()`** at startup ([`Program.cs`](../src/Program.cs)). If another team applies this SQL to the same database, coordinate so you do not apply conflicting DDL twice (e.g. use migrations **or** a controlled SQL rollout per environment).

## Regenerate after a new migration

From the **repository root** (`training.a.medic.auth.api/`):

```bash
dotnet ef migrations script `
  --project src/Training.A.Medic.Auth.Api.csproj `
  --startup-project src/Training.A.Medic.Auth.Api.csproj `
  --idempotent `
  -o SQL/001_InitialCreate.sql
```

Set `ASPNETCORE_ENVIRONMENT=Development` if your startup requires `appsettings.Development.json` for design-time services (connection string). Alternatively use user secrets or `ConnectionStrings__Default` for the command.

For incremental scripts later, you can script from a specific migration to the latest using the `dotnet ef migrations script` from/to migration name arguments (see `dotnet ef migrations script --help`).

## Files

| File | Description |
|------|-------------|
| `001_InitialCreate.sql` | Idempotent script for the current initial migration set (Identity + `RefreshTokens`). |
