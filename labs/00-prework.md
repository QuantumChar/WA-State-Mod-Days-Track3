# Lab 00: arrive ready

Complete this at least two business days before the workshop. Setup is prework,
not the first hour of the six-hour agenda.

## Common access and tools

| Required for every path | Proof of readiness |
|---|---|
| Organization-approved GitHub identity, repository access and Copilot entitlement | Open the exercise repo and get a Copilot explanation of a harmless sample method in the chosen editor |
| Approved editor, such as VS Code with the appropriate GitHub Copilot integration | Open the chosen starter and use Chat; agent mode is subject to policy |
| Git and an approved team workspace | `git --version`; create a local branch without changing the source repo |
| Approved team repo and contribution model | Confirm clone URL, writable branch, PR/reviewer and runner access |
| Network/local execution approval | Chosen starter and Copilot work on an attendee-equivalent device |

## Check only your selected path's prerequisites

| Path | Additional readiness | Success signal before arrival |
|---|---|---|
| 1 - Website | PowerShell 7; Python 3 or approved static server; approved public-data reuse; Azure Static Web Apps subscription/scope/plan; GitHub integration/Actions | Open supplied HTML and JSON; organizer has rehearsed deployment and public-content approval |
| 2 - Foundry | Approved Python/sample tooling; exact Foundry project/model; hosted-agent access/network/quota; tracing; CI OIDC identity and project roles; budget | Organizer has rehearsed initial deployment + remote invocation + GitHub redeployment for this sample/version |
| 3 - Upgrade | .NET 8 baseline/runtime approval; .NET 10 target SDK/runtime; GitHub Copilot upgrade entry point and approved feeds | Baseline tests pass; Upgrade responds in selected host |
| 4 - Safe change | Approved .NET baseline/supported variant; NuGet access; GitHub Actions runner permissions | Six fictional rows and baseline tests pass; no Azure access needed |

For paths 3/4, the inherited .NET 8 baseline is out of support. Organizers must approve isolated
legacy-runtime use or supply a rehearsed supported-runtime variant. Do not disable
endpoint protection or runtime policy. If approval is unavailable, pair on an
approved station or use the walkthrough; record that limitation.

Use the organizer's published clone/download link. No remote URL is assumed here.
From your approved clone, create a team branch, for example:

```powershell
git switch -c team/sample-search
```

Open the [selected exercise](README.md) and use only its starter/commands.
Website/Foundry teams do not need to run or install the legacy .NET app.
Use your approved credential manager, not a token in a URL, script, prompt, or slide.
Codespaces is not required: the local-only .NET app intentionally blocks remote
requests, and hosted development needs separate compatibility/cost approval.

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
