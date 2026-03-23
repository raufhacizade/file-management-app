# FileManagement Backend

Backend implementation for the file management assignment using .NET 8, DDD, CQRS, and MediatR.

## Project Layout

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

## Run Locally

1. Restore and build:

```bash
cd backend
dotnet restore
dotnet build
```

2. Run API:

```bash
dotnet run --project src/FileManagement.Api
```

3. Open Swagger:

- `https://localhost:5001/swagger` or the URL shown by the app.

## Azure Blob Configuration

Set these environment variables to use Azure Blob Storage:

- `AZURE_STORAGE_CONNECTION_STRING`
- `AZURE_STORAGE_CONTAINER_NAME`

If not set, the API falls back to in-memory storage (useful for local tests and quick demos).

## API Endpoints

- `GET /api/files`
- `POST /api/files` (multipart form-data, field name: `file`)
- `GET /api/files/{name}`
- `DELETE /api/files/{name}`

## Tests

```bash
cd backend
dotnet test
```

## Docker

Build image:

```bash
cd backend
docker build -f src/FileManagement.Api/Dockerfile -t filemanagement-api .
```

Run container:

```bash
docker run --rm -p 8080:8080 \
  -e AZURE_STORAGE_CONNECTION_STRING="<connection-string>" \
  -e AZURE_STORAGE_CONTAINER_NAME="<container-name>" \
  filemanagement-api
```

If Azure env vars are omitted, in-memory storage is used.