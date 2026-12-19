# Insurance Application Management System

A full-stack Insurance Application Management System built with **ASP.NET Core (.NET 8)** following **Clean Architecture**, **PostgreSQL**, and **React (Vite + TypeScript)**.

## Project Structure

```text
InsuranceApp/
├── InsuranceApp.sln
├── .env.example
├── .gitignore
├── README.md
├── src/
│   ├── InsuranceApp.Domain/          # Core entities & domain rules
│   ├── InsuranceApp.Application/     # Use cases, DTOs, interfaces, validation
│   ├── InsuranceApp.Infrastructure/  # EF Core (PostgreSQL), repositories, external services
│   └── InsuranceApp.Api/             # ASP.NET Core Web API, controllers, Swagger
└── frontend/                         # React + Vite + TypeScript web dashboard
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or Visual Studio 2022 with the ASP.NET and web development workload)
- [Node.js LTS](https://nodejs.org/) (includes npm)
- [PostgreSQL](https://www.postgresql.org/download/)

## Configuration

1. Copy `.env.example` to `.env` if needed, or configure settings via environment variables / .NET User Secrets.
2. Update the PostgreSQL connection string for local development without committing real passwords:

   ```bash
   cd src/InsuranceApp.Api
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=insurance_app_dev;Username=postgres;Password=YOUR_PASSWORD"
   ```

   Environment-specific configuration files are provided for `Development`, `Staging`, and `Production`.

## Running the Backend

### Using Visual Studio IDE

1. Open `InsuranceApp.sln` in Visual Studio.
2. Set `InsuranceApp.Api` as the startup project.
3. Run using the `http` or `https` profile (**F5**).
4. Swagger UI opens at:
   - HTTP: `http://localhost:5283/swagger`
   - HTTPS: `https://localhost:7081/swagger`

### Using the .NET CLI

```bash
dotnet restore
dotnet build
dotnet run --project src/InsuranceApp.Api
```

### Health Check Endpoints

- `GET /api/health` — Returns JSON status including PostgreSQL connectivity and current environment.
- `GET /health` — ASP.NET Core health check endpoint.

## Running the Frontend

```bash
cd frontend
npm install
npm run dev
```

> **Windows PowerShell tip:** If `npm` is blocked by execution policy, run `npm.cmd install` and `npm.cmd run dev` (or use Command Prompt / Git Bash).

The Vite dev server runs at `http://localhost:5173` and proxies `/api` requests to `http://localhost:5283`.

## Status & Milestones

- [x] **Milestone 1:** Initialize Clean Architecture .NET 8 solution, PostgreSQL configuration, Swagger, React (Vite) frontend, `.gitignore`, `.env.example`, and README.
- [ ] **Upcoming milestones:** Database schema & migrations, Authentication & JWT security, Insurance Applications CRUD, Image uploads, Dashboard UI, Unit tests, Docker.
