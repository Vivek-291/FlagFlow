# FlagFlow

A multi-tenant feature management and progressive delivery platform
built with .NET 10, Angular and SQL Server.

FlagFlow is designed to enable development teams to control feature
availability, perform gradual rollouts and manage feature releases
without redeploying applications.

> Project Status: Under Active Development

## Problem Statement

Traditional application deployments tightly couple code deployment
with feature releases. This introduces challenges when releasing
features to selected customers, performing gradual rollouts or
disabling problematic functionality.

FlagFlow aims to decouple feature releases from application
deployments through centralized feature management and a reusable
.NET SDK.

## Planned Features

- Centralized feature flag management
- Environment-specific configurations
- Global feature enablement and disablement
- Tenant-based targeting
- User-based targeting
- Deterministic percentage-based rollouts
- SDK key authentication
- In-memory configuration caching
- Reusable .NET SDK
- Angular administration dashboard
- Consumer application demonstrating feature evaluation

## Technology Stack

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core Web API (.NET 10) |
| Frontend | Angular 21 |
| Database | SQL Server |
| ORM | Entity Framework Core 10 |
| Caching | IMemoryCache |
| SDK | .NET Class Library |
| Demo Application | ASP.NET Core Razor Pages |
| Testing | xUnit, Moq |
| API Documentation | OpenAPI |
| Containerization | Docker (Planned) |

## Architecture

FlagFlow follows a lightweight layered architecture with separation
of concerns between API handling, business logic, feature evaluation
and data persistence.

```mermaid
flowchart TD
    A[Angular Admin Dashboard] -->|HTTPS| B[FlagFlow API]
    C[NexaSuite Demo Application] --> D[FlagFlow SDK]
    D -->|HTTPS| B
    B --> E[Feature Management Service]
    B --> F[Feature Evaluation Service]
    F --> G[In-Memory Cache]
    E --> H[EF Core]
    F --> H
    H --> I[(SQL Server)]
```

The diagram represents the target architecture.

## Project Structure

```text
FlagFlow/
├── src/
│   ├── FlagFlow.API/
│   ├── FlagFlow.Sdk/
│   ├── FlagFlow.DemoApp/
│   └── FlagFlow.Web/          # Planned
├── tests/
│   └── FlagFlow.Tests/
├── FlagFlow.slnx
├── global.json
├── dotnet-tools.json
├── PROJECT_PROGRESS.md
└── README.md
```

## Getting Started

### Prerequisites

- .NET 10 SDK (10.0.405 or compatible later 10.0 SDK)
- SQL Server
- Git
- Node.js and Angular CLI (for frontend development)

### Clone the repository

```bash
git clone <repository-url>
cd FlagFlow
```

### Restore dependencies

```bash
dotnet tool restore
dotnet restore
```

### Build the solution

```bash
dotnet build
```

### Database configuration

Update the connection string in:

```text
src/FlagFlow.API/appsettings.Development.json
```

The default development configuration uses a local SQL Server
instance with Windows Authentication.

Database migrations will be introduced during the next development
phase.

### Run the API

```bash
dotnet run --project src/FlagFlow.API --launch-profile https
```

### API Documentation

```text
https://localhost:7008/openapi/v1.json
```

The actual port depends on the local launch profile.

## Development Roadmap

- [x] System architecture and database design
- [x] Solution setup and project dependencies
- [x] Entity Framework Core configuration
- [ ] Database entities and migrations
- [ ] Feature management APIs
- [ ] Feature evaluation engine
- [ ] Percentage-based rollout algorithm
- [ ] Configuration caching
- [ ] SDK implementation
- [ ] Consumer application integration
- [ ] Angular administration dashboard
- [ ] Unit testing
- [ ] Docker configuration
- [ ] Cloud deployment

## Development Progress

See [PROJECT_PROGRESS.md](PROJECT_PROGRESS.md) for implementation
progress, architectural decisions and future enhancements.

## Author

Vivek Patankar