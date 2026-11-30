# Day-of setup: choose your environment and check access

**No advance attendee preparation is required.** Complete this check during the
opening session, after choosing an [exercise](../README.md#1-choose-one-exercise).
Use your approved work laptop or the provided lab. You do not need your own app,
dataset or files: the repo provides public/sample content and fictional fixtures;
the Foundry exercise directs you to a public official sample.

## Choose your environment

| Environment | Start here | If something is missing |
|---|---|---|
| Work laptop | Open your approved editor and GitHub/Copilot identity. Use the organizer's workshop link and team repo. | Ask a coach; install only through approved channels. Switch to the lab or pair if policy, tooling or access blocks progress. |
| Provided lab | Open the organizer's assigned lab session. Use the supplied tools and approved identity/repo/cloud instructions. | Ask the lab/access owner to fix the session or provide an approved alternative. No personal datasets or laptop files are required. |

Installed tools and permissions are separate dependencies in **both** environments.
The lab's offered paths determine which cloud resources and integrations are
provided. Do not assume a Copilot entitlement supplies Azure access, or that
your laptop account is automatically signed in inside the lab.

## Common access and tools

| Required for every path | Check in your selected environment |
|---|---|
| Organization-approved GitHub identity, repository access and Copilot entitlement | Open the exercise repo and get a Copilot explanation of a harmless sample method in the chosen editor |
| Approved editor, such as VS Code with the appropriate GitHub Copilot integration | Open the chosen starter and use Chat; agent mode is subject to policy |
| Git and an approved team workspace | `git --version`; use the assigned local workspace/clone, not the shared source repo |
| Approved team repo and contribution model | Confirm clone URL, writable branch, PR/reviewer and runner access |
| Network/local execution approval | GitHub/Copilot, approved sample/package sources and the chosen starter are reachable |

## Check only your selected path's prerequisites

| Path | Additional dependencies | Day-of success signal |
|---|---|---|
| [1 - Website](exercises/01-public-data-website.md) | PowerShell 7; Python 3 or approved static server; public-data reuse; Azure Static Web Apps scope/plan and GitHub integration/Actions | `pwsh --version`; `python --version` if used; supplied HTML/JSON present; coach confirms assigned Azure target and public-content approval |
| [2 - Foundry](exercises/02-foundry-agent-cicd.md) | Sample-compatible Python, Foundry Toolkit or azd/Foundry tooling; approved project/model; hosted-agent quota/network; tracing; CI OIDC identity/roles; budget | Selected sample and Python work; coach supplies exact approved project/model and confirms initial deployment + CI readiness |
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

Use the organizer's published clone/download link. No remote URL is assumed here.
A coach supplies the writable team repo/clone or confirms the assigned workspace.
Do not use the shared workshop source as your push target. Create the branch
named in your selected guide, for example for Exercise 4:

```powershell
git switch -c team/safe-search
```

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
