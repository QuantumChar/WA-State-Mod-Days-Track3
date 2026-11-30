# Exercise 1: public data to an Azure website

**Choose this for:** an approachable GitHub Copilot + web + Azure publishing experience.
**Build:** an accessible earthquake-data explorer from a documented public API.
**Finish:** reviewed code in your team GitHub repo, a successful deployment run,
and an HTTPS Azure Static Web Apps URL displaying the reviewed snapshot.
**Not:** a Fabric/data-platform lab, emergency service, or arbitrary web-scraping exercise.

Work in this path only; do not complete the .NET labs first. The six-hour event
provides 160 minutes of exercise time plus shared adoption/demo time. Allocate
25 minutes to plan/data review, 50 to build/test, and 85 to review/publish/verify.
Cloud creation and publication require the organizer's approval before execution.

## Before you begin

- Complete the [day-of setup check](../00-setup.md) during the opening session
  and obtain your team's writable repo. No advance preparation is required.
- Use VS Code + GitHub Copilot, Git, PowerShell 7, and Python 3 or an approved
  local static server. You do not need .NET for this path.
- Have an approved Azure subscription/resource scope, Static Web Apps availability,
  permitted plan, GitHub integration/Actions permissions, and a cleanup owner.
- Approve public access to the **site content** even if source code is private.
  Never publish internal repo folders, prompts, keys, or account configuration.
- Inspect [USGS feed documentation](https://earthquake.usgs.gov/earthquakes/feed/v1.0/geojson.php)
  and [reuse/credit guidance](https://www.usgs.gov/information-policies-and-instructions/copyrights-and-credits).
  Use the API, not scraped markup, logos, images, or copied website text.

**Work laptop or lab:** the dependencies above apply in either environment.
Use approved tools on your laptop or the lab's supplied tools/assigned Azure
target. A coach confirms repo integration and cloud permissions separately
from software availability. All source data and test fixtures are supplied;
you do not need files or datasets from your laptop.

**No Azure access?** Complete and review the local site, record "local only,"
and use the presenter's approved deployment walkthrough. Do not claim a hosted URL.

## Step 1 - open the starter and establish scope

From your approved clone's root:

```powershell
git switch -c team/public-data-site
```

Open `starter-apps\public-data-site`. It contains a minimal HTML page, a reviewed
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
field selection, validation and output path. Review before running:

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

From repo root:

```powershell
python -m http.server 5500 --bind 127.0.0.1 --directory .\starter-apps\public-data-site
```

Open `http://127.0.0.1:5500`. Do not double-click the HTML as a `file:` URL;
the browser's fetch rules differ. Stop with Ctrl+C when finished.

**Check:** page loads the snapshot, source/time are visible, count matches JSON,
filters work, browser console has no unexpected errors, and no secret is requested.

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

## Step 7 - create the Azure Static Web App

Use the [official portal quickstart](https://learn.microsoft.com/en-us/azure/static-web-apps/get-started-portal?tabs=vanilla-javascript)
with these workshop-specific choices:

1. In Azure portal, choose **Create a resource > Static Web Apps > Create**.
2. Select the approved subscription and dedicated training resource group/name.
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

## Step 8 - inspect the generated workflow with Copilot

Open the generated `.github\workflows\azure-static-web-apps-*.yml` in GitHub or
bring it into the editor through your normal Git sync process.
Do not overwrite a remote workflow with an older local copy.

```text
Explain this Azure-generated Static Web Apps workflow. Do not expose secrets.
Verify app_location points only to starter-apps/public-data-site, api_location
and output_location are empty, and no app build is required.
Propose skip_app_build: true for this plain static folder if not already set.
Preserve Azure-generated credential references; never paste their values.
Explain triggers and public preview environments. Identify permissions or
paths that could publish unrelated files. Do not execute or merge changes.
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

## Step 9 - prove deployment and a second release

1. In GitHub **Actions**, open the generated run and confirm the deployment job
   succeeded; resource creation alone is not website deployment.
2. In the Azure resource **Overview**, open the actual returned website URL.
   Do not guess its hostname.
3. Repeat source/timestamp, filter, empty-state and keyboard checks at that HTTPS URL.
4. Make a small visible heading improvement with Copilot, review it through a
   second PR, merge, and confirm the new run/URL show the updated heading.
5. Record site URL, commit, run link, data retrieval time and actual observations.

**Done:** a reviewed public-data site and repeatable GitHub-to-Azure update,
not merely generated HTML or an Azure resource with a placeholder page.

## Troubleshooting and cleanup

| Symptom | Action |
|---|---|
| Local fetch fails | Use the HTTP server and correct relative data path; inspect the actual browser/network error |
| Azure site shows placeholder/404 | Check deployment run and `app_location`; `index.html` must be at that location |
| Repo not offered in portal | Organizer checks approved integration/organization access; do not loosen policies |
| Workflow fails | Review the failing step with Copilot using sanitized logs; never paste deployment secrets |
| Live refresh unavailable | Use prepared public snapshot and disclose age; never silently relabel synthetic data |

After evidence is retained under the event policy, the authorized owner deletes
only the specific training Static Web App if no longer needed, disables its
deployment workflow and removes the now-unneeded deployment secret/integration
access. Do not delete a shared resource group or unrelated resources.
