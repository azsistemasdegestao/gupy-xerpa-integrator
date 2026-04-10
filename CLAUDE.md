# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Sistema Integrador de APIs — bridges recruitment workflows between **Gupy** (recruiting platform) and **Xerpa** (HR management system). When a candidate is hired in Gupy, a webhook triggers this system to sync the data into Xerpa by orchestrating a series of GraphQL mutations.

## Commands

### Backend (.NET Core 3.1)

```bash
# Build entire solution
dotnet build Integrator.sln

# Run individual services
dotnet run --project Api.GupyXerpa
dotnet run --project Api.TokenKeeper
dotnet run --project TestSystem   # Full-stack: hosts React SPA + APIs

# Run all tests
dotnet test Integrator.sln

# Run a specific test project
dotnet test Api.GupyXerpaTests
dotnet test Api.TokenKeeperTests
```

### Frontend (React, inside TestSystem)

```bash
cd TestSystem/ClientApp
npm install
npm start        # Dev server (proxied through ASP.NET Core)
npm run build    # Production build
npm test -- --env=jsdom
npm run lint
```

> When running `dotnet run --project TestSystem`, MSBuild automatically triggers `npm install` if `node_modules` is missing.

## Architecture

### Solution Structure (5 projects)

| Project | Purpose |
|---------|---------|
| `Api.GupyXerpa` | Core integration service — webhook receiver + Gupy→Xerpa sync logic |
| `Api.TokenKeeper` | Credential management service — stores API tokens per company |
| `TestSystem` | ASP.NET Core host + React SPA for configuring tokens and testing |
| `Api.GupyXerpaTests` | Unit tests for integration logic |
| `Api.TokenKeeperTests` | Unit tests for token management |

### Data Flow

```
POST /api/candidatehired  (Gupy webhook)
  └─> CandidateHiredController
      └─> GupyToXerpaInteractor.executeAsync()
          ├─> GupyAPIProvider        → REST: fetch job metadata (CNPJ, dept, etc.)
          └─> XerpaGraphQLProvider   → GraphQL mutations in sequence:
              GetOrCreate: CNPJ → Department → Position → BusinessUnit
                         → CostCenter → CreateEmployee → UpdateEmployee
```

### Design Patterns

- **Interactor**: `IInteractor` / `GupyToXerpaInteractor` orchestrates business logic
- **Provider**: `IGupyProvider`, `IXerpaProvider` abstract external API calls
- **Repository**: `TokenRepository` wraps EF Core for token persistence
- **DI**: ASP.NET Core built-in DI configured in each project's `Startup.cs`

### External APIs

- **Gupy REST**: `https://api.gupy.io/api/v1/jobs` — Bearer token auth
- **Xerpa GraphQL**: `https://sandbox.xerpa.com.br/api/g` — Bearer token auth

### Key Files

- `Api.GupyXerpa/Interactors/GupyToXerpaInteractor.cs` — main orchestration logic
- `Api.GupyXerpa/Providers/XerpaGraphQLProvider.cs` — all Xerpa GraphQL mutations
- `Api.GupyXerpa/Providers/GupyAPIProvider.cs` — Gupy REST integration
- `Api.GupyXerpa/Payloads/` — serialization models for both Gupy and Xerpa
- `Api.TokenKeeper/` — credential store (uses EF Core in-memory DB via `BrinoxDB`)
- `TestSystem/ClientApp/src/components/` — React UI for token configuration

### Notes

- The `TestSystem` project uses EF Core **in-memory** database — data does not persist across restarts.
- Tests in both test projects currently contain `Assert.Fail()` stubs — test coverage is minimal.
- No Swagger/OpenAPI is configured; API contracts are documented only through the Payload models.
