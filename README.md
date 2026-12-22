# User Management API

## Problem

Clients need to catch malformed or duplicate user records before submitting individual CRUD requests. Partial imports make retries and reconciliation difficult.

```mermaid
flowchart LR
    N0["HTTP client"] --> N1["Token middleware"] --> N2["Controllers and DTOs"] --> N3["In-memory repository"]
```

## User import preflight

Check a proposed batch locally. Email matching ignores case and outer spaces. This basic format check cannot detect existing server records and sends no requests.

![User import preflight running locally with fictional input](review/preview.png)

Download the repository and open [review/index.html](review/index.html) locally. Expand **Edit input records**, change the example JSON and select **Apply changes**. Filter the table to export just the visible rows. This standalone tool processes up to 500 records in memory and has no live connection to the main application.

Run `node review/analysis.test.cjs` from the repository root to check the calculations and input validation with Node.js 22.

## Project overview

An ASP.NET Core Web API demonstrating CRUD endpoints, validation, dependency injection, middleware and an in-memory repository. This is a learning project, not a production identity service.

## Run locally

Install the .NET 9 SDK and set a local development API credential (never commit real credentials):

```bash
export UserApi__Token='replace-with-a-local-development-token'
dotnet run --no-launch-profile --urls http://localhost:5080
```

For PowerShell, use `$env:UserApi__Token = 'replace-with-a-local-development-token'`.

Send `Authorization: Bearer <your-token>` with API requests.

| Method | Route | Result |
| --- | --- | --- |
| GET | /api/users | List users |
| GET | /api/users/{id} | Retrieve user |
| POST | /api/users | Create user (name, email) |
| PUT | /api/users/{id} | Update user |
| DELETE | /api/users/{id} | Delete user |

Example:

```bash
curl -X POST http://localhost:5080/api/users \
  -H "Authorization: Bearer $UserApi__Token" \
  -H "Content-Type: application/json" \
  -d '{"name":"Demo User","email":"demo@example.com"}'
```

## Architecture

- Controllers: HTTP routing and status codes.
- Models: immutable user records and validated request DTOs.
- Data: thread-safe in-memory store with monotonic IDs.
- Middleware: configurable bearer token gate, error handling and request logging.

Data is lost when the process restarts. The static token is suitable only for a local demonstration; production authentication requires a proper identity provider and access-control model.

CI builds the API and exercises authentication, validation and CRUD flows.
