# TaskManagerAPI

ASP.NET Core Web API starter for a task management app.

## Features
- JWT authentication (register/login)
- Task CRUD endpoints
- Per-user task ownership
- Search and filter by status and priority
- SQLite with Entity Framework Core
- Swagger UI in Development

## Requirements
- .NET 10 SDK

## Run locally
```bash
dotnet restore
dotnet run
```
Open the Swagger URL shown in the console.

## API endpoints
- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/tasks`
- `GET /api/tasks/{id}`
- `POST /api/tasks`
- `PUT /api/tasks/{id}`
- `DELETE /api/tasks/{id}`

Use the JWT returned by register/login as a Bearer token in Swagger.

## Security
Replace the development JWT key in `appsettings.json` before deployment. Never commit production secrets. Use HTTPS and consider EF Core migrations, refresh tokens, rate limiting, and automated tests for production.
