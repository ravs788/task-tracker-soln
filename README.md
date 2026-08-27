# TaskTracker API

<!--
  BADGES: grouped like the reference README style:
  1. Repo metadata
  2. Technology stack
  3. Current project status
-->

<!-- 1. Repo Metadata -->
[![Issues](https://img.shields.io/github/issues/ravs788/task-tracker-soln)](https://github.com/ravs788/task-tracker-soln/issues)
[![Stars](https://img.shields.io/github/stars/ravs788/task-tracker-soln?style=social)](https://github.com/ravs788/task-tracker-soln/stargazers)
[![Forks](https://img.shields.io/github/forks/ravs788/task-tracker-soln?style=social)](https://github.com/ravs788/task-tracker-soln/network/members)
[![Last Commit](https://img.shields.io/github/last-commit/ravs788/task-tracker-soln)](https://github.com/ravs788/task-tracker-soln/commits/main)

<!-- 2. Technology Stack -->
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/API-ASP.NET_Core-6f42c1)
![EF Core](https://img.shields.io/badge/data-EF_Core-2ea44f)
![SQLite](https://img.shields.io/badge/database-SQLite-003B57?logo=sqlite&logoColor=white)
![Swagger](https://img.shields.io/badge/docs-Swagger-85EA2D?logo=swagger&logoColor=black)
![xUnit](https://img.shields.io/badge/tests-xUnit-blue)
![Playwright](https://img.shields.io/badge/API_tests-Playwright-45ba4b?logo=playwright&logoColor=white)

<!-- 3. Current Status -->
![Build](https://img.shields.io/badge/build-passing-brightgreen)
![Unit Tests](https://img.shields.io/badge/unit_tests-44_passing-brightgreen)
![Coverage](https://img.shields.io/badge/coverage-configured-blue)
![Learning Project](https://img.shields.io/badge/project-learning_focused-ff69b4)

---

## 🚀 About

**TaskTracker API** is a learning-focused ASP.NET Core Web API for managing personal tasks.

It started as a small CRUD API and has been gradually evolved into a more production-shaped backend with:

- controller-based HTTP endpoints;
- request and response DTOs;
- validation;
- service-layer business logic;
- SQLite persistence with EF Core;
- EF Core migrations;
- async database access;
- Swagger/OpenAPI;
- unit, integration, and Playwright API tests;
- review tracking and learning-progress documentation.

The goal is not to build a giant app. The goal is better: build a small app carefully enough that the real backend concepts become visible.

---

## ✨ Features

- ✅ Create, read, update, complete, and delete tasks
- ✅ Server-assigned IDs and timestamps
- ✅ `CreatedAtUtc` and nullable `CompletedAtUtc`
- ✅ Request DTOs for create/update operations
- ✅ Response DTOs for public API responses
- ✅ Title validation
- ✅ Priority validation: `Low`, `Medium`, or `High`
- ✅ Filtering and sorting for `GET /api/tasks`
- ✅ SQLite-backed persistence
- ✅ EF Core migrations
- ✅ Swagger UI for manual API exploration
- ✅ Unit tests for controllers, service layer, DTO validation, and config loading
- ✅ Integration tests using `WebApplicationFactory`
- ✅ Playwright API tests against a real running API
- ✅ Coverage settings to exclude generated/low-signal files
- ✅ Review playbook and review findings tracker

---

## 🧱 Tech Stack

| Area | Technology |
|---|---|
| Runtime | .NET 10 |
| API framework | ASP.NET Core Web API |
| API style | Controllers |
| Persistence | SQLite |
| ORM | Entity Framework Core |
| API docs | Swagger / Swashbuckle |
| Unit tests | xUnit |
| Integration tests | ASP.NET Core `WebApplicationFactory` |
| External API tests | Playwright API testing |
| Coverage | Coverlet / XPlat Code Coverage |

---

## 📂 Project Structure

```text
TaskTrackerProject/
│
├── TaskTracker.slnx
│
├── TaskTracker.Api/
│   ├── Controllers/
│   │   ├── HealthController.cs
│   │   └── TaskItemController.cs
│   ├── Data/
│   │   ├── TaskTrackerDataContext.cs
│   │   └── TaskTrackerDesignTimeDataContextFactory.cs
│   ├── DTOs/
│   │   ├── CreateTaskRequest.cs
│   │   ├── GetTaskRequest.cs
│   │   ├── HealthResponse.cs
│   │   ├── TaskItemResponse.cs
│   │   ├── UpdateTaskRequest.cs
│   │   └── ...
│   ├── Extensions/
│   │   ├── HealthReportExtensions.cs
│   │   └── TaskItemQueryExtensions.cs
│   ├── Models/
│   │   ├── Enums/
│   │   │   ├── TaskItemStatus.cs
│   │   │   └── TaskPriority.cs
│   │   └── TaskItem.cs
│   ├── Migrations/
│   │   ├── *_InitialCreate.cs
│   │   ├── *_AddressedReviewComments.cs
│   │   └── TaskTrackerDataContextModelSnapshot.cs
│   ├── Services/
│   │   └── TaskService.cs
│   ├── Program.cs
│   └── appsettings.json
│
├── TaskTracker.Api.Tests/
│   ├── Unit.Tests/
│   ├── Integration.Tests/
│   ├── E2E.Tests/
│   ├── Extensions/
│   ├── Config/
│   └── testsettings.properties
│
├── docs/
│   ├── review-findings-and-status.md
│   └── review-playbook.md
│
├── coverlet.runsettings
├── .gitignore
└── README.md
```

---

## 🧩 Solution Entry Point

The repo is wrapped by:

```text
TaskTracker.slnx
```

It includes:

```text
TaskTracker.Api/TaskTracker.Api.csproj
TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj
```

Use the solution file when you want to work with the API and tests together:

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject"
/usr/local/share/dotnet/dotnet sln TaskTracker.slnx list
/usr/local/share/dotnet/dotnet build TaskTracker.slnx
```

Use the individual project files when you want a narrower run, such as focused unit tests or running only the API.

---

## 🏛️ Architecture Overview

### Request flow

```mermaid
flowchart TD
    Client[API client / Swagger / Playwright] -->|HTTP request| Controller[TasksController]
    Controller -->|Request DTO / query model| Validation[ASP.NET Core model validation]
    Validation -->|Valid request| Service[TaskService]
    Validation -->|Invalid request| BadRequest[400 Bad Request]
    Service -->|EF Core query or mutation| DbContext[TaskTrackerDataContext]
    DbContext -->|SQLite provider| Database[(SQLite database)]
    Database --> DbContext
    DbContext --> Service
    Service -->|TaskItem domain model| Controller
    Controller -->|TaskItemResponse DTO| Client
```

### Health-check flow

```mermaid
flowchart TD
    Client[API client / Swagger] -->|GET /health| HealthController[HealthController]
    HealthController -->|CheckHealthAsync| HealthCheckService[HealthCheckService]
    HealthCheckService -->|database check| DbContext[TaskTrackerDataContext]
    DbContext -->|CanConnect| Database[(SQLite database)]
    Database --> DbContext
    DbContext --> HealthCheckService
    HealthCheckService -->|HealthReport| HealthController
    HealthController -->|HealthResponse record| Client
```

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

| Layer | Responsibility |
|---|---|
| `TasksController` | Routes, HTTP status codes, request DTOs, response DTOs |
| `TaskService` | Task behavior: create, update, complete, delete, fetch |
| `TaskTrackerDataContext` | EF Core database access |
| SQLite | Local persisted task data |

`TasksController` does not directly talk to the database. That keeps HTTP concerns separate from task behavior and persistence. `HealthController` delegates to ASP.NET Core health checks, which include an EF Core database connectivity check.

---

## 📌 API Endpoints

Base URL when running locally:

```text
http://localhost:5120
```

| Method | Endpoint | Purpose | Success |
|---|---|---|---|
| `GET` | `/api/tasks` | Get tasks, optionally filtered and sorted | `200 OK` |
| `GET` | `/api/tasks/{id}` | Get one task by ID | `200 OK` |
| `POST` | `/api/tasks` | Create a new task | `201 Created` |
| `PUT` | `/api/tasks/{id}` | Update an existing task | `200 OK` |
| `PATCH` | `/api/tasks/{id}` | Mark a task as completed | `200 OK` |
| `DELETE` | `/api/tasks/{id}` | Delete a task | `204 No Content` |
| `GET` | `/health` | Check application and database health | `200 OK` or `503 Service Unavailable` |

---

## 🩺 Health Response Shape

`GET /health` returns a structured response backed by ASP.NET Core health checks and the EF Core database health-check package.

```json
{
  "status": "Healthy",
  "totalDuration": "00:00:00.0012345",
  "checks": {
    "database": {
      "status": "Healthy",
      "description": null,
      "duration": "00:00:00.0010000"
    }
  }
}
```

The response is represented by `HealthResponse` and `HealthCheckResponse` records.

---

## 🧾 Task Shape

Each task response contains:

| Field | Type | Notes |
|---|---|---|
| `id` | `int` | Assigned by the API |
| `title` | `string` | Required |
| `description` | `string?` | Optional |
| `dueDate` | `DateTime` | Task due date |
| `priority` | `string` | `Low`, `Medium`, or `High` |
| `status` | `string` | Usually `Todo` or `Completed` |
| `createdAtUtc` | `DateTime` | Assigned by the API |
| `completedAtUtc` | `DateTime?` | Null until completed |

---

## 📨 Request Examples

### Get tasks with filtering and sorting

```http
GET /api/tasks?status=Completed&priority=High&sortBy=dueDate&sortDirection=desc
```

Supported query parameters:

| Query parameter | Example | Purpose |
|---|---|---|
| `status` | `Completed` | Return tasks with a matching status |
| `priority` | `High` | Return tasks with a matching priority |
| `sortBy` | `dueDate` | Sort by a supported task field |
| `sortDirection` | `desc` | Sort ascending or descending |

If no query parameters are provided, the API returns tasks ordered by `id`.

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

---

## 🛡️ Validation Rules

The API keeps validation at the DTO boundary and uses enums inside the domain model.

```text
Request DTOs validate incoming strings.
TaskItem stores priority and status as enums.
Response DTOs return readable strings.
```

Create and update requests validate:

| Field | Rule |
|---|---|
| `title` | Required |
| `priority` | Required |
| `priority` | Must be `Low`, `Medium`, or `High` |

`GET /api/tasks` query parameters validate:

| Query parameter | Rule |
|---|---|
| `status` | Optional; must be `Todo`, `In Progress`, or `Completed` |
| `priority` | Optional; must be `Low`, `Medium`, or `High` |
| `sortBy` | Optional; must be `id`, `title`, `dueDate`, `priority`, or `createdAtUtc` |
| `sortDirection` | Optional; must be `asc` or `desc` |

Invalid requests return:

```text
400 Bad Request
```

Validation errors use ASP.NET Core `ValidationProblemDetails`, with field names under `errors`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Priority": [
      "Priority must be either of Low, Medium or High"
    ]
  }
}
```

Integration tests assert this response shape for invalid create requests and invalid `GET /api/tasks` query parameters.

`TaskItem.Priority` and `TaskItem.Status` do not need regex validation attributes because they are strongly typed as `TaskPriority` and `TaskItemStatus` enums. The service converts validated request strings into enum values before saving.

---

## 🗄️ Database & Migrations

The app uses SQLite with EF Core migrations.

Connection string:

```json
{
  "ConnectionStrings": {
    "TaskTrackerDb": "Data Source=Data/tasktracker.db"
  }
}
```

At startup, the API applies pending migrations:

```csharp
dataContext.Database.Migrate();
```

### Create a migration

From the API project folder:

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject/TaskTracker.Api"
/usr/local/share/dotnet/dotnet ef migrations add MigrationName
```

### Apply migrations

```bash
/usr/local/share/dotnet/dotnet ef database update
```

### Git rule

Commit migration files:

```text
TaskTracker.Api/Migrations/
```

Do not commit local SQLite database files:

```text
TaskTracker.Api/Data/tasktracker.db
TaskTracker.Api/Data/tasktracker.db-shm
TaskTracker.Api/Data/tasktracker.db-wal
```

---

## ▶️ Running the API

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

---

## 📚 Swagger

When the app is running in Development mode, Swagger is available at:

```text
http://localhost:5120/swagger
```

Use Swagger to manually explore the API without writing curl commands.

---

## 🧪 Testing

The test project has three layers.

| Layer | Purpose | Requires API running? |
|---|---|---|
| Unit tests | Test controller/service/config behavior directly | No |
| Integration tests | Exercise the API through in-memory test hosting | No |
| Playwright API tests | Hit a real running API process | Yes |

### All tests through the solution

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject"
/usr/local/share/dotnet/dotnet test TaskTracker.slnx
```

### Unit tests

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject"
/usr/local/share/dotnet/dotnet test TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj --filter "FullyQualifiedName~Unit.Tests"
```

Current unit-test status:

```text
44 passing
```

### Integration tests

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject"
/usr/local/share/dotnet/dotnet test TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj --filter "FullyQualifiedName~Integration.Tests"
```

Integration tests use `WebApplicationFactory` and an in-memory SQLite database.

### Playwright API tests

Playwright API tests call a real API at the URL configured in:

```text
TaskTracker.Api.Tests/testsettings.properties
```

Current config:

```properties
baseUrl=http://localhost:5120
timeoutMs=30000
```

Terminal 1 — start the API:

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject/TaskTracker.Api"
/usr/local/share/dotnet/dotnet run
```

Terminal 2 — run Playwright API tests:

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject"
/usr/local/share/dotnet/dotnet test TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj --filter "FullyQualifiedName~TaskTrackerAPITests"
```

If these fail with `ECONNREFUSED`, the API is probably not running at `http://localhost:5120`.

---

## 📊 Coverage

Coverage is configured with:

```text
coverlet.runsettings
```

Run unit tests with coverage:

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject"
/usr/local/share/dotnet/dotnet test TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj \
  --filter "FullyQualifiedName~Unit.Tests" \
  --collect:"XPlat Code Coverage" \
  --settings coverlet.runsettings
```

The settings file excludes generated or low-signal files such as:

- `obj/**/*.cs`
- EF Core migrations
- designer files
- EF design-time factory
- `Program.cs`

---

## 🔍 Review Workflow

Use this trigger phrase to run the full review flow:

```text
Run full review
```

This phrase is project-independent: use it in any repo when you want the relevant full review flow for that project.

For major changes, use the project review playbook:

[Review Playbook](docs/review-playbook.md)

Current review status is tracked here:

[Review Findings and Current Status](docs/review-findings-and-status.md)

Use the playbook after meaningful changes to:

- API behavior;
- EF Core migrations;
- DTOs;
- tests;
- dependencies;
- documentation.

---

## 🧭 Current Learning Status

### Completed so far

- ✅ ASP.NET Core Web API project
- ✅ Controller-based CRUD endpoints
- ✅ Swagger setup
- ✅ Request DTOs
- ✅ Response DTOs
- ✅ Basic validation
- ✅ Service layer
- ✅ SQLite persistence with EF Core
- ✅ EF Core migrations
- ✅ Async service/controller methods
- ✅ Unit tests
- ✅ Integration tests
- ✅ Playwright API tests
- ✅ Filtering and sorting for `GET /api/tasks`
- ✅ Extension methods for task query composition, response mapping, health report mapping, and test validation helpers
- ✅ Pattern matching with switch expressions for sorting
- ✅ Strongly typed enums for task priority and status inside the domain model
- ✅ Record DTOs for task and health responses
- ✅ DB-backed structured health checks
- ✅ Validation error response contract with `ValidationProblemDetails`
- ✅ Coverage settings
- ✅ Review playbook and review findings tracker
- ✅ Solution wrapper with `TaskTracker.slnx`
- ✅ `.gitignore` cleanup for generated files

### Good next steps

- 🔜 Rerun the standard review playbook after the next feature slice

---

## 🧹 Git Notes

Generated files should not be committed. The `.gitignore` excludes:

- `bin/`
- `obj/`
- `TestResults/`
- local SQLite database files such as `*.db`
- Playwright generated output
- IDE and OS-specific files

Before committing:

```bash
git status
```

Only source files, project files, configs, migrations, and documentation should normally be staged.

---

## 🌱 Why this project exists

This is a hands-on C#/.NET learning project. It is intentionally small, but each step adds a real backend engineering concept:

```text
CRUD → validation → service layer → persistence → async → tests → review discipline
```

Small app, serious reps. That’s the whole charm.
