---
name: best-practice-api-design
description: Write clean, modern, and highly accessible HTML & JSX code, using semantically correct elements and attributes
---

# Designing REST APIs (Best Practices)

## Overview

This skill defines the **best practices for designing scalable, maintainable, and predictable REST APIs** used in production systems.

It focuses on:

- Consistent API structure
- Proper HTTP semantics
- Resource-oriented design
- Versioning and compatibility
- Security
- Performance
- Observability

This document should be used whenever creating or reviewing REST APIs.

---

# 1. Resource-Oriented Design

REST APIs should be designed around **resources**, not actions.

### Bad

```
POST /createUser
GET /getUser
POST /deleteUser
```

### Good

```
POST /users
GET /users/{id}
DELETE /users/{id}
```

### Resource Naming Rules

| Rule                       | Example              |
| -------------------------- | -------------------- |
| Use nouns                  | `/users`             |
| Use plural resources       | `/orders`            |
| Use hierarchical structure | `/users/{id}/orders` |
| Avoid verbs                | `/createUser` ❌     |

---

# 2. HTTP Methods Semantics

Correct usage of HTTP methods is critical.

| Method | Purpose           | Idempotent |
| ------ | ----------------- | ---------- |
| GET    | Retrieve resource | Yes        |
| POST   | Create resource   | No         |
| PUT    | Replace resource  | Yes        |
| PATCH  | Partial update    | No         |
| DELETE | Remove resource   | Yes        |

### Examples

Create user

```
POST /users
```

Update user

```
PATCH /users/{id}
```

Delete user

```
DELETE /users/{id}
```

---

# 3. HTTP Status Codes

Use **standard HTTP status codes** correctly.

| Code | Meaning                 |
| ---- | ----------------------- |
| 200  | Success                 |
| 201  | Resource created        |
| 204  | Success with no content |
| 400  | Bad request             |
| 401  | Unauthorized            |
| 403  | Forbidden               |
| 404  | Resource not found      |
| 409  | Conflict                |
| 422  | Validation error        |
| 500  | Server error            |

### Example Response

```json
HTTP/1.1 201 Created
```

```json
{
  "id": "usr_123",
  "email": "user@example.com"
}
```

---

# 4. Consistent Response Format

All APIs should return **consistent response structures**.

### Success Response

```json
{
  "data": {
    "id": "123",
    "name": "John"
  }
}
```

### Error Response

```json
{
  "error": {
    "code": "USER_NOT_FOUND",
    "message": "User does not exist"
  }
}
```

---

# 5. Pagination

Never return unbounded lists.

Use **cursor or offset pagination**.

### Offset Pagination

```
GET /users?page=1&limit=20
```

Response

```json
{
  "data": [],
  "pagination": {
    "page": 1,
    "limit": 20,
    "total": 200
  }
}
```

### Cursor Pagination (preferred for large systems)

```
GET /users?cursor=eyJpZCI6MTIzfQ
```

---

# 6. Filtering and Sorting

Use query parameters.

Example

```
GET /orders?status=completed
GET /orders?sort=created_at
GET /orders?sort=-created_at
```

Multiple filters

```
GET /orders?status=completed&customer_id=123
```

---

# 7. Versioning

APIs must support **backward compatibility**.

Recommended approach:

### URI Versioning

```
/v1/users
/v2/users
```

Alternative:

Header versioning

```
Accept: application/vnd.company.v1+json
```

---

# 8. Idempotency

Critical for distributed systems.

Example: Payment APIs.

Clients may retry requests.

Solution: **Idempotency keys**

```
POST /payments
Idempotency-Key: 9b1d23f
```

Server ensures duplicate requests don't create duplicate resources.

---

# 9. Authentication

Use secure authentication methods.

Preferred:

### OAuth2 / JWT

```
Authorization: Bearer <token>
```

Never expose credentials in query parameters.

Bad

```
GET /users?token=abc
```

---

# 10. Rate Limiting

Protect APIs from abuse.

Example headers:

```
X-RateLimit-Limit: 100
X-RateLimit-Remaining: 42
X-RateLimit-Reset: 1710000000
```

Common strategies

- Token bucket
- Leaky bucket
- Sliding window

---

# 11. Validation

All request input must be validated.

Example validation errors:

```json
{
  "error": {
    "code": "VALIDATION_ERROR",
    "fields": {
      "email": "Invalid email address"
    }
  }
}
```

---

# 12. Ids and Resource Identifiers

Use **stable unique identifiers**.

Avoid sequential database ids if possible.

Preferred:

- UUID
- ULID
- Snowflake IDs

Example

```
usr_8f7a91
```

---

# 13. API Documentation

All APIs must be documented.

Recommended tools:

- OpenAPI / Swagger
- Postman collections

Example

```
openapi.yaml
```

---

# 14. Observability

Production APIs must provide visibility.

Include:

### Logging

Log request metadata

```
method
endpoint
latency
status
user_id
```

### Metrics

Track

- request rate
- latency
- error rate

### Tracing

Use distributed tracing tools.

Examples:

- OpenTelemetry
- Jaeger
- Honeycomb

---

# 15. Performance

Key optimizations:

### Compression

```
Content-Encoding: gzip
```

### Caching

```
Cache-Control: max-age=3600
ETag
```

### Avoid N+1 queries

Use batching when needed.

---

# 16. Security

Critical requirements:

- HTTPS only
- Input sanitization
- Rate limiting
- Access control

Use:

```
HTTPS
CORS policies
CSRF protection
```

---

# 17. Backward Compatibility

Never break existing clients.

Avoid:

- Removing fields
- Changing response structure

Safe changes:

- Add new fields
- Add new endpoints

---

# 18. API Design Review Checklist

Before releasing an API ensure:

- Resource naming is consistent
- HTTP methods correct
- Status codes correct
- Pagination implemented
- Authentication enforced
- Rate limiting applied
- Documentation written
- Observability integrated

---

# 19. Example API

Create user

```
POST /v1/users
```

Request

```json
{
  "email": "user@example.com",
  "name": "John"
}
```

Response

```json
{
  "data": {
    "id": "usr_92jf9",
    "email": "user@example.com",
    "name": "John",
    "created_at": "2026-03-12T10:00:00Z"
  }
}
```

---
