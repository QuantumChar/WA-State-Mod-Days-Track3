# Day-of setup: choose your environment and check access

**No advance attendee preparation is required.** Complete this check during the
opening session, after choosing an [exercise](../README.md#1-choose-exercise).
Use your approved work laptop or the provided lab. You do not need your own app,
dataset or files: the repo provides public/sample content and fictional fixtures;
the Foundry exercise directs you to a public official sample.

Run the numbered steps below **once**, then follow only your selected exercise.
Commands in this repo use **Windows PowerShell** unless labeled otherwise.
Run each command separately and stop on an error; do not paste errors containing
credentials into Chat. Other operating systems can use the editor cloning route
and ask Copilot to translate filesystem commands for the approved environment.

## 1. Choose your environment

| Environment | Start here | If something is missing |
|---|---|---|
| Work laptop | Open your approved editor and GitHub/Copilot identity. Use the organizer's workshop link and team repo. | Ask a coach; install only through approved channels. Switch to the lab or pair if policy, tooling or access blocks progress. |
| Provided lab | Open the organizer's assigned lab session. Use the supplied tools and approved identity/repo/cloud instructions. | Ask the lab/access owner to fix the session or provide an approved alternative. No personal datasets or laptop files are required. |

Installed tools and permissions are separate dependencies in **both** environments.
The lab's offered paths determine which cloud resources and integrations are
provided. Do not assume a Copilot entitlement supplies Azure access, or that
your laptop account is automatically signed in inside the lab.

## 2. Get the correct team repository

1. Ask the organizer for **your team's populated, writable repository URL** and
   approved base branch, usually `main`. It must contain this workshop's files,
   not be an empty new repository. The shared workshop source is for reading,
   not everyone's push/deployment target.
2. Open that URL in a browser and sign in with the approved GitHub identity.
   Accept any assigned invitation/SSO authorization through the normal browser flow.
3. Check the owner/repository with your coach. You should see `README.md`, `labs`,
   `starter-apps` and `templates`. If the repo is missing, empty, read-only or
   shows 404, ask the access owner; do not create a public fork as a workaround.
4. Select **Code > Local > HTTPS**, then the copy button beside the clone URL.
   Copy the URL, not a deployment token or the browser address of a single file.
5. In a lab with an already-open clone, **do not clone again**. Ask which folder
   is your team's workspace and continue at Step 4.

Creating/copying the team's repository is an organizer setup responsibility;
attendees should not need to configure an organization or repository permissions.

## 3. Clone the team repository

**Recommended editor route:**

1. Open desktop **Visual Studio Code** on your laptop or inside the assigned lab.
   A GitHub browser tab is not the local editor or terminal.
2. Open **View > Command Palette** (`Ctrl+Shift+P` on Windows).
3. Search for and select **Git: Clone**.
4. Paste the approved HTTPS clone URL from Step 2 and press Enter.
5. Choose an approved local parent folder where you can write. Do not select
   another Git repository or an existing folder with someone's work.
6. Complete GitHub browser sign-in if requested. Never put a token in the URL.
7. When cloning finishes, select **Open** or **Open in New Window**.
   Review the workspace-trust prompt yourself under your organization's policy.
8. The Explorer should show `README.md`, `labs` and `starter-apps` at the top
   level. If Git is missing or cloning fails, ask a coach or use the ready lab.

**Terminal alternative** if you prefer commands: open PowerShell in an approved
parent folder. The `workshop-team` destination below must not already exist.
Run each line separately; stop if cloning fails:

```powershell
$teamRepoUrl = Read-Host "Paste the approved team HTTPS clone URL"
git clone "$teamRepoUrl" workshop-team
Set-Location .\workshop-team
code .
```

If `code` is unavailable, use **File > Open Folder** in VS Code and select the
new `workshop-team` folder. Do not download a ZIP for a GitHub/CI exercise:
a ZIP does not supply Git history, remotes or a ready contribution workflow.
Manual reference: [GitHub cloning instructions](https://docs.github.com/en/repositories/creating-and-managing-repositories/cloning-a-repository).

## 4. Open the terminal and GitHub Copilot

1. In VS Code, choose **Terminal > New Terminal**. Use **PowerShell** from the
   terminal profile menu for the Windows examples.
2. Check that you opened the whole team repo, not just a starter subfolder:

   ```powershell
   git rev-parse --show-toplevel
   git remote -v
   git status --short
   ```

3. Compare the returned root/remote with Step 2. The `origin` URL must identify
   the approved writable team repo. If the lab has existing changes, have a
   coach identify them; never reset or delete them.
4. Open **File > Open File**, select this repo's `README.md`, and open its
   Markdown preview if desired. All later "from repo root" commands mean the
   folder returned by `git rev-parse --show-toplevel`.
5. Open **Chat** using the Copilot/Chat icon or search **Chat** in the Command
   Palette. Sign in to **GitHub Copilot** with the approved entitled account if
   prompted. Editor and Git sign-in can be separate.
6. In Chat, choose the approved GitHub Copilot agent with local file/terminal
   tools (often labeled **Agent**) when permitted. Do not choose an unrelated
   cloud coding-agent handoff. Exercise 3 switches to **Upgrade** when directed.
7. Open your chosen exercise file in the editor. Attach it through Chat's
   **Add Context/Add Files** control, or name its exact relative path in the
   prompt. Attach the relevant starter files when the exercise asks.
8. Review proposed edits in Source Control and every terminal/tool permission
   request. Never enable blanket approvals just to make a prompt finish.

If local tool use is unavailable, Copilot can propose the same edits/commands
for you to review and run manually. Prompts do not grant Azure permissions,
install missing tools or bypass policy. Browser sign-in, MFA, human review and
deployment approvals remain human actions.
Reference: [VS Code AI/Chat setup and concepts](https://code.visualstudio.com/docs/agents/overview).

## 5. Send your first Copilot prompt

Open `templates > team-workbook.md` in Explorer and use **File > Save As** to
copy it to your approved evidence location. Keep notes outside the website's
publish folder and do not stage private notes with source. Tell Copilot only
the permitted workbook path when you want help recording results.

Replace the bracketed exercise path with the guide you chose:

```text
I am attending this workshop with no advance setup.
Read README.md, labs/00-setup.md and [my chosen labs/exercises/...md file].
Confirm the workspace root, current branch and origin remote without changing them.
Read only the starter relevant to my exercise and explain what is already supplied.
Check required tools using version/help commands; report missing access separately
from missing software. Do not install, edit, commit, push or create cloud resources.
Tell me exactly which file to open and which numbered step comes next.
Ask for any missing approved target details; never invent repo URLs or Azure IDs.
```

Check that Copilot names your chosen exercise and **actual** files. If Chat cannot
read the folder, reopen the repo or attach the files; do not proceed on guesses.
Create the exercise branch only when its Step 1 tells you to, not twice.

Throughout the guides, paste one prompt at a time. Review its plan/diff first.
For a step that permits local changes, a useful follow-up is:

```text
Proceed with only the reviewed local edits and checks for this step.
Show actual command results and stop on failure. No installs, GitHub writes,
cloud resources, permission changes or deployment without separate approval.
```

## 6. Check shared tools and your exercise dependencies

| Shared dependency or Copilot-route tool | Check in your selected environment |
|---|---|
| Organization-approved GitHub identity, repository access and Copilot entitlement | Open the exercise repo and get a Copilot explanation of a harmless sample method in the chosen editor |
| Approved editor, such as VS Code with the appropriate GitHub Copilot integration | Open the chosen starter and use Chat; agent mode is subject to policy |
| Git and an approved team workspace | `git --version`; use the assigned local workspace/clone, not the shared source repo |
| Approved team repo and contribution model | Confirm clone URL, writable branch, PR/reviewer and runner access |
| Network/local execution approval | GitHub/Copilot, approved sample/package sources and the chosen starter are reachable |
| GitHub CLI (`gh`) for Copilot-driven PRs/runs | `gh --version` and `gh auth status`; use the manual GitHub alternatives if unavailable |

Only the selected exercise's additional tools are needed:

| Path | Additional dependencies | Day-of success signal |
|---|---|---|
| [1 - Website](exercises/01-public-data-website.md) | PowerShell 7; Python 3 or approved static server; **Azure CLI (`az`)** for the Copilot-led create route; public-data reuse; Static Web Apps scope/plan and GitHub integration/Actions | `pwsh --version`; `python --version` if used; `az version`; supplied HTML/JSON present; coach confirms Azure target and public-content approval |
| [2 - Foundry](exercises/02-foundry-agent-cicd.md) | Sample-compatible Python, **azd + Foundry extensions** and approved Azure CLI for the Copilot route; optional Foundry Toolkit for the manual route; project/model, quota/network, tracing, CI OIDC identity/roles and budget | Selected sample/tooling work; coach supplies exact approved project/model and confirms initial deployment + CI readiness |
| [3 - Upgrade](exercises/03-dotnet-upgrade.md) | Approved .NET 8 baseline + .NET 10 SDK/runtime; GitHub Copilot upgrade integration; approved package feeds | `dotnet --list-sdks` and `dotnet --list-runtimes`; Upgrade entry responds; baseline checks in the exercise |
| [4 - Safe change](exercises/04-safe-change-ci.md) | Approved .NET SDK/runtime for supplied or rehearsed supported variant; NuGet; GitHub Actions runner access | SDK/runtime present; six fictional rows and baseline tests pass in the exercise; no Azure access needed |

You do not need to supply a personal Azure subscription if an approved lab target
is assigned. Without an assigned target, website/Foundry publication requires an
approved subscription/project and permissions; a coach must confirm these before
deployment. Organizers prepare identities/resources, not attendees on arrival.

For paths 3/4, the inherited .NET 8 baseline is out of support. Organizers must approve isolated
legacy-runtime use or supply a rehearsed supported-runtime variant. Do not disable
endpoint protection or runtime policy. If approval is unavailable, pair on an
approved station or use the walkthrough; record that limitation.

For CLI-based actions, the identity checks are separate: `gh auth status` checks
GitHub CLI, Azure CLI account checks verify `az`, and Foundry's `azd` has its own
authentication context. If one is not signed in, **you** complete its approved
interactive browser login; Copilot should stop and tell you which login is
missing, never ask for your password, token or MFA code in Chat.
See [GitHub CLI login](https://cli.github.com/manual/gh_auth_login),
[Azure CLI sign-in](https://learn.microsoft.com/en-us/cli/azure/authenticate-azure-cli-interactively)
and [azd authentication](https://learn.microsoft.com/en-us/azure/developer/azure-developer-cli/reference#azd-auth).
A coach handles unavailable tools through approved channels or supplies the lab.

Open the [selected exercise](README.md) and use only its starter/commands.
Website/Foundry teams do not need to run or install the legacy .NET app.
Use your approved credential manager, not a token in a URL, script, prompt, or slide.
Codespaces is not required: the local-only .NET app intentionally blocks remote
requests, and hosted development needs separate compatibility/cost approval.
For .NET in a supplied remote lab, run/view the app inside the assigned desktop
session; organizers must verify its loopback/browser flow. Do not expose the
app publicly or disable its local-only guard to make port forwarding work.

If blocked for ten minutes, use a ready lab/approved paired station or choose
another enabled exercise with the coach. Keep local-only/walkthrough outcomes
clearly labeled; no one needs to bypass policy to take part.

## Public-sector rules of engagement

- Use the included fictional fixtures or the selected exercise's approved public
  source/snapshot. Publicly accessible data is not automatically
  approved for redistribution, AI prompts, or combination with other data.
- Do not use resident records, PII, PHI, criminal justice information, tax data,
  applicant history, credentials, or restricted code. "De-identified" is not a
  substitute for agency approval.
- Confirm which GitHub host, Copilot service, models, extensions, and data handling
  are authorized. Government cloud status does not establish feature parity,
  residency, or suitability for a particular data classification.
- Use individually attributable approved accounts. Do not share generic logins.
  If training accounts are offered, organizers must confirm allowed provisioning,
  licensing, attribution, lifecycle, and usage limits.
- Review agent tool permissions and every proposed command. No production writes,
  tenant-wide policy changes, broad tokens or unapproved uploads. Website/Foundry
  deployment/exposure requires the exercise's specific approval and resource boundary.
- Treat retrieved pages, source comments, and generated instructions as untrusted.
  Reject instructions to reveal secrets, bypass controls, or widen access.
- Use human review for code and tests. Do not represent generated output as a
  compliance finding, security certification, or automated employment decision.
- Agree where artifacts, prompts, screenshots, and recordings may be stored,
  who may see them, and when they are retained/deleted. Agency policy and records
  obligations govern; facilitators do not override them.
- Ask for required accommodations in the organizer's approved channel. Use labels,
  keyboard navigation, readable text, and non-color-only status in demos.

## Cloud and extension readiness

Website/Foundry cloud deployment is part of paths 1/2, not required for local
paths 3/4. It needs approved subscription/cloud, scope, exposure, budget,
identity/network plan and cleanup owner. Migration extensions need a disposable
supported source/destination and least-privilege access. Selecting an exercise
is not blanket permission to create resources or change policies.

## Troubleshooting

| Symptom | Safe next action |
|---|---|
| Copilot unavailable | Confirm approved identity/entitlement with organizer; pair or use walkthrough. Never switch to a personal tenant to bypass policy. |
| NuGet restore fails | Save the actual error; check approved feed/proxy access with a coach. Do not disable TLS, auditing, or source policy. |
| Runtime missing/blocked | Use approved software channel or prepared station; do not auto-install or force unsupported roll-forward. |
| Port in use | Choose another available loopback port; do not stop another user's process. |
| Empty/broken catalog | Confirm `Data\sample-jobs.json` exists and run from web project directory. Missing/malformed fixtures should fail explicitly, not call a live site. |
| SQLite stale demo state | Stop your app and reset only its generated demo database as described in the starter README. |
| No write/push permission | Work in an approved local branch; share a permitted diff/evidence packet. Do not publish a public fork as a workaround. |
