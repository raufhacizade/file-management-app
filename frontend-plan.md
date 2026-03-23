# File Management Frontend Plan (React + TypeScript + Material UI)

## Goal
Build a clean, minimal frontend that satisfies below frontend structure, UX, and integration quality.

## Requirement Mapping (from case PDF)
- Use React.
- Use TypeScript.
- Use Material UI for a clean and minimal interface.
- Implement core user actions:
  - Upload file
  - List uploaded files
  - Download file
  - Delete file
- Show user feedback:
  - loading states
  - success/error messaging
  - optional upload progress

## Scope
- Single-page application focused on file management workflow.
- API integration with backend endpoints:
  - `GET /api/files`
  - `POST /api/files`
  - `GET /api/files/{name}`
  - `DELETE /api/files/{name}`
- No frontend Docker in baseline plan (frontend runs locally with Node).

## Tech Stack
- React + TypeScript (Vite recommended)
- Material UI (MUI)
- Data layer:
  - Preferred: TanStack Query for server-state caching/refetching
- HTTP client: native `fetch`

## Proposed Frontend Structure

```text
frontend/
  src/
    app/
      App.tsx
      providers.tsx
    features/
      files/
        api/
          filesApi.ts
        components/
          UploadSection.tsx
          FilesTable.tsx
          FileActions.tsx
          EmptyState.tsx
        hooks/
          useFiles.ts
          useUploadFile.ts
          useDeleteFile.ts
        types/
          file.types.ts
    shared/
      ui/
        PageLayout.tsx
      lib/
        config.ts
        error.ts
  public/
```

## UI/UX Plan

### Main Page Layout
- Page header/title.
- Upload section:
  - file input
  - upload button
  - optional progress indicator
- Files list section:
  - table/list with columns: name, size, content type, uploaded at, actions
  - row actions: Download, Delete

### Feedback and States
- Initial loading state with MUI progress component.
- Empty state when no files are available.
- Inline and global error handling (MUI `Alert` / `Snackbar`).
- Action-level loading states:
  - disable upload button while uploading
  - disable delete/download while request in progress
- Confirm delete with MUI `Dialog` (recommended).

## Data and API Contracts

### Frontend Types
- `FileItem`:
  - `name: string`
  - `size: number`
  - `contentType: string`
  - `uploadedAt: string`

### API Layer Responsibilities
- Keep all endpoint calls in `filesApi.ts`.
- Handle request/response parsing and centralize error mapping.
- Keep UI components free from low-level networking code.

## Request Flow

```mermaid
flowchart LR
    User[User] -->|Upload,List,Download,Delete| ReactMuiApp[ReactMuiApp]
    ReactMuiApp -->|HTTP| DotNetApi[DotNetApi]
    DotNetApi --> AzureBlob[(AzureBlobStorage)]
    DotNetApi -->|JSON/BinaryResponse| ReactMuiApp
    ReactMuiApp -->|VisualFeedback| User
```

## Implementation Steps
1. Scaffold React + TypeScript app and install MUI.
2. Build base page layout and theme setup.
3. Implement typed API client for file endpoints.
4. Implement upload section with validation and loading state.
5. Implement files list/table and empty/loading/error states.
6. Implement download and delete actions with per-row status handling.
7. Add notifications (success/error) and delete confirmation dialog.
8. Add polish: formatting helpers (size/date), accessibility labels, and basic responsive behavior.
9. Document setup and run instructions in frontend README.

## Validation and Edge Cases
- Reject empty file selection in UI before request.
- Handle backend failures gracefully (network/server errors).
- Keep UI consistent after mutations:
  - refetch list after upload/delete
  - preserve UX responsiveness while reloading
- Handle file names with spaces/special chars safely in download/delete URLs.

## Interview Readiness Checklist
- Clear folder organization by feature.
- Strong TypeScript usage (no `any` for core file models).
- Clear separation: UI components vs API layer vs state hooks.
- Consistent Material UI design and feedback states.
- Demonstrable end-to-end flow with backend endpoints.
