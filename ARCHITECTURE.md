# Architecture Overview

The **Insurance Application Management System** is structured using **Clean Architecture** on the backend (.NET 8) paired with a **React + TypeScript (Vite)** single-page application and **PostgreSQL**.

## High-Level System Architecture

```mermaid
flowchart LR
    User["User / Browser"]
    Web["React SPA (Vite / Nginx)"]

    subgraph ApiHost["ASP.NET Core 8 Web API"]
        direction TB
        Pipeline["Middleware Pipeline (CORS, Rate Limiter, JWT Bearer, ProblemDetails)"]
        Api["InsuranceApp.Api (Controllers, Swagger / OpenAPI)"]
        App["InsuranceApp.Application (Services, DTOs, Validation, Interfaces)"]
        Infra["InsuranceApp.Infrastructure (EF Core, Repositories, BCrypt, JWT)"]
        Domain["InsuranceApp.Domain (Entities, Enums)"]

        Pipeline --> Api
        Api --> App
        App --> Domain
        Infra --> App
        Infra --> Domain
        Api --> Infra
    end

    Db[("PostgreSQL (Tables + BYTEA Images)")]

    User --> Web
    User -. "Swagger UI / Direct REST" .-> Api
    Web -- "JSON / multipart HTTP (/api)" --> Pipeline
    Infra -- "Npgsql / EF Core" --> Db
```

## Authentication & Token Rotation Flow

```mermaid
sequenceDiagram
    participant C as Client (Web / Swagger)
    participant A as ASP.NET Core API
    participant D as PostgreSQL

    C->>A: POST /api/auth/register (username, password)
    A->>D: Check normalized_username, insert BCrypt hash
    A-->>C: 201 Created (id, username — no tokens)

    C->>A: POST /api/auth/login (username, password)
    A->>D: Verify BCrypt hash, store SHA-256 refresh token hash
    A-->>C: 200 OK (accessToken, refreshToken, expiresAt)

    C->>A: GET /api/applications (Authorization: Bearer accessToken)
    A-->>C: 200 OK (paginated data)

    Note over C,A: Before access token expires
    C->>A: POST /api/auth/refresh (Bearer accessToken + refreshToken)
    A->>D: Revoke old token, detect reuse, insert rotated token
    A-->>C: 200 OK (new accessToken, new refreshToken, expiresAt)

    C->>A: POST /api/auth/logout (Bearer accessToken + refreshToken)
    A->>D: Revoke refresh token (idempotent)
    A-->>C: 204 No Content
```

## Entity-Relationship Diagram

```mermaid
erDiagram
    USERS ||--o{ REFRESH_TOKENS : "owns"
    REFRESH_TOKENS o|--o| REFRESH_TOKENS : "replaced_by"
    INSURANCE_APPLICATIONS ||--o{ APPLICATION_IMAGES : "has"

    USERS {
        uuid id PK
        varchar username
        varchar normalized_username UK
        varchar password_hash
        timestamptz created_at
    }

    REFRESH_TOKENS {
        uuid id PK
        uuid user_id FK
        varchar token_hash UK
        timestamptz expires_at
        timestamptz created_at
        timestamptz revoked_at
        uuid replaced_by_token_id FK
    }

    INSURANCE_APPLICATIONS {
        uuid id PK
        varchar application_number UK
        varchar customer_name
        varchar product_code
        numeric premium
        varchar status
        timestamptz created_at
        timestamptz updated_at
    }

    APPLICATION_IMAGES {
        uuid id PK
        uuid application_id FK
        varchar file_name
        varchar content_type
        bigint file_size
        bytea image_data
        timestamptz created_at
    }
```

## Clean Architecture Dependency Rules

- **InsuranceApp.Domain** has zero external dependencies; it holds core entities and enums.
- **InsuranceApp.Application** depends only on `Domain`; it defines DTOs, validation rules, `Result<T>`, repository/security interfaces, and application services.
- **InsuranceApp.Infrastructure** implements `Application` interfaces using EF Core (Npgsql/PostgreSQL), BCrypt password hashing, and HMAC-SHA256 JWT + opaque refresh token generation.
- **InsuranceApp.Api** wires dependency injection, JWT authentication, rate limiting, Swagger/OpenAPI, RFC 7807 `ProblemDetails`, controllers, and health checks.
- **InsuranceApp.UnitTests** verifies business logic and security rules in memory without requiring a live PostgreSQL instance.
