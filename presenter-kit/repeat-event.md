# Repeat this workshop for another state or account

Keep the core labs and acceptance evidence consistent. Put event-specific
logistics in an `events` brief using the same fields as the
[event setup template](../events/event-setup.md). Do not put customer-sensitive
decisions in a public repo just because the folder is called presenter/instructor.
**Attendees do not complete advance preparation.** Everything below is an
organizer responsibility; choices and access confirmation happen at the event.

## Two weeks before: decide

- Name sponsor, mission owner, presenter, coaches, access owner and follow-up owner.
- Confirm audience size/skills, six-hour slot, accommodations, team formation,
  demo capacity and communication/support channel.
- Select which of the four exercises to offer and prepare enough lab capacity
  for day-of choices. Do not require attendees to supply code, data or a use case.
- Confirm GitHub owner/host, visibility, redistribution rights and license,
  participant template-copy permissions, visibility and attendee authorization.
- Approve the legacy-runtime exercise or prepare/rehearse a supported variant.
  Do not assume all agencies allow unsupported software in training.
- Verify Copilot entitlement, allowed models/features/tools, identity/SSO,
  acceptable data classes, usage controls and artifact retention.
- Prepare website/Foundry cloud scope, identity/model/integration/CI and costs for
  those paths; local .NET paths need no Azure subscription. No production access
  is required. Migration remains a separate optional extension.

## One week before: rehearse the environment and publish the start link

- Walk the workshop on an attendee-equivalent device/account and approved feeds.
- Publish one verified start URL and explain that no advance setup is needed.
  Point invitations to the chooser, not an attendee installation assignment.
  Do not distribute machine-local paths or personal planning links.
- Rehearse from a blank individual lab with only GitHub credentials and a Copilot
  license. Attendees create their copies during the event, not in advance.
  Inventory editors, Git, path runtimes/tooling and approved setup channels;
  do not assume installed tools or cloud access. Confirm offered paths are
  achievable in the available time, and prepare missing prerequisites as needed.
- Verify local Copilot file/terminal tools, GitHub CLI for PRs/variables/runs,
  Azure CLI for website creation and azd/Foundry extensions for the agent route.
  Complete native sign-in under the approved identity model; editor Chat sign-in
  alone is not proof CLI identities work.
- Rehearse the same day-of check on a typical restricted work laptop and the
  supplied lab; have lab/approved pairing capacity for missing laptop dependencies.
- For .NET remote labs, test the app and browser inside the assigned desktop.
  Do not depend on disabling loopback-only protection to support a remote preview.
- Confirm fictional fixtures and reviewed public snapshots stay clearly labeled,
  attribution is present and third-party notices remain intact.
- Freeze a reviewed starter version. Once the remote exists, use a named release
  or tag so teams and presenters can reproduce the same baseline; no tag is
  created by this iteration.
- Rehearse sign-in and session assignment with the access owner; capture blockers
  privately. Do not assign attendees a setup clinic or personal-data upload.
- Prepare an alternate demo and a recovery plan that does not require sharing
  passwords, disabling controls, or resetting participants' work.

## Two business days before: go / no-go

The delivery owner records each gate as ready, blocked, or approved fallback.
Resolve blockers before promising a hands-on experience.

| Gate | Required evidence |
|---|---|
| Publication | Owner, visibility, licensing/redistribution and data approval recorded |
| Access | Participant-equivalent template creation, clone and Copilot interaction work; approved private-repo Actions plan/limits checked |
| Runtime | Training exception or supported variant approved; SDK/runtime available |
| Exercises | Each offered path rehearsed end-to-end using its actual starter/versions |
| Cloud paths | Website publish/update and Foundry deploy/invoke/OIDC redeploy evidenced on attendee-equivalent access |
| Facilitation | Presenter rehearsal complete; coaches, timing and fallback confirmed |
| Adoption | Migration/governance/cost escalation owners and follow-up format agreed |
| Event | Date, actual start/end, room/channel and showcase format confirmed |

## Rehearse individual repository creation

Publish the [public workshop template](https://github.com/QuantumChar/WA-State-Mod-Days-Track3),
not a nonexistent assigned repo/workspace. Every attendee creates an independent
copy with **Use this template > Create a new repository** during the opening
session, then clones that copy. The [day-of guide](../labs/00-setup.md) has the clicks.
There is no attendee homework and no requirement to pre-create repositories.

Verify the approved account can create a private repo, use its permitted Actions
runners/budget and invite a peer/coach reviewer if needed. If policy requires public
copies, explicitly approve that visibility and restrict content to the supplied
public/fictional material. Public forks are an alternative, not the default:
rehearse their Actions opt-in and PR base/head selection **within the fork**.
Never use an upstream source PR as the exercise delivery destination.

Start with only the template's default branch. Template copies start a new Git
history; they do not inherit secrets, repository settings, Azure integrations or
OIDC federation. Check new copies have only the intended inactive workflow
examples before participants add CI. Do not copy caches, `.env`, `.azure`,
credentials or local databases. Preserve notices and complete owner rights review.

For Foundry, prepare an authorized identity and a rehearsed, least-privilege
process to bind **each new owner/repo/environment** to it after repo creation.
Do not claim the new copy is CI-ready before that binding and role check.
Website teams authorize their own copy's GitHub integration at the deployment step.
Never bulk-grant org access or reuse another attendee's deployment secrets.

The same three-action route applies in every environment. Reuse an existing
correct copy rather than making duplicates. Before a lab expires, have participants
push reviewed work and save safe evidence to approved persistent storage.

## Day of and afterward

Deliver the [canonical six-hour agenda](Day2-Track3-Plan.md). Keep a private
blocker log and adapt scope, not the data/permission boundary. Reserve the opening
35 minutes for choice, environment/access confirmation and the short demo; coaches
handle setup while the lead demonstrates. If blocked for ten minutes, use a ready
lab/approved paired station or help select another enabled path. End with owned
30/60/90-day decisions. Confirm local app processes are stopped, optional
resources cleaned up by their owners, and artifact/account lifecycle followed.

Measure teams with runnable baseline, completed slice/evidence, substantive human
review, and an owned follow-up. Use aggregate feedback about setup friction,
learning and confidence. Do not collect sensitive prompts or claim causal ROI
from one day's self-reported time estimates.

## Confirming the GitHub destination

This workshop has a public template repository. For each event, confirm the
approved GitHub host/accounts, attendee-copy visibility, permitted Actions plan
and sharing model; do not assume participants can push to the shared source.
If a new destination is needed, obtain owner approval,
review the file list and ignore rules, and push only approved content.
Do not bulk-stage internal decks, registrations, `.env` files, databases, reports,
or personal planning material. Confirm the result with an attendee-equivalent
account before sharing the link.
