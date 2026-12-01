[Workshop home](../../README.md) / [All exercises](../README.md) / **Exercise 1**

# Exercise 1: public data to an Azure website

> [!NOTE]
> **Path 1 | Web + Azure**
>
> - **Choose this for:** an approachable GitHub Copilot + web + Azure publishing experience.
> - **Build:** an accessible earthquake-data explorer from a documented public API.
> - **Finish:** reviewed code in your team GitHub repo, a successful deployment run,
>   and an HTTPS Azure Static Web Apps URL displaying the reviewed snapshot.
> - **Not:** a Fabric/data-platform lab, emergency service, or arbitrary web-scraping exercise.

Work in this path only; do not complete the .NET labs first. Suggested planning
estimates are 25 minutes for plan/data review, 50 for build/test, and 85 for
review/create/publish/verify. Missing-tool installation, Azure provisioning and
sign-in delays may need more time; preserve the last working checkpoint instead
of claiming an unfinished deployment.
Cloud creation and publication require the organizer's approval before execution.

## Before you begin

- Complete the [day-of setup check](../00-setup.md) during the opening session
  and create/clone your individual repository copy (the **team repo** below).
  No advance preparation is required.
- Use VS Code + GitHub Copilot, Git, PowerShell 7, and Python 3 or an approved
  local static server. Install missing tools using
  [day-of tool setup](../00-setup.md#install-missing-tools). You do not need .NET.
- The primary cloud route uses **Azure CLI (`az`)** from Copilot's terminal tools.
  GitHub CLI (`gh`) supports PR/run inspection; manual alternatives remain below.
  Azure tooling/extensions do not come automatically with Copilot Chat.
- Use an approved Azure login with a funded subscription and permission to create
  a resource group/Static Web App and authorize GitHub integration/Actions.
  No resource group, website or deployment workflow is pre-created.
- Approve public access to the **site content** even if source code is private.
  Never publish internal repo folders, prompts, keys, or account configuration.
- Inspect [USGS feed documentation](https://earthquake.usgs.gov/earthquakes/feed/v1.0/geojson.php)
  and [reuse/credit guidance](https://www.usgs.gov/information-policies-and-instructions/copyrights-and-credits).
  Use the API, not scraped markup, logos, images, or copied website text.

**Work laptop or lab:** the dependencies above apply in either environment.
Use your own repository copy in either environment; no workspace is pre-created.
Install the required tools and create the Azure resources in Step 7 rather than
assuming a blank lab supplies them. Confirm creation permissions separately
from software availability. All source data and test fixtures are supplied;
you do not need files or datasets from your laptop.

**No Azure access?** Complete and review the local site, record "local only,"
and use the presenter's approved deployment walkthrough. Do not claim a hosted URL.

## Step 1 - open the starter and establish scope

Workspace/Chat not ready? Complete the [three-step quick start](../00-setup.md).
If already ready, continue here; do not repeat setup.
In **Terminal > New Terminal**, confirm you are at the repo root, then run:

```powershell
git rev-parse --show-toplevel
git switch -c team/public-data-site
```

In VS Code Explorer, expand `starter-apps > public-data-site` and open `index.html`
and `data > earthquakes.json`. This folder contains a minimal HTML page, a reviewed
snapshot helper, a prepared real public-data snapshot, and a separately labeled
synthetic fixture. The explorer implementation is intentionally your work.

Paste into Copilot Chat with that folder in context:

```text
Plan an accessible, no-framework HTML/CSS/JavaScript website in
starter-apps/public-data-site. Read the starter and data schema first.
Use data/earthquakes.json as a static snapshot, not a live browser API.
Show source/attribution, retrieval timestamp and snapshot-not-live disclaimer.
Add place-text search, minimum-magnitude selection, count and a sortable table.
Unknown magnitude must display as unknown, not zero.
Include loading, empty and fetch-failure states, keyboard labels and visible focus.
Treat data as untrusted: render text safely and validate any outgoing URL.
No framework, CDN, tracking, credentials, maps or emergency advice.
Propose files, acceptance checks and risks; do not edit or deploy yet.
```

**Check:** reviewer approves a small file plan and can explain why a snapshot
avoids API/CORS/network changes during the demo.

## Step 2 - inspect and refresh the public data

Open `Get-PublicSnapshot.ps1` and ask Copilot to explain its network destination,
field selection, validation and output path:

```text
Read starter-apps/public-data-site/Get-PublicSnapshot.ps1 and explain its source,
output, failure handling and data schema. Propose its exact PowerShell invocation
from this repo root. Do not edit the helper or fetch data until I review it.
```

After review, ask Copilot to run that one helper and validate its actual output:

```text
Run only the reviewed snapshot refresh. Check the returned exit status,
dataKind, sourceUrl, retrievedAt and recordCount against the events array.
Do not silently replace a failed refresh with synthetic records.
```

**Manual command alternative** from repo root:

```powershell
pwsh -File .\starter-apps\public-data-site\Get-PublicSnapshot.ps1
```

Open `data\earthquakes.json`. Verify `dataKind` is `public-snapshot`, the source
is USGS, `retrievedAt` is the actual retrieval time, and `recordCount` matches
the `events` array. The feed can legitimately contain zero events. Counts change;
do not use a screenshot's count as a fixed expected result.

If refresh fails, the helper reports an error and does not silently replace the
snapshot with fabricated data. You may use the prepared public snapshot with its
original timestamp and disclose its age. Any synthetic-only fallback must be labeled.

## Step 3 - build the page with Copilot

```text
Implement the approved plan in this static-site folder only.
Keep index.html as the entry point; add styles.css and app.js if needed.
Load the local JSON with fetch. Keep transformation/filter logic testable.
Search trims and ignores case; filters combine with AND.
Minimum magnitude is inclusive; unknown magnitudes are included only when
no minimum is selected. Use textContent, not innerHTML, for source fields.
Only create external event links for HTTPS earthquake.usgs.gov URLs;
synthetic records with null URLs must not get fabricated links.
Show safe visible errors on load/shape failure. Preserve data attribution.
Do not modify workflows, create resources or deploy.
```

Review each proposed edit. Keep the application folder free of account settings,
source reports, tokens and build caches: its contents are what you will publish.

## Step 4 - run locally

Ask Copilot:

```text
Check the approved static-server tool and port 5500. Propose starting only
starter-apps/public-data-site on 127.0.0.1, never the whole repo or a public bind.
After I approve, start it, verify HTTP serves index.html and the JSON, and return
the actual local URL. Tell me how to stop that specific server when finished.
Do not call a running placeholder page a completed explorer.
```

**Manual alternative** in a new terminal at repo root:

```powershell
python -m http.server 5500 --bind 127.0.0.1 --directory .\starter-apps\public-data-site
```

Open `http://127.0.0.1:5500`. Do not double-click the HTML as a `file:` URL;
the browser's fetch rules differ. Stop with Ctrl+C when finished.

**Check:** page loads the snapshot, source/time are visible, count matches JSON,
filters work, browser console has no unexpected errors, and no secret is requested.
Use **F12 > Console/Network** in the browser to inspect load errors. Keep the
server terminal open; use a different terminal for Git/test commands.

## Step 5 - test behavior and review generated code

Ask Copilot:

```text
Review the changed site against our plan. Identify actual defects with file
references, then propose focused tests using earthquakes.synthetic.json.
Do not claim tests ran. Check numeric/null handling, inclusive minimum, combined
filters, safe text/links, keyboard operation and missing-data errors.
If adding tests, prefer existing tools or a dependency-free harness; request
approval before new tooling. Keep all test-only data out of the default display.
```

Use the deterministic fixture for these checks, then restore the public snapshot:

```text
Show one reversible local change that loads earthquakes.synthetic.json instead
of the public snapshot for our acceptance checks. Do not overwrite either data
file. After I review it, apply it, help me run the checks below, then restore
only that temporary data-source change and prove the public snapshot is active.
Do not commit the temporary switch or claim manual browser checks you did not observe.
```

| Input on synthetic fixture | Expected |
|---|---|
| No filters | Four records, clearly labeled fictional |
| Place ` north ` | Two North Region records |
| Minimum magnitude 3.0 | Two records; null magnitude excluded |
| Place North + minimum 3.0 | TEST-003 only |
| Minimum 9.0 | Empty state, not a failed page |
| Missing/malformed JSON | Visible load error, not "zero earthquakes" |
| Place contains HTML-like text | Literal text, not executable markup |
| Keyboard-only interaction | Search, minimum, sort and clear all operable |

Record actual manual/automated evidence and limitations. Do not deploy the
fixture as genuine observations or display "live" on a snapshot site.

## Step 6 - save and review in GitHub

Follow [GitHub save/review](../github-save-review.md) using only the reviewed site
files and any approved tests. Open a PR; ask Copilot for review assistance if
available, then have a human inspect the diff. Merge into your approved deployment
branch only after agreeing that its contents may be public.

**Check:** your own team repo/branch contains `index.html` in the site directory.
The shared workshop source repository is not your deployment target.

## Step 7 - create the resource group and Azure Static Web App

### Recommended: ask Copilot to create it with Azure CLI

You stay in the editor; Copilot uses approved terminal/Azure tools, **not magic
permissions**. Open a new terminal at the repo root. Check `az version` and
`gh auth status` if using GitHub CLI. If Azure sign-in is missing, complete the
[interactive sign-in](https://learn.microsoft.com/en-us/cli/azure/authenticate-azure-cli-interactively)
yourself using the approved account. Never send a password, token or MFA code to Chat.

Have the coach supply/confirm these non-secret target details in your approved
session, not as hard-coded values in the shared workshop:

| Detail | Value to confirm |
|---|---|
| Azure subscription and new resource group | Confirm the funded subscription and a new unique group name/region within the permitted creation scope |
| Static Web App name, region and plan | Team-unique approved name/location/SKU; do not accept a guessed region/default cost |
| GitHub destination | Actual team repo HTTPS URL and merged deployment branch, usually `main` |
| Content folder | `starter-apps/public-data-site`; no API or build-output folder |
| Approval | Public site content, GitHub integration, workflow creation and possible immediate publication |

Paste this **planning** prompt:

```text
Help me create and publish this plain static site to Azure Static Web Apps.
Read this exercise and the real files under starter-apps/public-data-site.
Use the current Azure CLI staticwebapp create reference:
https://learn.microsoft.com/en-us/cli/azure/staticwebapp?view=azure-cli-latest
Inspect installed az help, the signed-in account and this repo's origin/base branch.
Use the confirmed subscription and propose a new resource group, app name,
region and plan with my repo. Ask for missing approvals; never invent existing IDs.
Using current az group help, propose creating the dedicated group first,
then the Static Web App inside it. Check for name collisions or partial work.
If it belongs to another team or has unexpected repo integration, stop.
For a new app, propose az staticwebapp create with this team's GitHub source
and deployment branch, app-location starter-apps/public-data-site,
empty API/output locations, and interactive --login-with-github.
Verify installed CLI flags/quoting. Do not request or embed a personal access token.
Explain the Azure CLI GitHub App authorization scope, resource/cost impact,
public exposure, and that creation can commit a workflow and start deployment.
Show both exact commands in order, cost/exposure and the verification plan.
Do not create the group, connect or deploy yet.
```

Review the command with a coach. The signed-in identity/subscription, team repo,
region, folder and cost/exposure must match. A generated command is not evidence
the app exists. After approving the **specific** proposed operations, send:

```text
I approve only the dedicated resource group, Static Web App creation and GitHub
integration we just reviewed, within the confirmed scope. Create the group first,
verify its actual ID/location, then create the reviewed app inside it once.
Pause for me to complete any browser GitHub authorization myself.
Do not broaden organization access, create unrelated resources or reveal tokens.
Verify the actual resource, linked repo/branch, returned hostname and workflow/run.
If the operation fails or times out, inspect actual state before any retry;
do not create a duplicate app or claim deployment succeeded.
```

The CLI can generate a deployment workflow and secret in the team repo, just
like the portal integration. Verify the actual result; do not print secret values.
If an earlier attempt created the group/app, inspect that exact state and resume
with approval instead of creating a duplicate. This is recovery, not a prerequisite.

### Manual alternative: portal walkthrough

Prefer clicking through? Use the
[official portal quickstart](https://learn.microsoft.com/en-us/azure/static-web-apps/get-started-portal?tabs=vanilla-javascript)
with the choices below **instead of** the CLI creation route. Do not create a
second app if the Copilot route already succeeded.

1. In Azure portal, choose **Create a resource > Static Web Apps > Create**.
2. Select the approved subscription and **Create new** resource group; enter
   the reviewed unique group name and new Static Web App name.
   Choose the organizer-approved plan; Free is suitable only when available and permitted.
3. Choose **GitHub** as source. Authenticate using your approved identity;
   approve integration access only within the agreed repository scope.
4. Select **your team repository** and the agreed deployment branch, usually `main`.
5. Select **Custom** build preset. Set **App location** to
   `starter-apps/public-data-site`; leave **API location** and **Output location**
   empty for this already-static site. These are repository/YAML paths, so use `/`.
6. Review resource, region, exposure, plan and repository details with a coach.
   Then select **Review + create > Create**.

Creation can commit a generated GitHub Actions workflow and start deployment.
This is the explicit point where you authorize that workflow and public exposure.
If policy blocks the integration, stop and ask the organizer; do not grant broad access.

## Step 8 - review and finish the generated workflow with Copilot

Use [save/review Step 6](../github-save-review.md#6-bring-a-merged-or-service-generated-workflow-back-into-the-editor)
to bring the generated `.github\workflows\azure-static-web-apps-*.yml` into your
editor on a new branch. Expand `.github > workflows` and open that file.
Do not overwrite a remote workflow with an older local copy.

```text
Explain this actual generated Static Web Apps workflow. Do not expose secrets.
Verify app_location points only to starter-apps/public-data-site, api_location
and output_location are empty, and no app build is required.
Propose skip_app_build: true for this plain static folder if not already set.
Preserve Azure-generated credential references; never paste their values.
Explain triggers and public preview environments. Identify permissions or
paths that could publish unrelated files. Check approved action versions/pinning.
Propose any needed edit on this review branch, including workflow_dispatch if
we need a manual trigger. No pull_request_target or privileged untrusted PR code.
Show the diff; do not commit, push, merge or dispatch until I approve that action.
```

For an explicit no-build configuration, review these action inputs:

```yaml
app_location: "starter-apps/public-data-site"
api_location: ""
output_location: ""
skip_app_build: true
```

Keep the generated deployment secret in GitHub's secret store. It is not a
browser API key. Do not add it to HTML/JavaScript or ask Copilot to reveal it.
See [build configuration](https://learn.microsoft.com/en-us/azure/static-web-apps/build-configuration).
If a no-build edit is needed, approve the local edit, inspect the diff, then use
[GitHub save/review](../github-save-review.md) to review/merge that workflow PR.
An initial run may need this correction; fix and rerun before claiming success.

## Step 9 - prove deployment and a second release

1. Ask Copilot to inspect the generated run with GitHub CLI/approved tools and
   return its commit, URL and individual job conclusions. Use
   [workflow run guidance](../github-save-review.md#7-run-and-inspect-an-approved-workflow)
   if a manual dispatch is needed. Resource creation alone is not deployment.
2. Ask Copilot to read this exact app's returned hostname using Azure CLI/approved
   tools and return its actual HTTPS URL. Open it yourself; do not guess a hostname.
3. Repeat source/timestamp, filter, empty-state and keyboard checks at that HTTPS URL.
4. Sync the merged base using save/review Step 6 and use a new branch, for example
   `team/site-update`. Ask Copilot for a small visible heading improvement, review
   it through a new PR, merge, and inspect the new run/URL for the updated heading.
5. Record site URL, commit, run link, data retrieval time and actual observations.

**Manual verification alternative:** open **GitHub > Actions > the specific
run** to inspect jobs, then **Azure > your Static Web App > Overview** for its
actual URL. Use the same browser checks and second release, not an extra deployment.

**Done:** a reviewed public-data site and repeatable GitHub-to-Azure update,
not merely generated HTML or an Azure resource with a placeholder page.

## Troubleshooting and cleanup

| Symptom | Action |
|---|---|
| Local fetch fails | Use the HTTP server and correct relative data path; inspect the actual browser/network error |
| Azure site shows placeholder/404 | Check deployment run and `app_location`; `index.html` must be at that location |
| CLI GitHub authorization blocked / repo not offered in portal | Organizer checks approved integration/organization access; do not loosen policies or paste a PAT |
| Workflow fails | Review the failing step with Copilot using sanitized logs; never paste deployment secrets |
| Live refresh unavailable | Use prepared public snapshot and disclose age; never silently relabel synthetic data |

After evidence is retained under the event policy, the authorized owner first
disables the deployment workflow, then deletes the specific training Static Web
App if no longer needed and removes its deployment secret/integration access.
Include the **new resource group** in the inventory; delete it only after verifying
it contains solely this exercise's disposable resources and separately approving
that exact deletion. Never delete a shared group or unrelated resources.
Ask Copilot to inventory only this exercise's group/app/workflow and propose exact cleanup
actions, costs and consequences first. Deletion or credential revocation needs
separate owner approval; generating a cleanup plan does not authorize running it.

---

[All exercises](../README.md) | [Day-of setup](../00-setup.md) | [Team workbook](../../templates/team-workbook.md) | [Workshop home](../../README.md)
