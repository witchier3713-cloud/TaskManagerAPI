# TaskManagerAPI
ASP.NET Core Web API task manager with JWT authentication, SQLite, EF Core, Swagger and per-user task CRUD.

## Run
Requires .NET 10 SDK:
```sh
dotnet restore
dotnet run
```
Open `/swagger` on the local URL. Register/login, copy the returned JWT and use Swagger Authorize with `Bearer <token>`.

## Routes
- POST `/api/auth/register`
- POST `/api/auth/login`
- GET/POST `/api/tasks`
- GET/PUT/DELETE `/api/tasks/{id}`

Task routes require JWT and are scoped to the logged-in user. GET list supports `status`, `priority`, and `search` filters.

Before deploying, replace the sample JWT key in appsettings with a long random secret stored in environment variables or a secret manager. Starter database setup uses EnsureCreated; use EF migrations for production.
