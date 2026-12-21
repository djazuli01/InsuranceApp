# Insurance Application Management System

A full-stack **Insurance Application Management System** built with **ASP.NET Core (.NET 8)** following **Clean Architecture**, **PostgreSQL**, and **React (Vite + TypeScript)**.

It includes a secured REST API (JWT access tokens, rotating opaque refresh tokens, BCrypt password hashing, rate limiting), supporting image storage in PostgreSQL (`BYTEA`), Swagger/OpenAPI documentation, a public responsive monitoring dashboard, a protected CRUD & image management workspace, xUnit tests, and Docker Compose support.

## Project Structure

```text
InsuranceApp/
├── InsuranceApp.sln
├── ARCHITECTURE.md                   # System, auth-flow, and ER Mermaid diagrams
├── Dockerfile                        # Multi-stage backend (.NET 8) Dockerfile
├── docker-compose.yml                # Full stack: PostgreSQL + API + React/Nginx
├── .env.example                      # Environment variable template (placeholders only)
├── .gitignore
├── README.md
├── database/
│   ├── init.sql                      # Idempotent PostgreSQL schema & migration script
│   └── seed.sql                      # Optional 25-record sample data script
├── src/
│   ├── InsuranceApp.Domain/          # Entities and enums
│   ├── InsuranceApp.Application/     # Services, DTOs, validation, interfaces, Result<T>
│   ├── InsuranceApp.Infrastructure/  # EF Core (PostgreSQL), migrations, BCrypt, JWT
│   └── InsuranceApp.Api/             # Controllers, auth, rate limiting, Swagger, health
├── tests/
│   └── InsuranceApp.UnitTests/       # xUnit unit & security validation tests (60 tests)
└── frontend/                         # React + Vite + TypeScript web app
    ├── Dockerfile                    # Multi-stage build + Nginx reverse proxy
    ├── nginx.conf
    └── src/
```

## Architecture

See [ARCHITECTURE.md](ARCHITECTURE.md) for full Mermaid diagrams (system architecture, JWT rotation sequence, and database ER diagram).

```mermaid
flowchart LR
    Browser["Browser"] --> Web["React Dashboard (Vite / Nginx)"]
    Web -- "/api/*" --> Api["ASP.NET Core 8 Web API"]
    Api --> App["Application Layer"]
    App --> Domain["Domain Layer"]
    Api --> Infra["Infrastructure Layer"]
    Infra --> Db[("PostgreSQL (BYTEA images)")]
```

## Key Design Decisions

- **Public dashboard access:** Following Section 5 (*"no login required"*), `GET /api/dashboard/summary` and `GET /api/dashboard/applications` are anonymous (`[AllowAnonymous]`). All application CRUD and image endpoints remain protected with `[Authorize]`.
- **Refresh & logout authentication:** Both `POST /api/auth/refresh` and `POST /api/auth/logout` require a valid `Authorization: Bearer <accessToken>` header (matching Section 8 and Section 1.6). Clients should refresh proactively **before** the access token expires—the React frontend refreshes automatically 60 seconds before expiry.
- **Status updates:** Any valid status (`Submitted`, `Underwriting`, `Approved`, `Rejected`) can be updated to any other valid status. Invalid status values return HTTP `400`.
- **Pagination format:** Paginated list endpoints return `{ data, page, pageSize, totalCount, totalPages }`. Non-paginated lists (`GET /api/applications/{id}/images`) return `{ data }`.
- **Dashboard table columns:** The public dashboard displays the 6 columns from Section 5.3 (`Application Number`, `Customer Name`, `Product Code`, `Premium`, `Status`, `Created Date`).
- **RFC 7807 errors:** Validation and API errors return `application/problem+json` `ProblemDetails` responses with UTC ISO 8601 timestamps ending in `Z`.

## Prerequisites

### Local Development
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or Visual Studio 2022 with the ASP.NET and web development workload)
- [Node.js LTS](https://nodejs.org/) (includes npm)
- [PostgreSQL](https://www.postgresql.org/download/) (PostgreSQL 16+)
- Optional: `dotnet-ef` CLI tool (`dotnet tool install --global dotnet-ef --version "8.*"`)

### Containerized Run
- [Docker](https://www.docker.com/) with Docker Compose v2

## Option 1: Run Full Stack with Docker Compose

1. Copy `.env.example` to `.env` and replace the placeholder password and JWT signing key (at least 32 characters):

   ```bash
   cp .env.example .env
   ```

2. Build and start PostgreSQL, API, and frontend:

   ```bash
   docker compose up --build -d
   ```

3. Verify the running services:
   - **Web Dashboard:** `http://localhost:3000`
   - **Swagger UI:** `http://localhost:8080/swagger`
   - **API Health Check:** `http://localhost:8080/health`

4. *(Optional)* Load the 25 sample applications into PostgreSQL:

   ```bash
   docker compose exec -T postgres psql -U postgres -d insurance_app < database/seed.sql
   ```

5. Change settings without rebuilding the image: edit `.env` (for example `ConnectionStrings__DefaultConnection`, `Jwt__AccessTokenMinutes`, `RateLimiting__LoginPermitLimit`, `Swagger__Enabled`) and run:

   ```bash
   docker compose up -d
   ```

6. Stop the stack (add `-v` to wipe the PostgreSQL volume):

   ```bash
   docker compose down
   ```

To build only the backend Docker image manually:

```bash
docker build -t insurance-app-api .
```

## Option 2: Run Locally (Visual Studio IDE or .NET CLI)

### 1. Configure Secrets Locally

Never commit real database passwords or JWT signing keys. Use .NET User Secrets for local development:

```powershell
cd src/InsuranceApp.Api
dotnet user-secrets init

# PostgreSQL connection string
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=insurance_app_dev;Username=postgres;Password=YOUR_POSTGRES_PASSWORD"

# Generate a strong random JWT signing key (at least 32 characters)
$bytes = New-Object byte[] 48
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
$key = [Convert]::ToBase64String($bytes)
dotnet user-secrets set "Jwt:SigningKey" $key
```

> The application refuses to start if `Jwt:SigningKey` is missing or shorter than 32 characters.

### 2. Initialize the Database

Choose **either** EF Core migrations **or** the idempotent SQL script:

- **Option A — EF Core Migrations (recommended):**

  ```bash
  dotnet ef database update --project src/InsuranceApp.Infrastructure --startup-project src/InsuranceApp.Api
  ```

- **Option B — SQL Script:**

  Create the target PostgreSQL database, then run [database/init.sql](database/init.sql):

  ```bash
  psql -h localhost -p 5432 -U postgres -d insurance_app_dev -f database/init.sql
  ```

- *(Optional)* Seed 25 sample applications (Total: 25, Submitted: 10, Underwriting: 8, Approved: 5, Rejected: 2):

  ```bash
  psql -h localhost -p 5432 -U postgres -d insurance_app_dev -f database/seed.sql
  ```

### 3. Start the Backend

- **Visual Studio IDE:** Open `InsuranceApp.sln`, set `InsuranceApp.Api` as the startup project, and press **F5**.
  - HTTP: `http://localhost:5283/swagger`
  - HTTPS: `https://localhost:7081/swagger`
- **.NET CLI:**

  ```bash
  dotnet run --project src/InsuranceApp.Api
  ```

### 4. Start the Frontend

```bash
cd frontend
npm install
npm run dev
```

> **Windows PowerShell tip:** If `npm.ps1` is blocked by execution policy, use `npm.cmd install` and `npm.cmd run dev`.

Open `http://localhost:5173`. Vite proxies `/api` requests to `http://localhost:5283`. Click **Register** to create your first account, then **Sign in** to manage applications and images.

## Environments

Environment-specific configuration files are provided under `src/InsuranceApp.Api/`:

- `appsettings.json` — Shared defaults (empty signing key; must be supplied via secrets/env vars)
- `appsettings.Development.json` — Verbose logging, HTTPS redirection disabled for local Vite HTTP proxying, Swagger enabled
- `appsettings.Staging.json` — Warning-level EF logs, Swagger enabled, empty connection string for env-var injection
- `appsettings.Production.json` — Minimal logs, Swagger disabled by default (`Swagger__Enabled=true` to override), empty connection string for env-var injection

## API Endpoints Summary

| Method | Endpoint | Description | Access |
|---|---|---|---|
| `POST` | `/api/auth/register` | Create a user account | Public (rate limited) |
| `POST` | `/api/auth/login` | Log in and receive JWT + refresh token | Public (rate limited) |
| `POST` | `/api/auth/refresh` | Rotate refresh token and issue new tokens | Bearer Access Token |
| `POST` | `/api/auth/logout` | Revoke refresh token (idempotent) | Bearer Access Token |
| `POST` | `/api/applications` | Create application (initial status: `Submitted`) | Bearer Access Token |
| `GET` | `/api/applications` | List applications (paginated, filtered, sorted) | Bearer Access Token |
| `GET` | `/api/applications/{id}` | Get application by UUID | Bearer Access Token |
| `PUT` | `/api/applications/{id}` | Update application and/or status | Bearer Access Token |
| `DELETE` | `/api/applications/{id}` | Delete application and its images | Bearer Access Token |
| `POST` | `/api/applications/{id}/images` | Upload JPG/JPEG/PNG image (max 5 MB, magic bytes) | Bearer Access Token |
| `GET` | `/api/applications/{id}/images` | List image metadata for an application | Bearer Access Token |
| `GET` | `/api/images/{imageId}` | Download raw image content | Bearer Access Token |
| `DELETE` | `/api/images/{imageId}` | Delete an image | Bearer Access Token |
| `GET` | `/api/dashboard/summary` | Application counts by status | Public |
| `GET` | `/api/dashboard/applications` | Paginated public application listing | Public |
| `GET` | `/api/health` | JSON API + DB connectivity check | Public |
| `GET` | `/health` | ASP.NET Core health check endpoint | Public |

Full interactive documentation with Bearer authentication, XML descriptions, response codes, and request/response examples is available at `/swagger`.

## Running Tests

Run the full backend unit & security test suite (60 tests, in-memory, no PostgreSQL required):

```bash
dotnet test InsuranceApp.sln --nologo
```

Build and lint the frontend:

```bash
cd frontend
npm run build
npm run lint
```

## Security Highlights

- **Password hashing:** Salted adaptive BCrypt (work factor 11); plaintext passwords are never stored or logged.
- **Timing-safe login:** Unknown username and wrong password return the exact same `401` message with dummy BCrypt verification.
- **JWT validation:** Startup-validated signing key (`>= 32` chars), issuer, audience, HS256 signature, zero clock skew expiry, and `token_use: "access"` claim verification (rejects non-access tokens).
- **Refresh token security:** 64-byte CSPRNG opaque tokens stored only as SHA-256 hashes, rotated on every use, with reuse detection revoking all active tokens for the user.
- **Brute-force protection:** IP-based fixed-window rate limiting returning HTTP `429` on `/api/auth/register` and `/api/auth/login`.
- **Upload security:** Extension allowlist + magic-byte validation (`JPEG` / `PNG`), 5 MB size cap (`HTTP 413`), filename sanitization, and `X-Content-Type-Options: nosniff`.
- **Container hardening:** Non-root .NET runtime user (`$APP_UID`) and Nginx security headers.
