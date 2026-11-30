# Mission-led app modernization with GitHub Copilot

**A one-day, six-hour hackathon for state and public-sector teams.**
Choose one Copilot-led exercise: publish a public-data website, build and release
a Foundry agent, upgrade a .NET app, or modernize a workflow with tests and CI.
Leave with one evidenced result and a practical adoption plan.

**No advance preparation or customer data is required.** Choose an exercise when
you arrive, then use your approved work laptop or the organizer-provided lab
environment. Starters, public sample information and fictional test data are
provided; you do not need your own application, files or agency datasets.

## 1. Choose exercise

Choose by what you want to learn: (If using your own environment, check requirements)

| Exercise / best fit | What you build with Copilot | Provided starting point | Extra dependencies for this choice |
|---|---|---|---|
| [1. Public data to Azure website](labs/exercises/01-public-data-website.md) - approachable web/publishing path | Accessible HTML/CSS/JS site, reviewed PR and GitHub-to-Azure update | Minimal site, real attributed USGS snapshot and fictional test fixture | PowerShell 7; Python 3/static server; Azure CLI for the Copilot route; Static Web Apps scope/plan, GitHub integration and Actions |
| [2. Foundry agent + GitHub CI/CD](labs/exercises/02-foundry-agent-cicd.md) - advanced AI/DevOps path | Model-backed hosted agent, evaluated responses and GitHub-driven release | Public official sample route, supplied instructions and five harmless evaluation inputs | Sample-compatible Python; azd/Foundry extensions and Azure CLI; approved project/model, tracing, quota and preconfigured CI identity |
| [3. .NET upgrade](labs/exercises/03-dotnet-upgrade.md) - .NET upgrade path | Guided assessment, upgrade to .NET 10, preserved behavior and reviewed PR | Included MVC app, fictional jobs and tests | Approved .NET 8 training baseline + .NET 10 SDK/runtime; GitHub Copilot upgrade; package-feed access |
| [4. Safe app change + CI](labs/exercises/04-safe-change-ci.md) - C#/testing path | Search/filters, regression tests, human review and GitHub CI | Included MVC app, fictional jobs, tests and inactive CI example | Approved sample SDK/runtime; package-feed access; GitHub Actions runner permissions |

**Not sure?** Start with 1 for web development and publishing, or 4 for C# and
testing. No Azure access? Choose 3 or 4 if its sample runtime is approved.
For 2, ask a coach to confirm the lab's Foundry project/model and CI identity
are ready; creating tenant infrastructure is not an attendee setup task.

## 2. Open your environment and check shared dependencies

| Your environment | What to do when you arrive |
|---|---|
| **Your work laptop** | Use your approved GitHub/Copilot identity and editor. Check tools, network and permissions for your chosen exercise with a coach. Existing Copilot access does not automatically include GitHub repo write access, Azure or Foundry permissions. Use the lab if a dependency cannot be resolved through approved channels. |
| **Provided lab environment** | Open the organizer's lab link and assigned session. The lab supplies the tools for its offered exercises; use its approved identity/repo/cloud instructions. Your personal files and agency data will not be present or needed. Confirm access in the lab rather than assuming your laptop sign-in carries over. |

**Common to all exercises:** approved GitHub/Copilot access, an editor with the
appropriate Copilot integration, Git, an approved writable workspace/team repo,
and network access to GitHub/Copilot and the chosen sample/package sources.
GitHub Actions permissions are needed where the exercise runs CI or deploys.
Organizers may supply these through the lab; you do not need to bring your own
Azure subscription or dataset when an approved lab target is provided.

Follow **[day-of setup](labs/00-setup.md)** during the opening session: get your
team repo, clone/open it, start Copilot Chat and confirm access. Skip cloning
only if the lab already has your team's workspace open.
Check only your chosen exercise's dependencies, then open its numbered
guide above. Ask for help after ten minutes blocked; pair on an approved station
or use the lab rather than spend the day installing tools.

## 3. Follow your guide and show the result

Each exercise includes numbered steps, copy/paste Copilot prompts, checks and
release evidence. **Copilot is the primary guide for planning, code, tests,
GitHub delivery and approved cloud commands.** Manual editor/portal/Learn
walkthroughs remain clearly labeled alternatives. Use GitHub CLI (`gh`) or
approved connected tools for Copilot-driven PRs/runs; use browser alternatives
if those tools are unavailable. A prompt never replaces sign-in, permissions
or human approval.
Use the [participant guide](labs/README.md) for team roles and
the [team workbook](templates/team-workbook.md) for observed results and follow-up
decisions. Use supplied public/sample content, not your own data.
Cloud access blocked? A local-only result is useful learning, but not a completed
Azure/Foundry deployment. No path requires production access.

## The six-hour experience

| Elapsed | Activity |
|---|---|
| 0:00-0:35 | Choose an exercise, check laptop/lab access, safety rules and short Copilot demo |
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
Follow the [public-sector guardrails](labs/00-setup.md#public-sector-rules-of-engagement).
AI is assisting software development; this workshop does not implement AI hiring
or resident-service decisions.

**Legacy-runtime notice for exercises 3/4:** the starter preserves .NET 8 as an explicit upgrade
candidate; it is out of support as of November 2026. Local training only, subject
to organizer approval. See [starter limitations](starter-apps/EcologyJobs/README.md).

**Publication status:** private review repository. Use the participant and
presenter links above to review the customer experience in GitHub. Keep the repo
private until redistribution rights/license, approved training runtime, event
access and public-release review are resolved. No public website or GitHub Pages
deployment is enabled by this repository.
The four guides are authored; event-specific Azure/Foundry/OIDC deployment has
not been executed or certified by writing these instructions. Rehearse the chosen
cloud sample, account permissions and deployment paths before customer delivery.

## Presenter and coach resources

Attendees do not complete advance setup. Organizers prepare and rehearse the lab,
cloud resources and access so participants can choose and begin in the room.

| Resource | Purpose |
|---|---|
| [Presenter run of show](presenter-kit/Day2-Track3-Plan.md) | Six-hour agenda, talk track and demonstration |
| [Exercise coaching](presenter-kit/exercise-coaching.md) / [instructor guide](instructor-kit/facilitation-guide.md) | Path-specific checkpoints and safe recovery |
| [Repeat-event checklist](presenter-kit/repeat-event.md) / [event setup template](events/event-setup.md) | Organizer-only preparation and environment decisions |
| [Sources and scope](presenter-kit/sources.md) | Published guidance and limitations |

This is a proposed workshop adaptation of published Microsoft/GitHub guidance,
not an official certification, compliance checklist or mandated hackathon standard.
ADO migration is an [optional extension](labs/optional-migration.md), not a required cutover.
