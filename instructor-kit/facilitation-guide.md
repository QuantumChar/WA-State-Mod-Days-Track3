[Workshop home](../README.md) / [Presenter kit](../presenter-kit/README.md) / **Coach guide**

# Instructor and coach guide

> [!IMPORTANT]
> For facilitators; this folder is **not access-controlled**. Keep confidential
> planning, real account details, registrations and tokens out of the repo.

The [presenter plan](../presenter-kit/Day2-Track3-Plan.md) provides the flow and
talk tracks; organizers set event timing.

## Roles and preparation

Name a lead presenter, a logistics/access owner, coaches for the expected team
count, and a showcase timekeeper. One coach per two or three teams is a suggested
planning ratio, not a Microsoft requirement. Small events can combine roles.
Agree who handles platform/security questions that cannot be decided in the room.

Rehearse the full attendee journey from a blank session: for paths 1-3 create a
repository from the public template; for path 4 create a public fork of the
linked WA repository under the attendee's account. Clone/open that copy,
run its starter, get a Copilot response, complete checks and the specified
release outcome, and deliver the four-minute demo.
Have a separate presenter copy so demonstration edits do not pre-solve the team starter.
Confirm the unsupported .NET 8 training decision and approved installation route,
plus cloud creation/role authority and permitted scope before opening the room.
There is **no attendee advance preparation** or pre-created repo/workspace,
resource group, Foundry project/model, CI identity or workflow.
Blank labs provide GitHub credentials and a Copilot license; inventory tools and
approved setup channels separately. Organizers rehearse new resource creation in
separate disposable scopes; attendees create their own resources inside the guides.
Keep an authorized owner available for restricted role/identity actions.
The smaller Foundry core estimates 120 minutes plus 40 minutes of buffer.
It uses Foundry Toolkit for agent creation/testing/versioning,
offline file-validation CI and the attendee's Azure login. OIDC deployment/custom
hosting is optional, not a core blocker. Rehearse timing and label unfinished
outcomes honestly.
Attendees create their individual copy and choose an exercise on arrival.
Have the shared [day-of setup check](../labs/00-setup.md) open for both work
laptops and lab sessions. No customer datasets, files or source code are needed.
Use the [path-specific coaching matrix](../presenter-kit/exercise-coaching.md).
Lead with the guides' Copilot prompts, including approved CLI/connected-tool
steps for cloud creation and GitHub delivery. Manual editor/browser/Learn routes
are alternatives, not prerequisites before Copilot can help.
Rehearse the [three-step quick start](../labs/00-setup.md) with a first-time user.
Keep detailed cloning/tooling help expandable; do not present it as extra required
steps. Coaches handle individual blockers; everyone creates or reuses their own
copy, then clones/opens it. "Team repo" means that copy, even for an individual.
Reviewers can be neighboring attendees or coaches; private repo invitations
require normal approval, or use a permitted on-screen review.

## Coach the checkpoints

| Checkpoint | Evidence to ask for | If absent |
|---|---|---|
| Setup | Path selected; individual repo/Chat ready or missing-tool installation underway | Coach helps with approved installation/access or pairing/path change; no pre-created cloud targets |
| Plan | Selected path, verified baseline/source/target, one acceptance condition | Pair or select a path whose prerequisites are ready |
| Build | Working scaffold/assessment and reviewed checks for that path | Reduce to one behavior; coach expected results, not more scaffolding |
| Increment | First working increment | Drop stretch goals; preserve build and state |
| Review | Path-specific acceptance, PR/deployment/CI evidence and limitation | Stop new coding and package honest partial results |
| Adoption | Four adoption cards with owner roles | Use N/A where appropriate; do not invent customer architecture |
| Showcase | Rehearsed demo and permitted evidence | Use screenshots/recording and test log; no penalty for live-demo failure |

Ask "What behavior are you protecting?" before "What prompt did you use?"
Help the team verify source files and test expectations. Avoid taking over the
keyboard or treating longer agent runs as progress.

## Common pivots

| Situation | Safe facilitation response |
|---|---|
| No customer use case / floater | Join a team with a concrete reviewer or mission-owner role; choose an included starter path |
| Copilot/access failure after ten minutes | Route to access owner; use approved setup help/pairing or another enabled path; label walkthrough-only results |
| Copilot Chat works but a CLI action fails | Check that specific tool, signed-in identity and role; use the documented manual alternative without requesting tokens in Chat |
| Team wants a full rewrite | Name one user-visible outcome and defer everything else |
| Runtime upgrade becomes dependency troubleshooting | Stop at the agreed checkpoint; preserve baseline, capture blockers and upgrade plan; do not claim a completed upgrade |
| Team asks for real agency data | Use approved public source/snapshot for website or fictional fixtures elsewhere; sensitive agency data is out of scope |
| Request for compliance or government-cloud guarantees | Record the exact requirement; refer to agency/platform owner for validation |
| Team wants live migration/cloud resources | Require prior source/destination, permissions, budget and rollback approval; otherwise stay read-only |
| Strong developers finish early | Extend tests, usability, failure handling or handoff evidence before adding another service |

## What the .NET starter does and does not prove

The starter provides an MVC workflow and local SQLite persistence with fictional
data. It uses a reviewed file-backed catalog rather than a live scraper. It has
loopback-only access and anti-forgery on the write operation. The baseline tests
call controller/service code, not a browser or deployed HTTP pipeline.

It has no authentication, per-user state isolation, production schema migration
strategy, operational telemetry, cloud configuration, or supported-runtime baseline.
Never deploy it unchanged or claim a security/accessibility assessment from the
workshop checks. Those are follow-up design and validation activities.

## Close and follow through

Use the common [rubric](../presenter-kit/Day2-Track3-Plan.md#evidence-based-feedback-rubric).
Do not compare agencies on code volume, spend, or confidential readiness.
Capture consent before sharing any quotes, recordings or screenshots.

Within two business days, share only approved outputs and the named next-step
owners. Within 30 days, review pilot acceptance, access blockers, quality and cost
evidence. Retain/delete artifacts according to the agreed policy; remove only
training accounts/resources the organizer is authorized to manage.
