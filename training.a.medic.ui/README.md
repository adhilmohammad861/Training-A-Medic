# training.a.medic.ui

Vite + React + TypeScript SPA for the medic platform: login, JWT access token in memory, HttpOnly refresh cookie against the auth API, and role-aware navigation.

## Prerequisites

- [Node.js](https://nodejs.org/) (LTS recommended)
- Auth API running (see [../training.a.medic.auth.api/README.md](../training.a.medic.auth.api/README.md))

## Configuration

Copy [`.env.example`](.env.example) to `.env.development` locally and set `VITE_API_BASE_URL` (e.g. `http://localhost:5037`). **`.env*` files except `.env.example` are gitignored** so local overrides are not pushed by mistake.

The UI calls the API with `credentials: 'include'` so the refresh cookie issued by the API is sent on `/auth/login`, `/auth/refresh`, and `/auth/logout`.

## Run

```bash
npm install
npm run dev
```

Then open the URL Vite prints (typically `http://localhost:5173`).

## Routes

- `/login` — sign in (dev users are listed on the form hint).
- `/` — authenticated home; calls `GET /api/me` using the access token.
- `/admin` — only users in the **Admin** role (others are redirected home).

## Build

```bash
npm run build
```

Output is written to `dist/`.

## Typical local flow

1. Start PostgreSQL (or `docker compose up -d` from the parent workspace that contains `docker-compose.yml`).
2. Configure the API connection string and JWT signing key (user secrets).
3. Run the API: `dotnet run --project training.a.medic.auth.api/src/Training.A.Medic.Auth.Api.csproj` (migrations run on startup).
4. Run this UI: `npm run dev`.
