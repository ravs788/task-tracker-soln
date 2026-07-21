# TaskTracker Review Findings and Current Status

Last updated: 2026-07-21 22:06 IST

This document captures the findings from the recent documentation, test, coverage, and C#/.NET reviews of the TaskTracker API project. It is intended as a living status note for what has been resolved and what remains.

## Current verification status

| Check | Status | Notes |
|---|---|---|
| Build | Passing | `dotnet build TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj` completed with 0 warnings and 0 errors. |
| Unit tests | Passing | 28 unit tests passed. |
| Unit coverage | Passing with coverage settings | Unit-test coverage was generated with `--settings coverlet.runsettings`; generated files, migrations, design-time code, and startup code are excluded. |
| Integration tests | Passing locally | Local terminal run was reported passing. Integration tests still hang in the Codex session during execution/discovery. |
| Playwright API tests | Not run in latest review | These require the API to be running separately at `http://localhost:5120`. |
| README | Updated | README now reflects EF Core migrations and current next steps. |

## Review comments status

| # | Review added at | Review addressed at | Review comment | Status | Details | Evidence / next action |
|---|---|---|---|---|---|---|
| 17 | 2026-07-21 21:50 IST | — | `APITestConfigTests` leave temporary files behind | Open / low severity | The new config tests create temporary `.properties` files under the OS temp folder and do not delete them. The behavior is correct, but repeated runs can leave small test artifacts. | Use `try/finally`, `IDisposable`, or a per-test temp directory cleanup helper. |
| 16 | 2026-07-21 21:50 IST | 2026-07-21 22:06 IST | Coverage report includes generated and low-signal files | <span style="color: green; font-weight: 600;">Completed</span> | The generated coverage report included source-generated `obj` files, EF migrations, and startup/design-time code, making the raw line-rate noisy. | Added `coverlet.runsettings`; coverage now excludes generated files, migrations, design-time code, and `Program.cs`. Verified with `dotnet test ... --collect:"XPlat Code Coverage" --settings coverlet.runsettings`. |
| 15 | 2026-07-21 21:50 IST | 2026-07-21 21:52 IST | README next-step section is stale | <span style="color: green; font-weight: 600;">Completed</span> | README listed response DTO mapping, stronger integration assertions, and API config tests as next steps even though those items were already completed. | README current learning status now lists those items as completed, and the next-step list now focuses on remaining work. |
| 14 | 2026-07-21 21:50 IST | 2026-07-21 21:55 IST | Response DTO nullable annotations do not match current contract | <span style="color: green; font-weight: 600;">Completed</span> | `TaskItemResponse.Title`, `Priority`, and `Status` were nullable even though the entity and API behavior treat those fields as required/non-null. | `TaskItemResponse.Title`, `Priority`, and `Status` are now non-nullable strings with safe `string.Empty` defaults; `Description` remains nullable. |
| 13 | 2026-07-21 21:50 IST | 2026-07-21 22:01 IST | Integration tests still deserialize API responses into EF entity type | <span style="color: green; font-weight: 600;">Completed</span> | The API returns `TaskItemResponse`, but integration tests were still deserializing several HTTP responses into `TaskItem`. | Integration tests now deserialize HTTP responses into `TaskItemResponse`; `TaskItem` remains only for database seed entities in the test factory. |
| 12 | 2026-07-21 21:50 IST | — | Playwright API tests require separately running API | Open / known operational behavior | This is expected because the selected Playwright API test approach assumes the real API is already running. | Start the API with `dotnet run` from `TaskTracker.Api`, then run Playwright API tests with `dotnet test TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj --filter "FullyQualifiedName~TaskTrackerAPITests"`. |
| 11 | 2026-07-21 21:50 IST | — | Integration tests hang in Codex session | Open / verification gap | Integration tests still hang when run from this Codex session. This appears to be a local execution/session issue rather than a compile error. | Continue verifying integration tests from the local terminal with `dotnet test TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj --filter "FullyQualifiedName~Integration.Tests"`. |
| 10 | 2026-07-21 21:50 IST | 2026-07-21 21:50 IST | `APITestConfig.Load` has no unit tests | <span style="color: green; font-weight: 600;">Completed</span> | The Playwright API tests depend on `testsettings.properties`, so the config-loading helper should be directly tested. | Added unit tests for loading `baseUrl`, loading `timeoutMs`, ignoring blank lines/comments, and keeping the default timeout when `timeoutMs` is invalid. |
| 9 | 2026-07-21 21:50 IST | 2026-07-21 21:50 IST | Controllers still return EF entities directly | <span style="color: green; font-weight: 600;">Completed</span> | `TaskItemResponse` existed, but controller actions returned `TaskItem` directly. | `TasksController` now maps `TaskItem` to `TaskItemResponse` for `GET`, `POST`, `PUT`, and `PATCH`; controller unit tests were updated and passed. |
| 8 | 2026-07-21 21:50 IST | 2026-07-21 21:50 IST | Database schema allows nulls for fields the API treats as required | <span style="color: green; font-weight: 600;">Completed</span> | Request DTOs required `Title` and `Priority`, but the EF model and initial migration allowed nullable columns. | `TaskItem.Title`, `TaskItem.Priority`, and `TaskItem.Status` are now non-nullable; `AddressedReviewComments` migration updates existing nulls and changes the columns to `NOT NULL`. |
| 7 | 2026-07-21 21:50 IST | 2026-07-21 21:50 IST | Integration tests should assert mutation behavior | <span style="color: green; font-weight: 600;">Completed</span> | Several integration tests previously checked only HTTP status codes. | `POST`, `PUT`, `PATCH`, and `DELETE` tests now assert response bodies and/or follow-up state. |
| 6 | 2026-07-21 21:50 IST | 2026-07-21 21:50 IST | Integration tests should not mutate only shared seeded records | <span style="color: green; font-weight: 600;">Completed</span> | Mutation tests used shared seeded IDs like `1` and `2`, which made tests more coupled to seed data. | `PATCH`, `PUT`, and `DELETE` integration tests now create a task first and use the created task ID. |
| 5 | 2026-07-21 21:50 IST | 2026-07-21 21:50 IST | UTC timestamp issue in service | <span style="color: green; font-weight: 600;">Completed</span> | `TaskService` used `DateTime.Now` for fields named `CreatedAtUtc` and `CompletedAtUtc`. | `TaskService` now uses `DateTime.UtcNow`; unit test seed data was also updated to use UTC timestamps. |
| 4 | 2026-07-21 21:50 IST | 2026-07-21 21:50 IST | Local SQLite database files should not be committed | <span style="color: green; font-weight: 600;">Completed</span> | Generated local database files belong to the developer machine, not source control. | `.gitignore` excludes SQLite database artifacts such as `tasktracker.db`, `tasktracker.db-shm`, and `tasktracker.db-wal`. |
| 3 | 2026-07-21 21:50 IST | 2026-07-21 21:50 IST | Initial EF Core migration should exist | <span style="color: green; font-weight: 600;">Completed</span> | The initial database schema should be represented as source-controlled migration files. | Initial migration files exist under `TaskTracker.Api/Migrations`, including `20260721114659_InitialCreate.cs` and the model snapshot. |
| 2 | 2026-07-21 21:50 IST | 2026-07-21 21:50 IST | App startup should use EF Core migrations | <span style="color: green; font-weight: 600;">Completed</span> | The API should apply pending migrations on startup instead of only creating the database shape directly. | `Program.cs` uses `dataContext.Database.Migrate();`. |
| 1 | 2026-07-21 21:50 IST | 2026-07-21 21:50 IST | README migration drift | <span style="color: green; font-weight: 600;">Completed</span> | README previously said the app used `EnsureCreated()` even after the API moved to EF Core migrations. | README now documents `Database.Migrate()`, database setup, migrations, and the rule that migration files should be committed while local SQLite database files should not. |

## Recommended next work

1. Add filtering and sorting to `GET /api/tasks`.
2. Improve validation and error response shape.
