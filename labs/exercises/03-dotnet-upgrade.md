# Exercise 3: upgrade the legacy .NET app with GitHub Copilot upgrade

**Choose this for:** existing .NET teams learning a guided framework/dependency upgrade.
**Build:** an upgraded copy of the supplied MVC app and test project.
**Finish:** both projects on the approved .NET 10 LTS target, reviewed dependencies,
passing behavior checks, and an upgrade PR with assessment/plan/evidence.
Azure deployment is not required for this exercise.

## Confirmed tool name

The current documented product name is **GitHub Copilot upgrade**. The Copilot
app's picker entry is **Upgrade**; VS Code documents `@upgrade`, while Visual
Studio documents **Modernize** / `@Modernize`. These are environment-specific
entry points, not contradictory product names.

See the current [overview](https://learn.microsoft.com/en-us/dotnet/core/porting/github-copilot-upgrade/overview)
and [installation instructions](https://learn.microsoft.com/en-us/dotnet/core/porting/github-copilot-upgrade/install).
Do not confuse it with the GitHub Copilot modernization agent's separate
Azure-specific migration/deployment work or the older .NET Upgrade Assistant.
Do not use the unrelated Azure service/SKU-upgrade workflow for this app exercise.

## Before you begin

- [Day-of setup](../00-setup.md), writable team repo and approved Copilot access.
  No advance attendee preparation is required.
- The copied [EcologyJobs starter](../../starter-apps/EcologyJobs/README.md), not
  the owner's original application folder.
- Approved .NET 8 SDK/runtime for the legacy baseline and .NET 10 SDK/runtime
  for the target. An installed SDK does not mean every older runtime is present.
- Current approved GitHub Copilot upgrade integration and package-feed access;
  verify the entry point during setup on your laptop or supplied lab.
- Approval to run unsupported .NET 8 only for isolated training. If disallowed,
  use an approved pre-captured baseline/assessment walkthrough and label the limitation.

**Work laptop or lab:** both need the approved SDKs/runtimes and specialized
upgrade integration, not just Copilot Chat. Use the lab if your laptop cannot
run the training baseline under policy; organizers verify lab compatibility.
The app and all fictional jobs/tests are included. No customer source or data,
Azure subscription or private files are needed.

The starter already uses ASP.NET Core MVC; it is **not** a .NET Framework,
Web Forms-to-Blazor, database migration or Azure deployment demonstration.
The framework upgrade, dependency alignment and behavior preservation are the scope.

## Step 1 - establish the baseline (25 minutes)

From the workshop clone root:

```powershell
git status --short
git switch -c team/dotnet-upgrade
dotnet --list-sdks
dotnet --list-runtimes
dotnet test .\starter-apps\EcologyJobs\EcologyJobs.Tests\EcologyJobs.Tests.csproj
```

Follow the [starter run steps](../../starter-apps/EcologyJobs/README.md#run-from-the-repository-root-in-powershell).
Observe the six fictional jobs, mark/unmark one Applied and reload. Record
baseline versions, test results and state behavior. Stop your local app before
the upgrade to avoid locked build output.

Ask Copilot to identify both `.csproj` files, their framework/package versions,
the solution file and likely compatibility concerns. Do not edit yet.
Commit or otherwise preserve only your reviewed baseline if permitted; never
clean/reset other people's changes.

## Step 2 - start GitHub Copilot upgrade in guided mode (10 minutes)

Choose **one** approved environment:

| Environment | Current documented entry |
|---|---|
| GitHub Copilot app | Agent picker > **Upgrade** |
| VS Code | Copilot Chat > `@upgrade`, or **Upgrade** in the agent picker |
| Visual Studio | Solution/project > **Modernize**, or Chat `@Modernize` |

If absent, follow the linked installation page for that host with organizer
approval. Do not assume a generic coding-agent session is the specialized tool.

Send this request through that entry point:

```text
Use guided mode to upgrade only the app and tests under starter-apps/EcologyJobs
from .NET 8 to the approved .NET 10 LTS target. Use this team branch.
Assess first; do not edit application code until I review the assessment and plan.
Include both projects and align Microsoft.EntityFrameworkCore packages with
the target using compatible supported stable versions from approved feeds.
Preserve MVC routes, synthetic-data-only source, SQLite applied-state behavior,
anti-forgery validation, local-only access and existing tests.
No live scraping, UI rewrite, cloud resources, deployment or business-rule changes.
Do not upgrade other workshop starters or add unrelated modernization scenarios.
```

## Step 3 - review the assessment and choices (20 minutes)

The documented tool writes its upgrade state under
`.github\upgrades\<scenarioId>`. Inspect the actual output location reported by
your installed version. Do not create a fake completed assessment yourself.

Review `assessment.md` and confirmed decisions in `upgrade-options.md` where
provided. Ask:

```text
Explain each proposed framework/package change, breaking-change risk and
validation step using the actual project files and assessment.
Which findings are observed and which still need verification?
Identify any proposal outside the two-project scope and remove it from the plan.
Pause for my approval before planning/execution continues.
```

**Check:** target is .NET 10 for both projects; stable dependency choices are
compatible; no claim that a build or upgrade already happened.

## Step 4 - review the plan and execute incrementally (45 minutes)

Review the generated `plan.md` and `tasks.md`, including scope, order, package
alignment and test steps. For this small two-project app an all-at-once approach
may be reasonable, but approve the actual recommendation rather than forcing it.

```text
Execute only the reviewed upgrade plan in this branch.
After each bounded change run the appropriate restore/build/tests.
Show failures and the specific proposed fix; do not suppress warnings,
disable tests, weaken assertions or add runtime roll-forward to fake success.
Pause on a required new dependency, unsupported API or expanded scope.
Update the generated task evidence with actual command outcomes.
```

Keep the original source folder untouched. If blocked, record the exact blocker
and preserve partial work; a framework string edit alone is not an upgrade.

## Step 5 - prove the target and preserved behavior (30 minutes)

From repo root:

```powershell
dotnet restore .\starter-apps\EcologyJobs\EcologyJobs.Tests\EcologyJobs.Tests.csproj
dotnet build .\starter-apps\EcologyJobs\EcologyJobs.Tests\EcologyJobs.Tests.csproj --no-restore --configuration Release
dotnet test .\starter-apps\EcologyJobs\EcologyJobs.Tests\EcologyJobs.Tests.csproj --no-build --configuration Release
```

Verify **both project files target `net10.0`** and build/test output actually
targets .NET 10. Run the upgraded web app using the starter's project-directory
commands; confirm output uses the intended runtime.

| Required check | Evidence |
|---|---|
| App and tests upgraded | Project diff + target build/test output |
| EF packages aligned | Reviewed dependency changes and restore/audit results |
| Six fictional jobs render | Observed local UI |
| Applied save/reload/uncheck still works | Before/after result on synthetic data |
| Invalid job and catalog protections retained | Existing focused tests |
| Anti-forgery and local-only boundary preserved | Diff review and targeted manual/HTTP checks |
| No copied real data or deployment added | Reviewed file list |

Treat new warnings and package audit findings explicitly. Direct controller tests
do not establish the full browser/HTTP boundary. Document what you checked.

## Step 6 - review, publish the branch and hand off (30 minutes)

Ask Copilot to compare the diff to the approved assessment and summarize changed
frameworks/packages, behavior evidence, remaining risks and rollback approach.
Have a human review it, then use [GitHub save/review](../github-save-review.md).
Include sanitized upgrade-state artifacts when permitted by the team policy.

Optional within this block: adapt the
[quality workflow example](../../templates/workflows/dotnet-quality.yml.example)
for the upgraded branch. After all projects are .NET 10, remove its legacy 8.x
SDK requirement and verify CI restores/builds/tests the upgraded projects.
Keep deployment out of this PR.

**Done:** reviewed upgrade PR, target-version proof and preserved behavior,
not merely generated planning documents. A failed/incomplete upgrade is a
valid learning result when honestly labeled, but not a completed exercise.

## Cleanup and next step

Stop your local app. Keep approved source/evidence and remove only your disposable
demo database if required by retention rules. No cloud cleanup is needed.
Propose one owned supported-runtime pilot for the 30-day backlog; production
architecture, identity, data migration and Azure deployment require separate approval.
