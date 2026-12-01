[Workshop home](../README.md) / [Presenter kit](README.md) / **Exercise coaching**

# Presenter quick reference: four selectable customer paths

Use the [adaptable presenter flow](Day2-Track3-Plan.md) and
[customer chooser](../labs/README.md). Each team completes **one** exercise, not
four rotations. Organizers set the schedule and reserve time for exercise work,
adoption decisions and demos.
Attendees arrive without advance preparation or personal data/code. Organizers
rehearse approved tool installation and new cloud-resource creation; the opening
includes exercise choice, work-laptop/lab access checks and the short demo.
Use [day-of setup](../labs/00-setup.md).
Blank individual labs supply GitHub credentials and a Copilot license, not a
pre-created repo/workspace or cloud assets. The guide creates all resources.
Verify tools and creation/role authority separately. The smaller Foundry core
targets 120 minutes plus 40 minutes of buffer, with Foundry Toolkit agent
creation/testing/versioning and credential-free validation CI. Deployment
automation is stretch, not a condition of core completion. Rehearse actual
cold-start timing.

## Teach the Copilot-first pattern

Demonstrate the [three-step quick start](../labs/00-setup.md) for paths 1-3:
create an individual repo with **Use this template**, clone/open that copy with
the chosen guide and Chat, paste the readiness prompt. Path 4 instead creates an
individual public fork of the linked WA repository. Explain that later
"team repo" references mean their own copy. Keep PRs and workflows in that copy.
Do not read the expandable reference sections aloud or turn them into another checklist;
coaches use them for individual blockers. Rehearse this with one beginner from a
blank session, including new-repo permissions, tools and private Actions usage.

Demonstrate **prompt -> review plan/command -> approve scoped action -> observe
real result**. Copilot drives the supported CLI/connected tools; manual/Learn
paths remain alternatives for preference or missing tool access, not extra
required steps. Sign-in/MFA, GitHub review and resource permissions remain human
boundaries. Never interpret a planning prompt as deployment authorization.

## What to say and check

| Path | Explain up front | During the exercise | At showcase |
|---|---|---|---|
| [1 - Website](../labs/exercises/01-public-data-website.md) | Copilot builds the app; USGS is a documented public API; publishing a private repo's static content can still make the website public | Reviewed snapshot/source, accessible page and working filters; deployment integration ready | Actual Azure URL + GitHub run/commit + second-release proof |
| [2 - Foundry](../labs/exercises/02-foundry-agent-cicd.md) | Ordinary prompt agent, not custom hosted code/harness; Foundry Toolkit creates/tests versions; CI checks files only | New project/model, reviewed instructions/cases and validation PR/run | Real agent, five observed cases and reviewed second version; no OIDC required |
| [3 - Upgrade](../labs/exercises/03-dotnet-upgrade.md) | Current name is **GitHub Copilot upgrade**; host may label entry **Upgrade** or **Modernize** | Baseline, real tool assessment/plan and bounded execution underway | Both app/tests on approved .NET 10 target + preserved workflow + upgrade PR |
| [4 - WA public-service prototypes](https://github.com/QuantumChar/ai-hackathon-use-cases/blob/main/WA-STATE-LAB.md) | Seven Washington-focused training paths use local mocks, not a live model or Foundry; labeled historical material retains New York examples | Personal fork, chosen baseline mock and reviewed improvement plan | Improved mock, actual tests and human-reviewed PR; no live Foundry claim |

## Rehearse what you will actually offer

Website: refresh/review the snapshot; confirm attribution and stale/empty/error
behavior; rehearse the primary Copilot/Azure CLI create route, interactive GitHub
authorization, **new resource-group/site creation**, generated workflow sync,
no-build settings and actual release.
Check the manual portal fallback too, without creating duplicate resources.
Do not use a screenshot's earthquake count as a fixed expected result.

Foundry: rehearse the **Foundry Toolkit for VS Code** installation (including its
.NET runtime requirement), new group/project/model creation, scoped access,
offline validation CI, agent creation, Playground tests and a saved second
version. Do not add SDK scripts, a hosted app, azd, Inspector, RAG, tools,
tracing or Azure CI identity to the core. Green CI validates file structure, not
model quality. Require the five observed cases and verify the selected version
in the Toolkit. Use the 40-minute buffer for genuine blockers, not extra features.
The inputs are not a prebuilt agent or pre-created project.
The [Foundry preparation responsibility matrix](repeat-event.md#foundry-preparation-who-does-what-and-when)
names the Azure, identity, GitHub and tooling owners, evidence due before the
event, and the day-of core creation steps versus optional identity automation.
"Preparation" means checking permission/policy and rehearsing a separate disposable
scope, not pre-creating participant projects or requiring tenant administration
by every attendee. Authorized owners make grants the attendee cannot make.

Upgrade: verify the current host entry point and tool installation using the
official install guide. Rehearse upgrading the two-project sample without
silently swapping to a generic agent or a manual framework-string edit.

WA prototypes: rehearse personal fork creation, package installation and the
chosen local mock/tests. Six paths use Python; the .NET path uses .NET 10.
Use an approved alternate path if
installation, runtime, or public-fork policy blocks the exercise.

## Differentiation and safe recovery

- Website source refresh blocked: use the prepared public snapshot and disclose
  age. Synthetic-only data is a fallback, not completion of the public-data objective.
- Website/Foundry Azure blocked: complete local evidence or switch to a ready
  local path early. Never describe a generated page/config as a successful deployment.
- Foundry liveness succeeds but quality fails: block the release claim and show
  the failing evaluation. Non-empty output proves neither safety nor usefulness.
- Upgrade blocked: preserve actual assessment/change evidence and disclose the
  failure; do not change targets or delete tests to obtain a success screenshot.
- CI blocked: local test evidence is useful but not proof a hosted workflow ran.

For larger groups, assign coaches by path and publish path-specific help channels.
Do not create everyone's resources during the common plenary. Coaches support
each participant's reviewed creation steps inside the selected exercise, with
authorized owners available for scoped grants. No projects/models or identities
are pre-event lab assets.

## Content readiness vs deployment readiness

This repo supplies authored guides, copied .NET source/tests, a public-data
snapshot/helper, Foundry instruction/evaluation inputs, and an inactive CI example.
It does not contain a customer-specific cloud environment, OIDC configuration,
or a record of successful Azure/Foundry deployment for your event.
Record that rehearsal evidence before calling a cloud path customer-ready.
