# TaskTracker API

TaskTracker API is a learning-focused ASP.NET Core Web API for managing personal tasks. It started as an in-memory CRUD API and has been gradually evolved into a more realistic backend with a service layer, DTO validation, SQLite persistence, async EF Core data access, Swagger, and multiple layers of automated tests.

The project is intentionally small, but it is structured to practice the same ideas used in production APIs.

## What this API does

The API supports basic task management:

- List all tasks
- Get a task by ID
- Create a task
- Update a task
- Mark a task as completed
- Delete a task

Each task has:

- `id`
- `title`
- `description`
- `dueDate`
- `priority`
- `status`
- `createdAtUtc`
- `completedAtUtc`

## Tech stack

- .NET 10
- ASP.NET Core Web API
- Controllers
- Entity Framework Core
- SQLite
- Swagger / Swashbuckle
- xUnit
- ASP.NET Core integration testing with `WebApplicationFactory`
- Playwright API testing

## Project structure

```text
TaskTrackerProject/
├── TaskTracker.Api/
│   ├── Controllers/
│   │   └── TaskItemController.cs
│   ├── Data/
│   │   └── TaskTrackerDataContext.cs
│   ├── DTOs/
│   │   ├── CreateTaskRequest.cs
│   │   ├── UpdateTaskRequest.cs
│   │   └── TaskItemResponse.cs
│   ├── Models/
│   │   └── TaskItem.cs
│   ├── Services/
│   │   └── TaskService.cs
│   ├── Program.cs
│   └── appsettings.json
│
└── TaskTracker.Api.Tests/
    ├── Unit.Tests/
    ├── Integration.Tests/
    ├── E2E.Tests/
    ├── Config/
    └── testsettings.properties
```

## Architecture overview

The current architecture is:

```text
HTTP request
   ↓
TasksController
   ↓
TaskService
   ↓
TaskTrackerDataContext
   ↓
SQLite database
```

### Controller layer

`TasksController` handles HTTP concerns:

- route mapping
- status codes
- request DTOs
- returning API responses

It does not directly talk to the database.

### Service layer

`TaskService` contains task behavior:

- get all tasks
- get by ID
- create task
- update task
- mark completed
- delete task

It uses async EF Core methods such as:

- `ToListAsync`
- `FirstOrDefaultAsync`
- `AddAsync`
- `SaveChangesAsync`

### Data layer

`TaskTrackerDataContext` is the EF Core database context. It exposes the task table through:

```csharp
public DbSet<TaskItem> taskItems { get; set; }
```

The SQLite connection string is configured in `TaskTracker.Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "TaskTrackerDb": "Data Source=Data/tasktracker.db"
  }
}
```

For the current learning stage, the app uses `EnsureCreated()` at startup to create the SQLite database if it does not already exist.

## API endpoints

Base URL when running locally:

```text
http://localhost:5120
```

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/tasks` | Get all tasks |
| GET | `/api/tasks/{id}` | Get one task by ID |
| POST | `/api/tasks` | Create a new task |
| PUT | `/api/tasks/{id}` | Update an existing task |
| PATCH | `/api/tasks/{id}` | Mark a task as completed |
| DELETE | `/api/tasks/{id}` | Delete a task |

## Request examples

### Create a task

```http
POST /api/tasks
Content-Type: application/json
```

```json
{
  "title": "Learn EF Core migrations",
  "description": "Create and apply the first database migration",
  "dueDate": "2026-07-25T00:00:00",
  "priority": "High"
}
```

Successful response:

```text
201 Created
```

### Update a task

```http
PUT /api/tasks/1
Content-Type: application/json
```

```json
{
  "title": "Learn async EF Core",
  "description": "Convert service and controller methods to async",
  "dueDate": "2026-07-25T00:00:00",
  "priority": "Medium"
}
```

Successful response:

```text
200 OK
```

### Mark a task completed

```http
PATCH /api/tasks/1
```

Successful response:

```text
200 OK
```

### Delete a task

```http
DELETE /api/tasks/1
```

Successful response:

```text
204 No Content
```

## Validation rules

Create and update requests currently validate:

- `title` is required
- `priority` is required
- `priority` must be one of:
  - `Low`
  - `Medium`
  - `High`

Invalid requests return:

```text
400 Bad Request
```

## Running the API

From the API project folder:

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject/TaskTracker.Api"
/usr/local/share/dotnet/dotnet run
```

Or with hot reload:

```bash
/usr/local/share/dotnet/dotnet watch
```

The app should start at:

```text
http://localhost:5120
```

## Swagger

When the app is running in Development mode, Swagger is available at:

```text
http://localhost:5120/swagger
```

Swagger is useful for manually exploring and testing the API without writing curl commands.

## Running tests

The test project contains three useful test layers.

### Unit tests

Unit tests check controller/service behavior directly.

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject"
/usr/local/share/dotnet/dotnet test TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj --filter "FullyQualifiedName~Unit.Tests"
```

### Integration tests

Integration tests use ASP.NET Core test hosting and exercise the API through HTTP-style calls without needing the external app to be running.

```bash
/usr/local/share/dotnet/dotnet test TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj --filter "FullyQualifiedName~Integration.Tests"
```

### Playwright API tests

Playwright API tests call a real running API at the URL configured in:

```text
TaskTracker.Api.Tests/testsettings.properties
```

Current config:

```properties
baseUrl=http://localhost:5120
timeoutMs=30000
```

Start the API first:

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject/TaskTracker.Api"
/usr/local/share/dotnet/dotnet run
```

Then, in another terminal:

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject"
/usr/local/share/dotnet/dotnet test TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj --filter "FullyQualifiedName~TaskTrackerAPITests"
```

If these tests fail with `ECONNREFUSED`, it usually means the API is not running at `http://localhost:5120`.

## Current learning status

Completed so far:

- ASP.NET Core Web API project
- Controller-based CRUD endpoints
- Swagger setup
- Request DTOs
- Basic validation
- Service layer
- SQLite persistence with EF Core
- Async service/controller methods
- Unit tests
- Integration tests
- Playwright API tests
- `.gitignore` cleanup for generated files

Good next steps:

- Replace `EnsureCreated()` with EF Core migrations
- Add filtering and sorting to `GET /api/tasks`
- Return response DTOs instead of EF entities directly
- Improve error response shape
- Add a short architecture note explaining controller/service/data responsibilities

## Git notes

Generated files should not be committed. The `.gitignore` excludes:

- `bin/`
- `obj/`
- `TestResults/`
- local SQLite database files such as `*.db`
- Playwright generated output
- IDE and OS-specific files

Before committing, check:

```bash
git status
```

Only source files, project files, configs, and documentation should normally be staged.
