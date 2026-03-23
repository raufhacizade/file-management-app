# File Management Backend Plan (.NET 8, DDD + CQRS + MediatR)

## Goal
Build an backend for the file management assignment with clean DDD + CQRS architecture, clear boundaries, and production-minded practices.

## Scope
- .NET 8 Web API backend
- DDD + CQRS architecture
- MediatR for command/query dispatch
- Azure Blob Storage integration
- Required CRUD endpoints for files
- Minimal Docker support for backend run only

## Solution Structure

```text
backend/
  FileManagement.sln
  src/
    FileManagement.Api/
    FileManagement.Application/
    FileManagement.Domain/
    FileManagement.Infrastructure/
  tests/
    FileManagement.Application.Tests/
    FileManagement.Api.IntegrationTests/
```

## Architecture Layers

### Domain
- Core model: `StoredFile` (`Name`, `Size`, `ContentType`, `UploadedAt`)
- Domain rules: filename normalization/sanitization, invalid state protection
- No framework or Azure SDK dependencies

### Application (CQRS)
- Commands:
  - `UploadFileCommand`
  - `DeleteFileCommand`
- Queries:
  - `ListFilesQuery`
  - `DownloadFileQuery`
- Handlers via MediatR
- Abstraction port: `IFileStorage`
- DTO contracts for API outputs
- Validation and predictable error mapping

### Infrastructure
- `AzureBlobFileStorage` implements `IFileStorage`
- Uses `Azure.Storage.Blobs`
- Config from environment:
  - `AZURE_STORAGE_CONNECTION_STRING`
  - `AZURE_STORAGE_CONTAINER_NAME`

### API
- Endpoints:
  - `GET /api/files`
  - `POST /api/files`
  - `GET /api/files/{name}`
  - `DELETE /api/files/{name}`
- Responsibilities:
  - HTTP concerns only
  - map requests to MediatR commands/queries
  - return proper status codes and `ProblemDetails`
- Add Swagger and health checks

## Request Flow

```mermaid
flowchart LR
    ReactClient[ReactClient] -->|REST| FilesApi[FileManagement.Api]
    FilesApi -->|Send| MediatR[MediatR]
    MediatR --> AppHandlers[ApplicationHandlers]
    AppHandlers --> FileStoragePort[IFileStorage]
    FileStoragePort --> BlobAdapter[AzureBlobFileStorage]
    BlobAdapter --> AzureBlob[(AzureBlobContainer)]
```

## Minimal Docker Plan (Backend Only)

### Why Docker here
- Consistent run environment for interview/demo
- Faster onboarding for reviewers
- Keep setup minimal and focused on the API

### Container Scope
- `api` container:
  - multi-stage Dockerfile for .NET 8
  - exposed port (example `8080`)
  - env-based config for storage
- No extra service containers in baseline plan

### Runtime Strategy
- Use plain `docker build` and `docker run` for backend.
- Pass Azure settings through environment variables at runtime:
  - `AZURE_STORAGE_CONNECTION_STRING`
  - `AZURE_STORAGE_CONTAINER_NAME`
- `docker-compose.yml` is not required for initial delivery.

### Frontend Run Strategy
- Frontend runs locally with Node (`npm run dev`).
- Frontend Dockerization is intentionally out of scope for this assignment.

## Implementation Steps
1. Scaffold solution and projects (Api, Application, Domain, Infrastructure, tests).
2. Add references and basic DI wiring.
3. Implement domain model and application contracts.
4. Implement commands/queries and MediatR handlers.
5. Implement Azure Blob adapter in Infrastructure.
6. Implement API controller endpoints and middleware.
7. Add unit tests for handlers and integration tests for API endpoints.
8. Add minimal Dockerfile for API and document `docker build`/`docker run` commands.
9. Add README runbook with local, docker, and Azure setup instructions.

## Quality
- Structured logging and clear error responses
- Validation for file upload edge cases
- Filename safety and size constraints
- Test coverage for critical flows

## Deliverables
- Working .NET 8 backend with required endpoints
- DDD/CQRS/MediatR structure
- Dockerized backend run path (API only)
- Test suite and concise documentation
