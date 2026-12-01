# Mission-led app modernization with GitHub Copilot

**A one-day, six-hour hackathon for state and public-sector teams.**
Choose one Copilot-led exercise: publish a public-data website, create and version
a Foundry agent, upgrade a .NET app, or improve a public-service prototype.
Leave with one evidenced result and a practical adoption plan.

**No advance preparation or customer data is required.** Choose an exercise when
you arrive, then use your approved work laptop or the organizer-provided lab
environment. Starters, public sample information and fictional test data are
provided; you do not need your own application, files or agency datasets.

## 1. Choose exercise

Choose by what you want to learn; each guide lists its requirements.

| Exercise / best fit | What you build with Copilot | Provided starting point | Extra dependencies for this choice |
|---|---|---|---|
| [1. Public data to Azure website](labs/exercises/01-public-data-website.md) - approachable web/publishing path | Accessible HTML/CSS/JS site, reviewed PR and GitHub-to-Azure update | Minimal site, real attributed USGS snapshot and fictional test fixture | Install PowerShell 7, Python/static server and Azure CLI; authorized Azure subscription to create the group/site and GitHub integration/Actions |
| [2. Foundry agent + GitHub review/CI](labs/exercises/02-foundry-agent-cicd.md) - focused AI/DevOps path | Prompt agent, reviewed files, offline validation CI and an evaluated second version | Supplied instructions/five cases; Copilot helps author/review them, and Foundry Toolkit creates/tests versions | Python validator, Foundry Toolkit for VS Code/.NET runtime, Actions access and authorized Azure creation/model quota; no Azure CLI, SDK, custom hosting or CI deployment identity |
| [3. .NET upgrade](labs/exercises/03-dotnet-upgrade.md) - .NET upgrade path | Guided assessment, upgrade to .NET 10, preserved behavior and reviewed PR | Included MVC app, fictional jobs and tests | Approved .NET 8 training baseline + .NET 10 SDK/runtime; GitHub Copilot upgrade; package-feed access |
| [4. Washington public-service prototypes](https://github.com/QuantumChar/ai-hackathon-use-cases/blob/main/WA-STATE-LAB.md) - Copilot and local mock path | Improve one of seven training examples; test and open a PR | Separate fork of Sean Gayle's hackathon use cases, with Washington scenarios and source pointers | Your own GitHub fork; Python 3.11+ and approved package feed for six paths; .NET 9 exception for the .NET path; no Azure for core |

**Not sure?** Start with 1 for web development and publishing, or 4 for a
mock public-service prototype. No Azure access? Choose 4, or 3 if its sample runtime is approved.
For 2, use your Azure login and confirm permission to create resources and assign
access. **You create a new group, Foundry project and model deployment inside the
exercise**, with an authorized owner performing grants you cannot make.
Use Foundry Toolkit with your Azure login to create and save agent versions;
GitHub CI needs no Azure credentials.
The [Foundry preparation responsibilities](presenter-kit/repeat-event.md#foundry-preparation-who-does-what-and-when)
separate access/policy checks from day-of creation. No cloud resources are
pre-created. GitHub credentials/Copilot alone do not provide Azure permissions.

## 2. Start in three steps

Open the **[day-of quick start](labs/00-setup.md)**:

1. **Create your own copy.** On the [workshop source](https://github.com/QuantumChar/WA-State-Mod-Days-Track3),
   choose **Use this template > Create a new repository** under your approved account.
2. **Clone your copy and open your exercise and Copilot Chat.**
3. **Paste the readiness prompt, then begin your exercise.**

Copilot checks only your selected path; expandable installation instructions
cover missing tools. Coaches help with authorized setup/access.
Detailed clicks, dependencies and troubleshooting are expandable help, not
additional required steps. Everyone uses supplied samples, not personal files.
Exercise 4 uses a separate fork and its own setup instructions instead of the
workshop template. No pre-created repository, workspace, project or deployment identity is needed.
Each attendee works in their
own copy (called the **team repo** in the exercises); PRs and Actions stay there.
GitHub credentials/Copilot licensing do not imply an installed editor, Git,
runtime tools or Azure access. The quick start checks these rather than assuming them.

## 3. Follow your guide and show the result

Each exercise includes numbered steps, copy/paste Copilot prompts, checks and
release evidence. **Copilot is the primary guide for planning, code, tests,
GitHub delivery and approved cloud commands.** Manual editor/portal/Learn
walkthroughs remain clearly labeled alternatives. Use GitHub CLI (`gh`) or
approved connected tools for Copilot-driven PRs/runs; use browser alternatives
if those tools are unavailable. A prompt never replaces sign-in, permissions
or human approval.
New to Git or cloud terms? Use the [quick glossary](labs/00-setup.md#quick-glossary).
Use the [participant guide](labs/README.md) for team roles and
the [team workbook](templates/team-workbook.md) for observed results and follow-up
decisions. Use supplied public/sample content, not your own data.
Cloud access blocked? A local-only result is useful learning, but not a completed
Azure/Foundry deployment. No path requires production access.
The guides start from scratch, including missing tools and cloud resource
creation. The shorter Foundry core targets **120 minutes plus 40 minutes of buffer**
inside the exercise block. Automated Azure deployment is optional stretch;
the longer hosted-agent route is an advanced alternative, not a day-of requirement.
Cloud timing still depends on access/capacity; save the last proven checkpoint.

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

**Legacy-runtime notice for exercise 3:** the starter preserves .NET 8 as an explicit upgrade
candidate; it is out of support as of November 2026. Local training only, subject
to organizer approval. See [starter limitations](starter-apps/EcologyJobs/README.md).

**Publication status:** public workshop template. Creating a copy does not create
Azure resources, transfer credentials or enable a public website/GitHub Pages.
Preserve [publication and third-party notices](NOTICE.md); template availability
does not supply a repository-wide license or replace the owner's rights review.
The four guides are authored; event-specific Azure/Foundry/OIDC deployment has
not been executed or certified by writing these instructions. Rehearse the chosen
cloud sample, account permissions and deployment paths before customer delivery.

## Presenter and coach resources

Attendees do not complete advance setup. Organizers verify accounts, permissions,
policy and installation channels, and rehearse using separate disposable
resources. Attendees create their own lab resources during the selected exercise;
presenter preparation does not mean pre-provisioned participant projects.

| Resource | Purpose |
|---|---|
| [Presenter run of show](presenter-kit/Day2-Track3-Plan.md) | Six-hour agenda, talk track and demonstration |
| [Exercise coaching](presenter-kit/exercise-coaching.md) / [instructor guide](instructor-kit/facilitation-guide.md) | Path-specific checkpoints and safe recovery |
| [Repeat-event checklist](presenter-kit/repeat-event.md) / [event setup template](events/event-setup.md) | Organizer-only preparation and environment decisions |
| [Sources and scope](presenter-kit/sources.md) | Published guidance and limitations |

This is a proposed workshop adaptation of published Microsoft/GitHub guidance,
not an official certification, compliance checklist or mandated hackathon standard.
ADO migration is an [optional extension](labs/optional-migration.md), not a required cutover.
