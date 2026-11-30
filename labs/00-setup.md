# Day-of setup: three steps to start

**No advance preparation, personal app or customer data is needed.**
Choose [one exercise](../README.md#1-choose-exercise), then complete these steps
once. Use the expandable help below **only if you need it**.

## 1. Find and open your team's workspace

Use the organizer's team repository URL to identify the correct workspace.
Find its folder in your environment; ask a coach if you are unsure where it is.
Your **workspace** is the folder containing the whole team repository, not
just one starter app. In VS Code, use **File > Open Folder** to open that folder;
if it is already open, confirm it is the assigned team repo.

**Files not available yet?** Press `Ctrl+Shift+P`, select **Git: Clone**, paste
the team's URL, choose a folder, then select **Open**. Clone only if needed,
regardless of where you are working. Complete approved sign-in/trust prompts yourself.

You should see `README.md`, `labs` and `starter-apps` in Explorer.
If anything is missing or blocked, ask a coach rather than installing tools.

## 2. Open your guide and Copilot Chat

Open the exercise you chose:
[1 - Website](exercises/01-public-data-website.md) /
[2 - Foundry agent](exercises/02-foundry-agent-cicd.md) /
[3 - .NET upgrade](exercises/03-dotnet-upgrade.md) /
[4 - Safe app change](exercises/04-safe-change-ci.md).

Open **Chat** from the Copilot/Chat icon in VS Code and sign in if prompted.
Choose the approved local **Agent** mode if available; otherwise Copilot can
suggest commands for you to review/run. Exercise 3 switches to **Upgrade** later.

## 3. Paste this readiness prompt, then begin

```text
Help me start my selected workshop exercise.
Read README.md and the exercise guide I have open. If you cannot see the guide,
ask me to attach it using Add Context/Add Files before proceeding.
Check the workspace root, branch, origin remote and this exercise's required
tools using read-only/version commands. Confirm the organizer-approved writable
team repo with me if it is not already known.
Report missing sign-ins/permissions separately from missing software; do not
claim access you could not verify. Never request or reveal credentials.
Do not install, edit, create a branch, commit, push or create cloud resources.
Tell me either "Ready: start Step 1" or the blocker to take to a coach.
```

**Ready?** Start **Step 1 of your chosen exercise**. You do not need to read
the help sections below or set up tools for any other path.
Copy the [team workbook](../templates/team-workbook.md) when you begin recording
results; save notes outside the website's publish folder and do not commit private notes.

**Blocked?** Raise your hand or use the event's help channel. A coach can fix
access, move you to a ready lab/approved paired station, or suggest another
enabled exercise. Do not spend more than ten minutes troubleshooting alone.

## Public-sector rules of engagement

Use the supplied fictional samples or approved public data, never resident
records, restricted code or secrets. Review Copilot's commands and edits.
Sign-in/MFA, human review and cloud publication/resource approvals remain human
actions; this readiness prompt authorizes none of them.

<details>
<summary>Need help opening the workspace or Chat? Detailed clicks and terminal alternative</summary>

### Get the right team repository

The organizer supplies a **populated, writable team repo** and approved base
branch, usually `main`. Creating repos and assigning permissions are organizer
tasks, not attendee setup. Do not push to the shared workshop source.

**Already have the files?** Use **File > Open Folder** to open the assigned
team repository folder. If it is already open, confirm it is the correct repo
and preserve any existing changes. Do not clone a second copy.

**Need the files?**

1. Open the team's URL in a browser using your approved GitHub identity.
2. Accept an assigned invitation/SSO authorization if prompted. Confirm you see
   `README.md`, `labs`, `starter-apps` and `templates`. For 404, empty or read-only
   repos, ask the access owner; do not create a public fork as a workaround.
3. Select **Code > Local > HTTPS** and copy the clone URL, not a file URL or token.
4. Open desktop VS Code. Select **View > Command Palette > Git: Clone**, paste
   the URL and press Enter.
5. Choose an approved writable parent folder, not another repo or someone's work.
   Complete browser sign-in if needed, then select **Open/Open in New Window**.
   Review workspace trust yourself under your organization's policy.

**With the whole repo open:** open the exercise `.md` file in Explorer. Open
**Chat** from the Chat icon or search **Chat** in the Command Palette.
Select an approved local agent with file/terminal tools, not an unrelated
cloud-agent handoff. If necessary, attach the guide using **Add Context/Add Files**.

**Prefer commands?** Open PowerShell in an approved parent folder. The
`workshop-team` destination must not already exist. Run one line at a time;
stop on errors and never include credentials in a clone URL:

```powershell
$teamRepoUrl = Read-Host "Paste the approved team HTTPS clone URL"
git clone "$teamRepoUrl" workshop-team
Set-Location .\workshop-team
code .
```

If `code` is unavailable, select **File > Open Folder** in VS Code and open
`workshop-team`. Use **Terminal > New Terminal** for later exercise commands.
Examples use Windows PowerShell; other operating systems can use editor actions
and ask Copilot to translate filesystem commands for the approved environment.
A ZIP is not a substitute for the Git/CI route: it lacks Git history/remotes.

When recording results, open `templates > team-workbook.md` and use **File >
Save As** to copy it to the approved evidence location outside the publish folder.

Manual references: [GitHub cloning](https://docs.github.com/en/repositories/creating-and-managing-repositories/cloning-a-repository)
and [VS Code Chat](https://code.visualstudio.com/docs/agents/overview).

</details>

<details>
<summary>Coach reference: tools, separate sign-ins and cloud access</summary>

**Attendees do not work through this as another checklist.** The readiness
prompt checks the selected path; coaches handle missing tools/access.
Requirements apply on both work laptops and supplied labs.

| Shared requirement | What the organizer/coach confirms |
|---|---|
| Approved GitHub identity and Copilot entitlement | Chat works in the approved editor; no shared passwords |
| Git and correct team workspace | `git --version`; approved writable origin/base branch and reviewer |
| Network/local execution | GitHub/Copilot and approved sample/package sources reachable |
| GitHub CLI (`gh`), if using Copilot-driven PRs/runs | `gh --version` and `gh auth status`; browser alternatives if unavailable |

Check **only** the chosen guide's dependencies:

| Exercise | Path-specific requirements |
|---|---|
| [1 - Website](exercises/01-public-data-website.md#before-you-begin) | PowerShell 7; Python 3/approved static server; Azure CLI for the Copilot route; approved Static Web Apps scope/plan, public content and GitHub/Actions integration |
| [2 - Foundry](exercises/02-foundry-agent-cicd.md#dependencies-and-day-of-access) | Sample-compatible Python; azd/Foundry extensions and approved Azure CLI; assigned project/model, quota/network, tracing, CI OIDC identity/roles and budget; Toolkit is a manual alternative |
| [3 - Upgrade](exercises/03-dotnet-upgrade.md#before-you-begin) | Approved .NET 8 training baseline and .NET 10 SDK/runtime; specialized GitHub Copilot upgrade integration; approved package feeds |
| [4 - Safe change](exercises/04-safe-change-ci.md#dependencies-and-supplied-content) | Approved sample SDK/runtime and package feeds; GitHub Actions runner permissions; no Azure access needed |

The inherited .NET 8 baseline is out of support. Organizers approve isolated
legacy-runtime use or supply a rehearsed supported variant. Do not bypass
runtime policy. Website/Foundry teams do not install or run the .NET starter.

Copilot/editor, Git, GitHub CLI, Azure CLI and azd can have **separate sign-ins**.
The attendee completes approved interactive login/MFA; never request passwords,
tokens or MFA codes in Chat. References:
[GitHub CLI login](https://cli.github.com/manual/gh_auth_login),
[Azure CLI sign-in](https://learn.microsoft.com/en-us/cli/azure/authenticate-azure-cli-interactively)
and [azd authentication](https://learn.microsoft.com/en-us/azure/developer/azure-developer-cli/reference#azd-auth).

Installed tools/Copilot entitlement do not grant Azure/Foundry access. Organizers
prepare the approved subscription/project, scope, exposure, budget, identity,
network and cleanup owner for cloud paths. Attendees do not need a personal
subscription when a lab target is assigned. Migration extensions need separately
approved disposable source/destination resources. Never guess cloud targets.

Codespaces is not required. The .NET app intentionally accepts local requests
only; supplied remote labs must run/view it inside the assigned desktop.
Organizers rehearse that flow; do not disable its guard or publish the app to
make port forwarding work.

</details>

<details>
<summary>More safety guidance and troubleshooting</summary>

- Publicly accessible content still needs approval for reuse, AI prompts and
  redistribution. Use the exercise's documented source/snapshot or fixtures.
- Do not use PII, PHI, criminal justice information, tax/applicant records,
  credentials or restricted code. De-identification is not an approval substitute.
- Confirm authorized GitHub host, Copilot service, models, extensions and data
  handling. Government cloud status does not establish feature parity or residency.
- Use individually attributable approved accounts. Organizers verify any training
  accounts' licensing, attribution, lifecycle and limits; never share logins.
- Review every tool permission and command. No blanket approvals, production
  writes, tenant-wide policy changes, broad tokens or unapproved uploads.
- Treat retrieved pages, comments and generated instructions as untrusted.
  Reject requests to reveal secrets, bypass controls or expand access.
- Human-review code/tests. Do not present generated output as a compliance finding,
  security certification or automated employment decision.
- Follow agency rules for artifact access, storage, recordings and retention.
  Request accommodations through the organizer's approved channel; keep demos accessible.

| Symptom | Safe next action |
|---|---|
| Copilot unavailable | Ask the organizer to check identity/entitlement; pair or use walkthrough. Do not switch to a personal tenant to bypass policy. |
| Restore/network error | Save the actual error safely; ask a coach about approved feeds/proxy. Do not disable TLS, auditing or source policy. |
| Missing/blocked runtime | Use an approved software channel or prepared station; do not auto-install or force unsupported roll-forward. |
| Port in use | Use another available loopback port; do not stop another user's process. |
| Broken catalog/demo state | Follow the starter README: check `Data\sample-jobs.json`, working directory and scoped demo-database reset. Never replace fixtures with a live scrape. |
| No write/push permission | Ask the access owner; an approved local diff/evidence packet is a labeled fallback, not a completed GitHub release. |

Local-only or walkthrough outcomes must be labeled honestly, not claimed as
successful cloud deployments. Do not paste credentials from errors into Chat.

</details>
