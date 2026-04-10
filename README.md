# HR Integrator — Gupy to Xerpa Integration

A microservice-based integration platform that automates the onboarding of hired candidates from [Gupy](https://gupy.io) (recruitment platform) into [Xerpa](https://www.xerpa.com.br) (HR management system). When a candidate is marked as hired in Gupy, a webhook triggers this system, which fetches all necessary job details and creates the employee record in Xerpa automatically — no manual data entry required.

---

## The Problem It Solves

In companies that use both Gupy and Xerpa, HR teams had to manually transfer newly-hired candidate data from one platform to the other. This process was error-prone, time-consuming, and duplicated effort. This system eliminates that entirely by automating the entire sync in real time.

---

## Architecture

The solution is composed of three ASP.NET Core services and a React frontend, organized in a single .NET solution:

```
INTEGRADOR_RH/
├── Api.GupyXerpa/          # Core integration service (webhook receiver + sync logic)
├── Api.TokenKeeper/        # Credential management service
├── TestSystem/             # Host application + React SPA for configuration
├── Api.GupyXerpaTests/     # Unit tests for integration logic
└── Api.TokenKeeperTests/   # Unit tests for token management
```

### How It Works

```
1. Gupy fires a webhook → POST /api/candidatehired
                               │
2. CandidateHiredController receives the payload
                               │
3. GupyToXerpaInteractor orchestrates the sync:
   ├── GupyAPIProvider    → Fetch job custom fields via REST
   │                         (CNPJ, department, position, shift, cost center)
   └── XerpaGraphQLProvider → Create/find entities via GraphQL mutations:
       ├── GetOrCreate CNPJ
       ├── GetOrCreate Department
       ├── GetOrCreate Position
       ├── GetOrCreate Business Unit
       ├── GetOrCreate Cost Center
       ├── Get Office
       ├── CreateEmployee      ← creates the employee record
       └── UpdateEmployee      ← fills in all contract details
```

### API Endpoints

| Service | Method | Route | Description |
|---|---|---|---|
| Api.GupyXerpa | `POST` | `/api/candidatehired` | Receives the Gupy hired-candidate webhook |
| Api.TokenKeeper | `PUT` | `/api/tokenkeeper` | Stores/updates API tokens for Gupy or Xerpa |

### Token Storage

API tokens (Gupy and Xerpa) are not stored in config files. They are registered at runtime via the **TokenKeeper** service and kept in an in-memory database. This allows tokens to be rotated without redeploying the application.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Backend | C# / ASP.NET Core 3.1 |
| Frontend | React 16 (Create React App) |
| Xerpa API | GraphQL via `GraphQL.Client` |
| Gupy API | REST via `HttpClient` |
| Data persistence | Entity Framework Core (in-memory) |
| Testing | MSTest |

---

## Getting Started

### Prerequisites

- [.NET Core 3.1 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/3.1)
- [Node.js](https://nodejs.org/) (v14+)

### Running the application

```bash
# Clone the repository
git clone https://github.com/your-username/INTEGRADOR_RH.git
cd INTEGRADOR_RH

# Install frontend dependencies and start the full-stack app
dotnet run --project TestSystem
```

The TestSystem project hosts all three services and serves the React configuration UI. On first run it will automatically execute `npm install` for the frontend.

Access the configuration UI at `https://localhost:5001`.

### Running services individually

```bash
dotnet run --project Api.GupyXerpa      # Integration service
dotnet run --project Api.TokenKeeper    # Token management service
```

### Running tests

```bash
dotnet test Integrator.sln
```

---

## Configuration

No config files are needed to run the application. API credentials are registered at runtime through the web UI (TestSystem) or directly via the API:

```http
PUT /api/tokenkeeper
Content-Type: application/json

{
  "tokenName": "Xerpa",
  "token": "your-xerpa-bearer-token",
  "companyId": 123
}
```

```http
PUT /api/tokenkeeper
Content-Type: application/json

{
  "tokenName": "Gupy",
  "token": "your-gupy-bearer-token",
  "companyId": 0
}
```

### Registering the Webhook in Gupy

In your Gupy admin panel, register a webhook pointing to:

```
POST https://your-server/api/candidatehired
```

Gupy will call this endpoint automatically whenever a candidate is marked as hired.

---

## Project Structure Details

### `Api.GupyXerpa`

The core integration logic. Key classes:

- **`CandidateHiredController`** — receives the webhook payload from Gupy
- **`GupyToXerpaInteractor`** — orchestrates the full sync flow
- **`GupyAPIProvider`** — fetches job metadata (custom fields) from the Gupy REST API
- **`XerpaGraphQLProvider`** — executes all GraphQL queries and mutations against Xerpa
- **`Payloads/Gupy/`** — deserialization models for the Gupy webhook payload
- **`Payloads/Xerpa/`** — models for Xerpa API responses (Employee, CNPJ, Department, etc.)

### `Api.TokenKeeper`

A lightweight credential store. Tokens are saved in memory and retrieved by name (`Gupy` or `Xerpa`) at request time. In a production environment, this would be backed by a persistent database.

### `TestSystem`

A self-contained host that runs both APIs together and serves a React SPA. The frontend provides a simple form interface for entering and saving the API tokens for each platform.

---

## Design Patterns

- **Interactor pattern** — `GupyToXerpaInteractor` contains all business logic, keeping the controller thin
- **Provider pattern** — `IGupyProvider` and `IXerpaProvider` abstract the external API calls, making them easy to swap or mock in tests
- **Repository pattern** — `TokenRepository` isolates data access for token persistence
- **Dependency Injection** — all dependencies are wired via ASP.NET Core's built-in DI container in `Startup.cs`

---

## License

This project is open source and available under the [MIT License](LICENSE).
