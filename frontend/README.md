# File Management Frontend

React + TypeScript + Material UI frontend for the file management API.

## Features

- Upload files
- List uploaded files
- Download files
- Delete files (with confirmation dialog)
- Loading and error states
- Success and error notifications

## Tech

- Vite + React + TypeScript
- Material UI
- TanStack Query

## Run Locally

1. Start backend API on `http://localhost:5031`.
2. Install frontend dependencies:

```bash
npm install
```

3. Start frontend:

```bash
npm run dev
```

Frontend runs at `http://localhost:5173` and proxies `/api/*` requests to the backend.

## Optional Environment Variable

If you do not want to use Vite proxy, define:

```bash
VITE_API_BASE_URL=http://localhost:5031
```

Then restart the frontend dev server.

## Structure

```text
src/
  app/
    App.tsx
    providers.tsx
  features/
    files/
      api/
      components/
      hooks/
      types/
  shared/
    lib/
    ui/
```
