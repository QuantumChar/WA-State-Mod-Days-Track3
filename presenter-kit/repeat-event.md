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
  contribution model (template/copy/fork/branch), and attendee authorization.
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
- Provision the lab's editors, Copilot integration, Git, path runtimes/tooling,
  team repo workflow and assigned cloud targets for all offered exercises.
  Check identity/entitlement/network access, not only installed software.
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
| Access | Participant-equivalent clone/download + Copilot interaction works |
| Runtime | Training exception or supported variant approved; SDK/runtime available |
| Exercises | Each offered path rehearsed end-to-end using its actual starter/versions |
| Cloud paths | Website publish/update and Foundry deploy/invoke/OIDC redeploy evidenced on attendee-equivalent access |
| Facilitation | Presenter rehearsal complete; coaches, timing and fallback confirmed |
| Adoption | Migration/governance/cost escalation owners and follow-up format agreed |
| Event | Date, actual start/end, room/channel and showcase format confirmed |

## Prepare populated team repositories

Do this as the organizer, not attendee homework. A blank repo URL is not enough:
each team needs the workshop files, an approved base branch, writable access and
the permitted Actions/integration model. Prepare lab sessions with the correct
team repo already cloned, its root open in the editor and `README.md` visible
where practical. Rehearse attendee sign-in without sharing credentials.
Publish the HTTPS URL for work-laptop participants.

Copilot can help prepare copies with approved GitHub CLI/tools:

```text
Plan one populated private repository per approved workshop team.
Confirm the exact workshop source, destination owner/names, visibility and
authorized identities; never guess them or change the shared source repo.
Propose cloning the reviewed source into a new unused staging folder,
retaining its source remote as read-only, and creating/pushing each separately
approved private destination with gh repo create --source and a distinct origin.
Preserve licenses/history; do not copy credentials, local caches or cloud state.
If source workflows could deploy on the initial push, stop for a reviewed safe
copy plan before pushing. Show commands and wait for approval for each repo.
Then verify actual content/default branch, access, Actions policy and clone URL.
Return the team URLs; do not make repos public or create cloud resources.
```

Authorize sharing/invitations separately using the organization's normal process.
Test a returned URL using attendee-equivalent access. Confirm the precloned lab's
`origin` is that team repo, not the shared source. The customer's
[day-of guide](../labs/00-setup.md) then needs only three actions. Detailed
cloning/tooling help remains expandable for those who need it, not a plenary checklist.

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

This workshop has a private review repository. For each new event, confirm its
approved GitHub host/owner, sharing model, visibility and writable team targets;
do not assume participants can push to the shared workshop source.
If a new destination is needed, obtain owner approval,
review the file list and ignore rules, and push only approved content.
Do not bulk-stage internal decks, registrations, `.env` files, databases, reports,
or personal planning material. Confirm the result with an attendee-equivalent
account before sharing the link.
