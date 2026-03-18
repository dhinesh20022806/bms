# Blogging Management System (BMS)

## 1. Project Overview

**Project Name:** Blogging Management System (BMS)

**Description**

A minimal multi-author blogging platform where users can:

- Register an account
- Authenticate
- Create blogs
- Edit their blogs
- Delete their blogs
- Read blogs publicly without authentication

The system intentionally avoids advanced features such as:

- Roles
- Categories
- Blog statuses
- Tags
- Comments

This keeps the system focused on the core blogging functionality.

---

## 2. Goals

The system is designed to demonstrate backend engineering fundamentals including:

- REST API design
- Authentication
- Database relationships
- Containerized development using Docker
- Clean architecture in .NET

---

## 3. Core Features

### Public Features

Accessible without authentication.

- View all blogs (with pagination)
- View a single blog
- View blogs written by a specific user

### Authenticated Features

Require login.

- Create blog
- Update blog
- Delete blog

Users may only modify their own blogs.

---

## 4. System Architecture

The system uses a layered architecture.

```
API Layer          → Controllers, middleware, filters
Application Layer  → Services, DTOs, interfaces
Domain Layer       → Entities, value objects
Infrastructure Layer → Database context, repositories
```

---

## 5. Technology Stack

**Backend**

- .NET 8
- ASP.NET Core Web API

**Database**

The system supports multiple database providers, selectable via configuration:

| Provider       | NuGet Package                                | Status     |
| -------------- | -------------------------------------------- | ---------- |
| PostgreSQL 16  | Npgsql.EntityFrameworkCore.PostgreSQL         | Primary    |
| SQL Server     | Microsoft.EntityFrameworkCore.SqlServer       | Supported  |
| SQLite         | Microsoft.EntityFrameworkCore.Sqlite          | Supported  |

The active provider is determined by the environment variable `DATABASE_PROVIDER` (values: `postgres`, `sqlserver`, `sqlite`). Defaults to `postgres` if not set.

**ORM**

- Entity Framework Core (provider-agnostic)
- Database provider packages registered at startup based on `DATABASE_PROVIDER` configuration

**Authentication**

- JWT Bearer tokens (via Microsoft.AspNetCore.Authentication.JwtBearer)

**Password Hashing**

- BCrypt

**Containerization**

- Docker
- Docker Compose

**Testing Tools**

- curl
- Postman

---

## 6. Domain Models

The system contains two entities.

### User

Represents a registered user.

**Fields**

| Field         | Type     | Constraints              | Description           |
| ------------- | -------- | ------------------------ | --------------------- |
| id            | int      | PK, auto-increment      | unique identifier     |
| username      | string   | required, max 50 chars   | display name          |
| email         | string   | required, unique         | user email            |
| password_hash | string   | required                 | bcrypt hashed password|
| created_at    | datetime | auto-set on create       | account creation time |

### Blog

Represents a blog post.

**Fields**

| Field      | Type     | Constraints              | Description       |
| ---------- | -------- | ------------------------ | ----------------- |
| id         | int      | PK, auto-increment       | blog identifier   |
| author_id  | int      | FK → User.id, required   | reference to user |
| title      | string   | required, max 200 chars  | blog title        |
| slug       | string   | required, unique, max 250 chars | URL-friendly identifier, auto-generated from title |
| content    | text     | required                 | blog body         |
| created_at | datetime | auto-set on create       | creation time     |
| updated_at | datetime | auto-set on create/update | last update       |

**Relationship**

```
User (1) ──── (many) Blog
```

A user can create multiple blogs. Deleting a user cascades to delete their blogs.

---

## 7. API Endpoints

### Authentication

#### Register

```
POST /auth/register
```

Request

```json
{
  "username": "john",
  "email": "john@example.com",
  "password": "password123"
}
```

Response — `201 Created`

```json
{
  "id": 1,
  "username": "john",
  "email": "john@example.com",
  "createdAt": "2024-01-01T00:00:00Z"
}
```

Error Responses

- `400 Bad Request` — validation errors (missing fields, invalid email format)
- `409 Conflict` — email already registered

---

#### Login

```
POST /auth/login
```

Request

```json
{
  "email": "john@example.com",
  "password": "password123"
}
```

Response — `200 OK`

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

Error Responses

- `400 Bad Request` — missing fields
- `401 Unauthorized` — invalid email or password

---

### Blog Endpoints

#### Public

##### Get all blogs

```
GET /blogs?page=1&pageSize=10
```

Response — `200 OK`

```json
{
  "data": [
    {
      "id": 1,
      "title": "My First Blog",
      "slug": "my-first-blog",
      "content": "Hello world",
      "authorId": 1,
      "authorName": "john",
      "createdAt": "2024-01-01T00:00:00Z",
      "updatedAt": "2024-01-01T00:00:00Z"
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 1
}
```

---

##### Get blog by slug

```
GET /blogs/{slug}
```

Response — `200 OK`

```json
{
  "id": 1,
  "title": "My First Blog",
  "slug": "my-first-blog",
  "content": "Hello world",
  "authorId": 1,
  "authorName": "john",
  "createdAt": "2024-01-01T00:00:00Z",
  "updatedAt": "2024-01-01T00:00:00Z"
}
```

Error Responses

- `404 Not Found` — blog does not exist

---

##### Get blogs by user

```
GET /users/{id}/blogs
```

Response — `200 OK` (same structure as Get all blogs)

Error Responses

- `404 Not Found` — user does not exist

---

#### Authenticated

All authenticated endpoints require the header:

```
Authorization: Bearer <token>
```

Unauthorized requests return `401 Unauthorized`.

##### Create blog

```
POST /blogs
```

Request

```json
{
  "title": "My First Blog",
  "content": "Hello world"
}
```

Response — `201 Created`

```json
{
  "id": 1,
  "title": "My First Blog",
  "slug": "my-first-blog",
  "content": "Hello world",
  "authorId": 1,
  "authorName": "john",
  "createdAt": "2024-01-01T00:00:00Z",
  "updatedAt": "2024-01-01T00:00:00Z"
}
```

Error Responses

- `400 Bad Request` — validation errors

---

##### Update blog

```
PUT /blogs/{slug}
```

Request

```json
{
  "title": "Updated Title",
  "content": "Updated content"
}
```

Response — `200 OK` (returns updated blog with regenerated slug if title changed)

Error Responses

- `400 Bad Request` — validation errors
- `403 Forbidden` — user is not the blog author
- `404 Not Found` — blog does not exist

---

##### Delete blog

```
DELETE /blogs/{slug}
```

Response — `204 No Content`

Error Responses

- `403 Forbidden` — user is not the blog author
- `404 Not Found` — blog does not exist

---

## 8. Authentication

Authentication uses **JWT Bearer tokens**.

**Workflow**

1. User registers via `POST /auth/register`
2. User logs in via `POST /auth/login`
3. Server validates credentials and returns a JWT token
4. Client sends token in the `Authorization` header for authenticated requests

**JWT Payload**

```json
{
  "sub": "1",
  "email": "john@example.com",
  "exp": 1700000000
}
```

- `sub` contains the user ID
- Tokens expire after a configurable duration (default: 24 hours)

**Token Signing**

- Algorithm: HMAC SHA-256
- Secret key: configured via environment variable `JWT_SECRET`

---

## 9. Development Environment (Docker-based)

The project must run entirely using Docker.

The host machine does NOT require:

- .NET SDK
- PostgreSQL

All builds and execution happen inside containers.

**Required tools on host**

- Docker
- Docker Compose

---

## 10. Docker Setup

The system runs using two containers.

1. **api** — ASP.NET Core Web API application
2. **db** — PostgreSQL 16 database

### docker-compose.yaml

```yaml
services:
  api:
    build:
      context: .
      dockerfile: docker/dev/Dockerfile
    container_name: bms-api
    ports:
      - "5000:5000"
    volumes:
      - .:/app
    environment:
      - ASPNETCORE_URLS=http://+:5000
      - ASPNETCORE_ENVIRONMENT=Development
      - DATABASE_PROVIDER=postgres
      - ConnectionStrings__DefaultConnection=Host=db;Port=5432;Database=bms;Username=postgres;Password=postgres
      - JWT_SECRET=your-dev-secret-key-min-32-chars-long
    depends_on:
      - db

  db:
    image: postgres:16
    container_name: bms-postgres
    environment:
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
      POSTGRES_DB: bms
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data

volumes:
  postgres_data:
```

### Dockerfile (Development)

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0

WORKDIR /app

COPY . .

RUN dotnet restore
RUN dotnet build

CMD ["dotnet", "run"]
```

> Note: This Dockerfile uses the SDK image for development convenience (includes hot reload tooling). A production Dockerfile should use a multi-stage build with the runtime image.

---

## 11. Database Provider Configuration

Set `DATABASE_PROVIDER` and `ConnectionStrings__DefaultConnection` to switch providers.

| Provider     | `DATABASE_PROVIDER` | Example Connection String                                                        |
| ------------ | ------------------- | -------------------------------------------------------------------------------- |
| PostgreSQL   | `postgres`          | `Host=db;Port=5432;Database=bms;Username=postgres;Password=postgres`             |
| SQL Server   | `sqlserver`         | `Server=db;Database=bms;User Id=sa;Password=YourStrong!Pass;TrustServerCertificate=True` |
| SQLite       | `sqlite`            | `Data Source=/app/data/bms.db`                                                   |

**Implementation Notes**

- The `DbContext` registration at startup reads `DATABASE_PROVIDER` and calls the corresponding `Use*` method (`UseNpgsql`, `UseSqlServer`, `UseSqlite`).
- EF Core migrations are provider-specific. Each provider has its own migrations folder (e.g., `Migrations/Postgres`, `Migrations/SqlServer`, `Migrations/Sqlite`).
- Domain models and application logic remain provider-agnostic — only the Infrastructure layer is aware of the active provider.

---

## 12. Running the Project

Start the system:

```bash
docker compose up --build
```

The API will be available at:

```
http://localhost:5000
```

Stop the system:

```bash
docker compose down
```

Reset the database:

```bash
docker compose down -v
```

---

## 13. Development Workflow

1. Modify source code
2. Rebuild with `docker compose up --build`
3. Test endpoints with curl or Postman
4. Commit changes

All builds must run inside Docker. The host machine remains dependency-free.

---

## 14. Non-Goals

The system intentionally does NOT include:

- Roles or permissions beyond blog ownership
- Categories or tags
- Blog comments
- Blog statuses or draft/publish workflow
- File uploads or image attachments
- Frontend / UI
- Email verification
- Password reset

These can be added in future versions.
