[Workshop home](../../README.md) / [All exercises](../README.md) / **Retired reference**

# Retired exercise: modernize a workflow with tests and GitHub CI

> [!WARNING]
> This guide is retained as optional reference, not a selectable workshop path.
> The current [Exercise 4 offers WA public-service prototypes](https://github.com/QuantumChar/ai-hackathon-use-cases/blob/main/WA-STATE-LAB.md).

**Reference use:** learning safe code change, tests, Copilot review
and pull-request quality automation before adopting cloud deployment.
**Build:** title search/region filtering in the copied MVC app, with regression
tests and a GitHub Actions build/test workflow.
**Finish:** a working change, human-reviewed PR and a successful relevant CI run.
This retired guide is not a requirement for any current exercise.

Use the copied [EcologyJobs app](../../starter-apps/EcologyJobs/README.md).
It has fictional jobs, SQLite applied-state persistence and baseline tests.
.NET 8 training requires approval; a supported-runtime variant can be used after
the organizer rehearses it. Runtime upgrading is Exercise 3, not hidden scope here.
No Azure subscription is required.

## Dependencies and supplied content

Complete the [day-of setup check](../00-setup.md); there is no advance attendee
preparation. Create/clone your individual copy; **team repo** below means that
copy. These dependencies apply on your work laptop **and** in the lab:

| Dependency | What to confirm |
|---|---|
| Approved editor/Copilot, Git and team repo | Chat works; local workspace and branch/PR destination are approved |
| Sample's .NET SDK/runtime | Included baseline uses .NET 8, or the organizer supplies a rehearsed supported variant; verify SDK and runtime, not just the editor extension |
| NuGet/package network access | Baseline restore/tests succeed through approved feeds |
| GitHub Actions | Runner and workflow permissions are available for the hosted CI outcome |

Do not assume a blank lab includes the required tools or a workspace.
Install the missing SDK/runtime and optional CLI tools using
[Install missing tools](../00-setup.md#install-missing-tools), then return here.
The copied source is the starter, not a running app/database or active pipeline:
restore/run it and create the branch, tests/change and CI workflow in this exercise.
A coach helps with approved setup/access if a dependency is missing; do not disable policies or install
unapproved runtimes. The included app, fictional jobs, tests and CI example
provide all exercise material. No customer application, dataset or laptop files
are required.

## Step 1 - get a baseline and choose the behavior (25 minutes)

Workspace/Chat not ready? Complete the [three-step quick start](../00-setup.md).
If already ready, continue here; do not repeat setup.
In **Terminal > New Terminal** at repo root, run:

```powershell
git rev-parse --show-toplevel
git switch -c team/safe-search
```

Expand `starter-apps > EcologyJobs` in Explorer and open its `README.md`. Follow
[Lab 01](../01-understand.md), including exact starter run commands and the
Copilot baseline/request-map prompts. Let Copilot propose and, after review,
run the local commands. Record baseline and one user story in the workbook.

**Check:** six fictional rows and working applied markers; driver and reviewer
can explain controller/catalog/database/view responsibilities.

## Step 2 - protect behavior before editing (50 minutes)

Follow [Lab 02](../02-protect.md). Read the existing tests, add a relevant
characterization test with Copilot, and prove a deliberate local behavior
mutation causes it to fail. Restore only that deliberate change and rerun.

**Check:** reviewed assertions and actual pass/fail/pass evidence. Do not use
a generated test that can only pass because it repeats the implementation.

## Step 3 - implement the small modernization slice (45 minutes)

Use the planning and implementation prompts in [Lab 03](../03-modernize.md).
Add title search and exact region filtering with clear/empty states, preserving
applied markers and anti-forgery handling. Keep edits in a small reviewable diff.

**Check:** one real query works. Do not add a new framework,
live data source, authentication system or cloud deployment.

## Step 4

**Add GitHub CI after Lab 03 (20 minutes).**

First complete Lab 03, including its 20-minute validation and
evidence review. Then return here for this final 20-minute CI block; do not
repeat the Lab 03 acceptance checks. If Lab 03 is incomplete, record which
behavior remains unverified before continuing.

Then open `templates\workflows\dotnet-quality.yml.example` with Copilot:

```text
Explain this inactive workflow example, the changed app/test projects and our
approved runtime choice. Propose a build/test workflow for this team repo.
Use pull_request and manual dispatch, contents:read and no deployment credentials.
Preserve relevant tests and fail on restore/build/test errors.
Check the project paths and installed SDK/runtime versions; remove legacy SDK
setup only if all projects have actually moved to a supported target.
Do not use pull_request_target, elevated tokens or Azure deployment.
Follow organization-approved action versions/pinning.
Show the diff and what must be approved before enabling.
After I approve local file creation, adapt the inactive example into this
team repo's root .github/workflows/dotnet-quality.yml. Check that the source
example stays inactive. Do not push, dispatch, merge or change branch policies.
```

The example is intentionally **outside** `.github\workflows` and ends in
`.example`; cloning the workshop does not activate it. Review Copilot's proposal,
approve only the local file creation/adaptation and inspect the resulting diff.
Use these checkpoints as Copilot works:

1. Review runtime approval. The example installs 8.x and 10.x for the legacy
   training/upgrade paths; it is not a supported production configuration.
2. With organizer permission, create `.github\workflows` if absent and copy the
   example as `.github\workflows\dotnet-quality.yml`.
3. Keep paths correct for your team repo layout and use approved/pinned action
   revisions as required. The sample uses a Linux hosted runner; its YAML paths
   correctly use `/`, even when you edit it on Windows.
4. Ensure GitHub Actions/runners are allowed. Do not add any secret for this job.
5. Follow [GitHub save/review](../github-save-review.md); open a PR containing your
   feature, tests and reviewed workflow.
6. Observe the actual workflow run. If policy requires approval for a new
   contributor/workflow, have an authorized maintainer approve that exact run.

Ask Copilot to inspect the PR-triggered run for your exact commit and return
actual job/test conclusions. If a manual run is needed after merge, use
[save/review Step 7](../github-save-review.md#7-run-and-inspect-an-approved-workflow).
**Manual alternative:** copy/edit the example as described above, then
**GitHub > Actions > Workshop .NET quality > the relevant run** to inspect logs.
For manual dispatch, select **Run workflow** on the approved branch; the workflow
must first exist on the default branch. Never treat a skipped/no-test run as proof.

**Check:** a relevant non-skipped build/test job ran for the intended commit.
Branch/ruleset enforcement requires maintainer approval; do not weaken existing
branch policy just to merge a workshop PR.

## Step 5 - demonstrate and hand off in shared closing time

Show one successful filter, the saved state after reload, the focused test,
one human-reviewed Copilot suggestion, and the actual PR/CI result.
Now use [Lab 04](../04-adopt.md) and the
[workbook](../../templates/team-workbook.md) for common adoption/demo time; do
not add more features or leave the CI path unfinished to start Lab 04.

If CI was blocked, record "local behavior complete; hosted CI blocked" with the
actual cause. A local `dotnet test` run is not proof GitHub Actions succeeded.
No Azure deployment is performed or implied by this path.

## Cleanup and next step

Stop your app and retain only approved source/test evidence. Close disposable
PRs/branches or disable the training workflow if the owner requests it. Do not
delete the team repo or reset shared work. Plan a supported-runtime change or
an approved delivery/deployment pilot after the event.
