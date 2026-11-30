# Mission-led app modernization with GitHub Copilot

**A one-day, six-hour hackathon for state and public-sector teams.**
Choose one Copilot-led exercise: publish a public-data website, build and release
a Foundry agent, upgrade a .NET app, or modernize a workflow with tests and CI.
Leave with one evidenced result and a practical adoption plan.

Originally prepared for **WA State Mod Days - Day 2, Track 3**. The core workshop
is state-neutral; local event decisions live in the [event brief](events/wa-state-mod-days.md).
This is a proposed workshop adaptation of published Microsoft/GitHub guidance,
not an official Microsoft certification, compliance checklist, or mandated hackathon standard.

| I am here to... | Start here |
|---|---|
| Participate and follow along | [Participant guide](labs/README.md) |
| Prepare my laptop | [Prework and readiness check](labs/00-prework.md) |
| Present this workshop | [Presenter run of show and talk track](presenter-kit/Day2-Track3-Plan.md) |
| Coach teams or handle blockers | [Instructor guide](instructor-kit/facilitation-guide.md) |
| Choose one of four exercises | [Exercise chooser](labs/README.md) |
| Run the copied .NET app | [Starter app](starter-apps/EcologyJobs/README.md) |
| Repeat the event for another account/state | [Repeat-event checklist](presenter-kit/repeat-event.md) |
| Understand the guidance behind this design | [Sources and scope](presenter-kit/sources.md) |

## What teams leave with

One working, reviewed application/agent result with before/after evidence and checks;
a short demo; and a team handoff covering migration or hybrid intent, Copilot
rollout, governance, cost controls, and an owned 30/60/90-day backlog.
Use the [team workbook](templates/team-workbook.md) throughout the day.

## Choose your customer path

| Exercise | What you accomplish with GitHub Copilot | Starting point / destination |
|---|---|---|
| [1. Public data to Azure website](labs/exercises/01-public-data-website.md) | Plan, generate and review accessible HTML/CSS/JS; publish and update through GitHub Actions | Included minimal site + real attributed USGS snapshot -> Azure Static Web Apps |
| [2. Foundry agent + GitHub CI/CD](labs/exercises/02-foundry-agent-cicd.md) | Customize a real hosted-agent sample, evaluate it, review a PR and automate a release | Official Python/Responses sample + included instruction/evaluation brief -> Microsoft Foundry |
| [3. .NET upgrade](labs/exercises/03-dotnet-upgrade.md) | Use **GitHub Copilot upgrade** for guided assessment, plan, changes and validation | Included legacy .NET 8 app + tests -> approved .NET 10 LTS target |
| [4. Safe app change + CI](labs/exercises/04-safe-change-ci.md) | Characterize behavior, add search/filters, review code and automate build/tests | Included MVC app + tests -> reviewed GitHub PR and CI result |

Each guide has prerequisites, numbered steps, copy/paste Copilot prompts,
expected checkpoints, completion evidence, troubleshooting and cleanup.
Choose **one**, not all four. Website/Foundry cloud outcomes require approved
Azure access; local .NET paths do not. No path requires production access.
The [chooser](labs/README.md) explains readiness and local-only fallbacks.
ADO migration remains an [optional extension](labs/optional-migration.md), not a
required cutover.

## The six-hour experience

| Elapsed | Activity |
|---|---|
| 0:00-0:35 | Mission framing, rules, and a short Copilot demo |
| 0:35-1:00 | Selected exercise: plan and establish baseline |
| 1:00-1:10 | Break |
| 1:10-2:00 | Selected exercise: scaffold/build and establish checks |
| 2:00-2:45 | Selected exercise: implement or upgrade |
| 2:45-3:30 | Lunch |
| 3:30-4:10 | Selected exercise: validate, review and release where approved |
| 4:10-4:20 | Break |
| 4:20-4:50 | Lab 04: migration, rollout, governance, and cost decisions |
| 4:50-5:10 | Package evidence and prepare demos |
| 5:10-5:50 | Team demos and feedback |
| 5:50-6:00 | Commit next steps and close |

## Safety and readiness

Use approved identities, repositories, Copilot access and either approved public
data or fictional fixtures for the selected path. Do not bring secrets, resident/applicant records,
restricted code, or production credentials. Generated output must be reviewed.
Follow the [public-sector guardrails](labs/00-prework.md#public-sector-rules-of-engagement).
AI is assisting software development; this workshop does not implement AI hiring
or resident-service decisions.

**Legacy-runtime notice:** the exercise preserves .NET 8 as an explicit upgrade
candidate; it is out of support as of November 2026. Local training only, subject
to organizer approval. See [starter limitations](starter-apps/EcologyJobs/README.md).

**Publication status:** private review repository. Use the participant and
presenter links above to review the customer experience in GitHub. Keep the repo
private until redistribution rights/license, approved training runtime, event
access and public-release review are resolved. No public website or GitHub Pages
deployment is enabled by this repository. The internal planning deck and
registrations are not bundled.
The four guides are authored; event-specific Azure/Foundry/OIDC deployment has
not been executed or certified by writing these instructions. Rehearse the chosen
cloud sample, account permissions and deployment paths before customer delivery.
