[Workshop home](../README.md) / [Participant guide](README.md) / **Optional .NET reference**

# Lab 01: understand before changing

> [!NOTE]
> This is an optional .NET reference lab, not a prerequisite for the four exercises.

**Time:** 25 minutes. **Entry:** [day-of setup](00-setup.md) confirmed on your work
laptop or assigned lab; approved .NET runtime and package-feed access.
**Exit:** a verified request map, baseline evidence, and one bounded challenge.

Use the [included starter's run instructions](../starter-apps/EcologyJobs/README.md#run-from-the-repository-root-in-powershell)
with Copilot. Paste:

```text
Read starter-apps/EcologyJobs/README.md and both project files.
Propose its baseline restore/build/test and loopback-only run commands for this
repo. After I review and approve local execution, run them one at a time,
report actual failures/warnings and launch the app from its web-project folder
with the documented Development setting. Return the actual local URL.
Do not edit source, install tooling, upgrade packages or deploy.
Tell me how to stop only this app before rebuilding or testing changed code.
```

Review the command plan, approve only these local actions, then open the returned
URL yourself. Manual alternative: run the linked starter commands in PowerShell.
Keep the app terminal separate from your Git/test terminal; return the latter to
the repo root when a command says "from repo root." No private source
or data is needed. Confirm six fictional jobs load before continuing.

1. Copy the [team workbook](../templates/team-workbook.md) to an approved workspace.
   Record your chosen scenario, user pain, baseline branch/commit if available,
   SDK/runtime versions, and participation mode.
2. Observe the six synthetic rows. Mark one Applied, reload, then unmark it.
   Record what persisted and where. No search or region filter exists yet.
3. Use the prompt below. Inspect the referenced files yourself and correct at
   least one assumption or document that you verified the explanation.
4. Confirm the optional title-search/region-filter scope. For a numbered exercise,
   return to the [chooser](README.md).
   Write scope, non-goals, and acceptance checks before asking for edits.

```text
In this exercise copy, explain one GET / request and one Applied checkbox POST.
Read Program.cs, HomeController.cs, SampleJobCatalog.cs, AppDbContext.cs,
JobPosting.cs and Views/Home/Index.cshtml. Cite file locations.
Identify the data source, persisted state, anti-forgery boundary and deployment
limitations. Distinguish observed facts from risks needing validation.
Do not edit files or call external services.
```

**Default mission statement:** "Help a public-sector job seeker find relevant
sample vacancies without losing their saved applied markers."
This is a fictional workflow; do not add applicant ranking or hiring automation.

**Coach checkpoint:** another team member can trace browser -> controller ->
JSON catalog / SQLite -> view. The team can explain why a new dashboard, a live
scraper, or a full platform migration is outside this slice.

Next: [Lab 02](02-protect.md).
