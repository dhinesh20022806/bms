# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Blogging Management System (BMS) — a minimal multi-author blogging platform built with .NET 8 Web API, PostgreSQL 16, and vanilla HTML/CSS/JS frontend. See `SPEC.md` for full requirements.

## Development Environment

Everything runs in Docker. No .NET SDK or PostgreSQL needed on the host.

```bash
# Start (builds and runs API + PostgreSQL)
docker compose -f docker-compose.dev.yaml up --build

# Stop
docker compose -f docker-compose.dev.yaml down

# Reset database
docker compose -f docker-compose.dev.yaml down -v
```

API runs at `http://localhost:5000` with hot reload (`dotnet watch`). Swagger UI at `/swagger` in development.

## Build & Restore (inside container or if SDK is installed locally)

```bash
cd src/Web
dotnet restore
dotnet build
```

## EF Core Migrations

```bash
cd src/Web
dotnet ef migrations add <MigrationName>
```

Migrations auto-apply on startup via `db.Database.Migrate()` in `Program.cs`.

## Architecture

Single .NET project at `src/Web/` with layered structure:

- **Models/** — EF Core entities (`User`, `Blog`). User has many Blogs (cascade delete).
- **Data/** — `AppDbContext` with model configuration (unique constraints, relationships).
- **DTOs/** — Request/response objects with validation attributes. Registration includes `ConfirmPassword` with `[Compare]` validation.
- **Services/** — Business logic. `AuthService` handles registration (bcrypt hashing), login (bcrypt verify), and JWT generation (7-day expiry, HMAC-SHA256).
- **Controllers/** — API endpoints. Auth routes at `/auth/register` and `/auth/login`.
- **wwwroot/** — Static frontend pages (register, login, landing). No build step needed.

## Key Configuration

- `ConnectionStrings__Default` — PostgreSQL connection string (set in docker-compose)
- `JWT_SECRET` — HMAC-SHA256 signing key (env var, falls back to dev default)
- Database provider is PostgreSQL via `UseNpgsql`; the spec supports swapping to SQL Server or SQLite via `DATABASE_PROVIDER` env var (not yet implemented)

## Docker Structure

- `docker/dev/Dockerfile` — SDK image with `dotnet watch` for development
- `docker/prod/Dockerfile` — Referenced by `docker-compose.yaml` for production
- `docker-compose.dev.yaml` — Development (port 5000, volume mounts `./src`)
- `docker-compose.yaml` — Production (port 8080, uses env vars for secrets)
