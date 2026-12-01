[Workshop home](../../README.md) / [Exercise 3](../../labs/exercises/03-dotnet-upgrade.md) / **.NET starter**

# Public Service Jobs: workshop exercise copy

This is an isolated adaptation of the existing Ecology Jobs ASP.NET Core MVC app.
The original source folder is not modified. Code namespaces retain `EcologyJobs`
for traceability; the experience and fictional agencies are state-neutral.

> [!WARNING]
> **Local training only.** The inherited .NET 8 target and EF Core 8.0.11 dependency
> are intentionally visible modernization debt, not a recommended deployment baseline.
> .NET 8 reached end of support on November 10, 2026. Use only in an approved training
> environment; an organizer must approve this legacy runtime or prepare and rehearse a
> supported-runtime variant before inviting participants. Do not expose it to a network.
> See the [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core).

## What changed for the exercise

- Replaced Playwright/live GovernmentJobs scraping with six fictional JSON jobs.
- Removed the Playwright dependency, browser installation, and external job links.
- Retained MVC, SQLite, and the applied-checkbox workflow as the legacy baseline.
- Added anti-forgery validation, sample-ID validation, labeled checkboxes, and a
  loopback-only request guard. These are preparation changes, not participant work.
- Added baseline tests; no search/filter solution has been supplied.
- Excluded original Git history, local databases, assessment reports, and build outputs.
- Preserved bundled third-party library license files. See [publication notes](../../NOTICE.md).

## Run from the repository root in PowerShell

Install the .NET 8 SDK/runtime through your approved software channel. A .NET 10
SDK alone does not provide the .NET 8 runtime. Commands below target project files,
so they do not depend on SDK support for the `.slnx` format.

```powershell
dotnet --list-sdks
dotnet --list-runtimes
dotnet restore .\starter-apps\EcologyJobs\EcologyJobs.Tests\EcologyJobs.Tests.csproj
dotnet build .\starter-apps\EcologyJobs\EcologyJobs.Web\EcologyJobs.Web.csproj --no-restore
dotnet test .\starter-apps\EcologyJobs\EcologyJobs.Tests\EcologyJobs.Tests.csproj --no-restore
Set-Location .\starter-apps\EcologyJobs\EcologyJobs.Web
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --no-launch-profile --no-restore -- --urls http://127.0.0.1:5226
```

Open `http://127.0.0.1:5226`. Expect six fictional jobs. Check a box, reload, and
confirm it stays checked; uncheck it before the lab. Stop with Ctrl+C. Run the
web project from its directory as shown so content and the database have predictable paths.
NuGet restore and Copilot require approved network access; the running sample
does not contact an external data source. Do not suppress restore/audit warnings.

The SQLite database is `EcologyJobs.Web\ecologyjobs.db`, relative to this folder.
For a clean local reset, stop the app and delete only that generated database
(and its `-shm`/`-wal` sidecars, if present). Never use real application history.
Port conflict: use another available loopback port and update your browser URL.
The loopback guard intentionally prevents a shared hosted preview or remote attendee
access. It does not provide authentication or isolate users on the same machine.

## Exercise map

| File | Participant investigation |
|---|---|
| `EcologyJobs.Web\Program.cs` | Dependency injection, database initialization, local-only boundary |
| `EcologyJobs.Web\Controllers\HomeController.cs` | Read flow and applied-state write behavior |
| `EcologyJobs.Web\Services\SampleJobCatalog.cs` | Synthetic data boundary and explicit failures |
| `EcologyJobs.Web\Data\sample-jobs.json` | Six repeatable fictional inputs |
| `EcologyJobs.Web\Views\Home\Index.cshtml` | Accessible GET filter UI and existing checkbox behavior |
| `EcologyJobs.Tests\WorkshopBaselineTests.cs` | Baseline persistence and invalid-input tests |

Start with the [participant guide](../../labs/README.md).
[Optional Labs 01-03](../../labs/01-understand.md) explore a local feature;
[Exercise 3](../../labs/exercises/03-dotnet-upgrade.md) is the guided
runtime-upgrade path and does not require the optional labs.
This starter has not already been upgraded.
No live hiring, applicant screening, eligibility decisions, cloud deployment,
or real migration is performed by this starter.
