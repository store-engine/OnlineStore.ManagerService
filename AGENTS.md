# Project Guidelines

## Workspace Layout
- The actual .NET solution lives under `OnlineStore.ManagerService/`; the workspace root only contains repo metadata, the root `README.md`, and GitHub workflows.
- Run solution-level `dotnet` commands from `OnlineStore.ManagerService/` unless you pass explicit project paths.
- Main projects:
  - `OnlineStore.ManagerService.Api`: ASP.NET Core entry point, GraphQL schema, gRPC endpoints, DI wiring.
  - `OnlineStore.ManagerService.Core`: handlers, business logic, integrations, abstractions.
  - `OnlineStore.ManagerService.DataAccess`: EF Core `ManagerDbContext` and persistence.
  - `OnlineStore.ManagerService.Models`: shared entity models.

## Build And Validation
- Prefer the same commands used in CI:
  - From the workspace root: `dotnet restore OnlineStore.ManagerService/OnlineStore.ManagerService.Api/OnlineStore.ManagerService.Api.csproj`
  - From the workspace root: `dotnet build OnlineStore.ManagerService/OnlineStore.ManagerService.Api/OnlineStore.ManagerService.Api.csproj --configuration Release --no-restore`
- There are no test projects in this repo right now. Do not claim tests were run unless you actually ran another validation command.
- For container work, the Docker build context is `OnlineStore.ManagerService/` and the root Dockerfile is `OnlineStore.ManagerService/Dockerfile`.

## Runtime Conventions
- Read local HTTPS certificate setup from [README.md](README.md) before changing Docker HTTPS behavior.
- API startup is in `OnlineStore.ManagerService/OnlineStore.ManagerService.Api/Program.cs`.
- GraphQL is configured through `SetGraphQL()` and maps to `api/manager-service/graphql` in development.
- The app applies EF Core migrations on startup. Be careful with changes that affect database shape or startup ordering.
- Database configuration prefers environment variables first: `ConnectionString`, then `CONNECTION_STRING`, then configuration files.

## Codebase-Specific Patterns
- Keep changes aligned with the existing layering: API schema classes should stay thin and delegate to MediatR handlers in Core.
- GraphQL query and mutation extensions live under `OnlineStore.ManagerService.Api/Schemas/` and typically forward directly through `IMediator`.
- Shared package versions are centralized in `OnlineStore.ManagerService/Directory.Packages.props`; update versions there instead of per-project when possible.
- Preserve established names unless the task explicitly asks for cleanup. This repo intentionally uses spellings such as `Extentions` and `IProduserServiceWrapper` in existing code.

## Safety Notes
- Do not add, copy, or normalize secrets from checked-in launch settings or compose files. Prefer environment variables, user secrets, or secret stores for any new configuration.
- When editing startup or environment-dependent code, verify whether the change affects both local `dotnet run` and Docker compose flows.