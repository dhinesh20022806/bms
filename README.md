# Blogging Management System (BMS)

A minimal multi-author blogging platform built with .NET 8 Web API, PostgreSQL 16, and vanilla HTML/CSS/JS frontend.

Users can register, authenticate, and perform CRUD operations on blog posts. Blogs are publicly readable without authentication.

## Tech Stack

- **Backend:** .NET 8 / ASP.NET Core Web API
- **Database:** PostgreSQL 16 (primary), SQL Server and SQLite also supported
- **ORM:** Entity Framework Core
- **Auth:** JWT Bearer tokens with BCrypt password hashing
- **Frontend:** Static HTML/CSS/JS (served from `wwwroot/`)
- **Containerization:** Docker & Docker Compose

## Project Structure

```
src/Web/
├── Controllers/    # API endpoints
├── Data/           # EF Core DbContext
├── DTOs/           # Request/response objects
├── Models/         # Entity models (User, Blog)
├── Services/       # Business logic (AuthService)
├── Migrations/     # EF Core migrations
├── wwwroot/        # Static frontend files
└── Program.cs      # App entry point
```

## Running with Docker (Recommended)

No .NET SDK or PostgreSQL installation required on your machine. You only need **Docker** and **Docker Compose**.

### Development

```bash
# Start API + PostgreSQL with hot reload
docker compose -f docker-compose.dev.yaml up --build

# Stop
docker compose -f docker-compose.dev.yaml down

# Reset database (removes all data)
docker compose -f docker-compose.dev.yaml down -v
```

- API: `http://localhost:5000`
- Swagger UI: `http://localhost:5000/swagger`
- PostgreSQL: `localhost:5432` (user: `postgres`, password: `postgres`, database: `appdb`)

### Production

```bash
# Set your database password
export POSTGRES_PASSWORD=your-secure-password

# Start
docker compose up --build

# Stop
docker compose down
```

- API: `http://localhost:8080`

## Running without Docker

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- A database (PostgreSQL, SQL Server, or SQLite)

### With PostgreSQL

1. Install and start PostgreSQL 16.
2. Create a database (e.g., `appdb`).
3. Run the application:

```bash
cd src/Web
dotnet restore
dotnet run --urls=http://localhost:5000 \
  --ConnectionStrings:Default="Host=localhost;Port=5432;Database=appdb;Username=postgres;Password=postgres"
```

### With SQL Server

> **Note:** Requires adding `Microsoft.EntityFrameworkCore.SqlServer` NuGet package and updating `Program.cs` to use `UseSqlServer` instead of `UseNpgsql`.

```bash
cd src/Web
dotnet run --urls=http://localhost:5000 \
  --ConnectionStrings:Default="Server=localhost;Database=appdb;User Id=sa;Password=YourStrong!Pass;TrustServerCertificate=True"
```

### With SQLite

> **Note:** Requires adding `Microsoft.EntityFrameworkCore.Sqlite` NuGet package and updating `Program.cs` to use `UseSqlite` instead of `UseNpgsql`.

```bash
cd src/Web
dotnet run --urls=http://localhost:5000 \
  --ConnectionStrings:Default="Data Source=bms.db"
```

Database migrations are applied automatically on startup.

## API Endpoints

### Authentication

| Method | Endpoint          | Description       | Auth Required |
|--------|-------------------|-------------------|---------------|
| POST   | `/auth/register`  | Register a user   | No            |
| POST   | `/auth/login`     | Login, get JWT    | No            |

### Blogs

| Method | Endpoint            | Description              | Auth Required |
|--------|---------------------|--------------------------|---------------|
| GET    | `/blogs`            | List all blogs (paginated) | No          |
| GET    | `/blogs/{slug}`     | Get blog by slug         | No            |
| GET    | `/users/{id}/blogs` | Get blogs by user        | No            |
| POST   | `/blogs`            | Create a blog            | Yes           |
| PUT    | `/blogs/{slug}`     | Update a blog            | Yes (owner)   |
| DELETE | `/blogs/{slug}`     | Delete a blog            | Yes (owner)   |

### Example Usage

```bash
# Register
curl -X POST http://localhost:5000/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"john","email":"john@example.com","password":"password123","confirmPassword":"password123"}'

# Login
curl -X POST http://localhost:5000/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"john@example.com","password":"password123"}'

# Create blog (use token from login response)
curl -X POST http://localhost:5000/blogs \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer <token>" \
  -d '{"title":"My First Blog","content":"Hello world"}'

# Get all blogs
curl http://localhost:5000/blogs?page=1&pageSize=10
```

## Environment Variables

| Variable                     | Description                          | Default                                          |
|------------------------------|--------------------------------------|--------------------------------------------------|
| `ASPNETCORE_ENVIRONMENT`     | Runtime environment                  | `Development`                                    |
| `ConnectionStrings__Default` | Database connection string           | —                                                |
| `JWT_SECRET`                 | JWT signing key (min 32 chars)       | `dev-secret-key-minimum-32-characters-long!!`    |

## EF Core Migrations

```bash
cd src/Web
dotnet ef migrations add <MigrationName>
```

Migrations auto-apply on startup via `db.Database.Migrate()`.
