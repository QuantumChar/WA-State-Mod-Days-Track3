[Workshop home](../README.md) / [Participant guide](README.md) / **Optional .NET reference**

# Lab 03: modernize one useful slice

**Suggested time:** 65 minutes.
**Entry:** scope and safety net agreed. **Exit:** working change with reviewed evidence.

> [!NOTE]
> This is optional .NET reference material. Teams follow their selected numbered exercise instead.

## 1. Plan before editing (10 minutes)

```text
Plan the smallest change to the existing MVC jobs page:
- GET parameters q (title search) and location (exact region selection).
- Title search trims surrounding whitespace and ignores case.
- Blank q/location means no restriction; combined filters use AND.
- Case-insensitive exact location matching; an unknown region returns no rows.
- Preserve Applied values across searches, clear, and page reload.
- Labeled keyboard-usable controls, clear action, result count and empty state.
Preserve anti-forgery validation and the synthetic-data-only boundary.
Use the existing project/test patterns; no new dependencies or external service.
List files, tests, risks and non-goals. Do not edit until the plan is reviewed.
```

Have the reviewer approve the plan. Avoid scaffolding a new SPA, replacing the
database, or upgrading the runtime as part of this default challenge.

## 2. Implement in small increments (35 minutes)

Ask Copilot for one step at a time: testable filter behavior, controller wiring,
then GET form and visible state. Choose the simplest design that can be tested;
do not force an architecture rewrite. Region options should come from the full
catalog so choosing one filter does not remove other valid options.

```text
Implement the first reviewed increment only: testable search/filter behavior
with focused tests matching our independently reviewed expected results.
Run those tests and show the actual diff/result before continuing.
After I approve the next increment, wire the controller, then the labeled GET
form and clear/count/empty states using the existing MVC patterns.
Preserve Applied persistence and anti-forgery; no new dependencies or runtime
upgrade. Stop on failing checks or any proposal outside this slice.
```

Run relevant tests between changes. Read the actual diff; reject unrelated edits.
Checkpoint during implementation: at least one real query works and the app still runs.
If behind, finish title search first and mark region filtering incomplete.

## 3. Validate the change (15 minutes)

Expected results use the unmodified synthetic fixture:

| Check | Expected result |
|---|---|
| No filters | Six jobs |
| `q=analyst`, then `q= ANALYST ` | Same two analyst jobs |
| `location=North Region` | Permit Services Specialist and Park Operations Coordinator |
| `q=specialist` + `location=North Region` | Permit Services Specialist only |
| Unknown query or unknown region | Zero results with a helpful empty state, not an exception |
| Clear filters | Six rows; form state cleared |
| Mark DEMO-002 Applied, filter it out, clear, reload | DEMO-002 remains marked; other jobs unchanged |
| Keyboard-only form use | Labels available, focus visible, submit and clear operable |
| Existing checkbox POST | Save still works; anti-forgery token still sent |

Cover filter semantics and persistence with focused automated tests. Check
rendered form behavior manually; direct controller tests cannot establish it.
Inspect URLs/form values, confirm no secret or personal data appears, and
record actual results instead of copying expected results into the workbook.

Ask Copilot to run the scoped build/tests and compare them to the acceptance
matrix, then walk you through the browser-only checks it cannot observe:

```text
Validate our change against every acceptance row in this lab.
Run the relevant build/tests and inspect the changed diff; report failures.
Separate automated evidence from browser/keyboard checks I must perform.
Tell me the exact URL/query/control action and expected result for each manual
check; record my observed result, not a prefilled pass. Do not weaken assertions.
```

**Manual command alternative** from repo root:

```powershell
dotnet build .\starter-apps\EcologyJobs\EcologyJobs.Web\EcologyJobs.Web.csproj
dotnet test .\starter-apps\EcologyJobs\EcologyJobs.Tests\EcologyJobs.Tests.csproj
git diff --stat
git diff --check
```

## 4. Review and capture evidence (5 minutes)

Ask Copilot for review assistance, then have a person inspect the changed code,
assertions, dependency changes (if any), and limitations. Capture a before/after
screenshot using only fictional data and a test result summary. Commit only
your team's reviewed changes if permitted; do not run `git add .` indiscriminately.

Stop adding features. Stretch ideas belong in the backlog until this slice is done.
No cloud deployment or production readiness is implied by passing these checks.
This completes the optional local work. Use [Lab 04](04-adopt.md) in the shared closing block.
