# User Management API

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
