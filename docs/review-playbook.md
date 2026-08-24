# Review Playbook

Use this playbook after major changes or whenever you ask Codex to review the solution.

The goal is to keep reviews repeatable instead of relying on memory. It is especially useful after changes to API behavior, EF Core migrations, DTOs, tests, dependencies, or project structure.

## When to run a review

Run this review flow after any major change, such as:

- adding or changing API endpoints;
- changing `TaskService`, controllers, DTOs, or EF Core models;
- creating or editing migrations;
- changing validation behavior;
- adding a new test layer or changing test fixtures;
- changing NuGet packages or project files;
- updating README or project documentation;
- before committing a larger slice of work.

## How to ask Codex

Use this standard trigger phrase:

```text
Run full review
```

When you use this phrase in any project, Codex should run the relevant full review flow for that project. For this solution, that means code, test, coverage, and documentation review.

You can also use one of these longer prompts:

```text
Review the code using the TaskTracker review playbook.
```

```text
Use csharp-dotnet-reviewer, test-reviewer, coverage-reviewer, and documentation-reviewer on the current solution.
```

```text
I made a major change. Run the standard TaskTracker review.
```

Codex should then use the relevant review skills in this order.

## Review skill order

### 1. C#/.NET code review

Skill:

```text
csharp-dotnet-reviewer
```

Use this for:

- C# correctness;
- async paths;
- EF Core usage;
- migrations;
- dependency and project-file changes;
- nullable warnings;
- ASP.NET Core middleware and DI behavior.

Expected checks:

```bash
/usr/local/share/dotnet/dotnet build TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj
```

Run build and test checks sequentially for the same project output folder. Do not run `dotnet build` and `dotnet test` in parallel against `TaskTracker.Api.Tests`, because MSBuild can race on generated files such as `MvcTestingAppManifest.json`.

### 2. Test review

Skill:

```text
test-reviewer
```

Use this for:

- test layering;
- weak assertions;
- missing failure paths;
- brittle shared state;
- whether integration and Playwright tests prove real behavior.

Extra TaskTracker test review checks:

- Sorting tests should assert the full returned sequence, not only the first pair.
- Playwright API tests that create data against the real SQLite database should either clean up that data or use uniquely filterable test data so repeated runs remain predictable.
- When `GetTaskRequest` adds a new supported `sortBy` or filter value, add at least one focused service or integration test for that branch.

Expected checks:

```bash
/usr/local/share/dotnet/dotnet test TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj --filter "FullyQualifiedName~Unit.Tests"
```

Run integration tests locally when Codex cannot:

```bash
/usr/local/share/dotnet/dotnet test TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj --filter "FullyQualifiedName~Integration.Tests"
```

Run Playwright API tests only after starting the API separately:

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject/TaskTracker.Api"
/usr/local/share/dotnet/dotnet run
```

Then in another terminal:

```bash
cd "/Users/ravishankar/Documents/Learning/Career Growth/TaskTrackerProject"
/usr/local/share/dotnet/dotnet test TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj --filter "FullyQualifiedName~TaskTrackerAPITests"
```

### 3. Coverage review

Skill:

```text
coverage-reviewer
```

Use this for:

- whether test coverage proves meaningful behavior;
- blind spots hidden by passing tests;
- whether coverage is concentrated in low-risk code;
- where the next coverage investment has the best return.

Optional coverage command:

```bash
/usr/local/share/dotnet/dotnet test TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj --filter "FullyQualifiedName~Unit.Tests" --collect:"XPlat Code Coverage"
```

Do not chase raw coverage percentage by itself. Prefer behavior and risk coverage.

### 4. Documentation review

Skill:

```text
documentation-reviewer
```

Use this for:

- README drift;
- migration/setup instructions;
- test-running instructions;
- current status and next-step accuracy;
- links to review/status docs.

## Review output expected from Codex

Codex should report:

1. findings ordered by severity;
2. whether each finding is new, resolved, or still open;
3. exact file references where possible;
4. verification results;
5. recommended next actions.

If the review changes the status of previous findings, update:

```text
docs/review-findings-and-status.md
```

When updating `docs/review-findings-and-status.md`:

- add every newly discovered review finding to the top of the review comments table;
- keep unresolved/newer findings above older or completed findings;
- include the date and time the review finding was added;
- when a finding is addressed, keep the row in the table, change the status to the green `Completed` tag, and fill in the date and time it was addressed;
- do not delete completed findings unless the user explicitly asks for archival cleanup;
- keep the evidence / next action column current so it describes either the completed evidence or the next fix.

If the change completes a planned learning activity, update:

```text
/Users/ravishankar/Documents/Learning/Career Growth/CSharp_Learning_Plan.xlsx
```

## Current known review caveats

- Integration tests may hang in the Codex session even when they pass locally.
- Playwright API tests require the API to be running separately.
- Local SQLite database files are ignored and should not be committed.
- EF Core migration files should be committed.
