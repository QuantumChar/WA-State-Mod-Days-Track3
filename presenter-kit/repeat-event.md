[Workshop home](../README.md) / [Presenter kit](README.md) / **Repeat the workshop**

# Repeat this workshop for another state or account

Keep the core labs and acceptance evidence consistent. Put event-specific
logistics in an `events` brief using the same fields as the
[event setup template](../events/event-setup.md).

> [!IMPORTANT]
> Do not put customer-sensitive decisions in a public repo just because the
> folder is called presenter/instructor.

**Attendees do not complete advance preparation.** Everything below is an
organizer responsibility; choices and access confirmation happen at the event.
Preparation means verifying permissions/policy and rehearsing a blank start,
not supplying pre-created participant tools, repositories or cloud resources.

## Two weeks before: decide

- Name sponsor, mission owner, presenter, coaches, access owner and follow-up owner.
- Confirm audience size/skills, event schedule, accommodations, team formation,
  demo capacity and communication/support channel.
- Select which of the four exercises to offer and prepare enough lab capacity
  for day-of choices. Do not require attendees to supply code, data or a use case.
- Confirm GitHub owner/host, visibility, redistribution rights and license,
  participant template-copy permissions, visibility and attendee authorization.
- Approve the legacy-runtime exercise or prepare/rehearse a supported variant.
  Do not assume all agencies allow unsupported software in training.
- Verify Copilot entitlement, allowed models/features/tools, identity/SSO,
  acceptable data classes, usage controls and artifact retention.
- Confirm website/Foundry creation permissions, allowed models/regions, quota,
  integration/CI policy and costs; attendees create resources during the guides.
  Local .NET paths need no Azure subscription. No production access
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
  achievable in the available time, including approved tool installation and
  resource creation. Do not repair timing by pre-provisioning participant projects.
- Verify local Copilot file/terminal tools, GitHub CLI for PRs/runs, Python for
  the Foundry validator, and Foundry Toolkit for VS Code plus its .NET runtime.
  Azure CLI is needed only for the website path; azd is not needed for the core.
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
| Runtime | Training exception or supported variant approved; day-of SDK/runtime and Foundry Toolkit install routes tested |
| Exercises | Each offered path rehearsed end-to-end using its actual starter/versions |
| Cloud paths | Website publish/update and Foundry Toolkit agent creation, Playground tests, versioning and offline GitHub CI rehearsed on attendee-equivalent access; OIDC only if offering deployment stretch |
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

For Foundry, core CI validates files offline and needs no Azure identity.
Foundry Toolkit uses the attendee's approved Azure login to create and save
agent versions. Only if offering optional deployment automation, rehearse
creating a **new** managed identity and exact owner/repo/environment federation
with scoped roles; no shared identity is supplied.
Website teams authorize their own copy's GitHub integration at the deployment step.
Never bulk-grant org access or reuse another attendee's deployment secrets.

The same three-action route applies in every environment. Reuse an existing
correct copy rather than making duplicates. Before a lab expires, have participants
push reviewed work and save safe evidence to approved persistent storage.

## Foundry preparation: who does what and when

**Exercise 2 now has a smaller core:** one Foundry prompt agent created, tested
and versioned in Foundry Toolkit for VS Code; Copilot helps author/review
instructions, evaluation cases and a file validator; GitHub Actions validates
those files without Azure credentials. Estimate 120 guided minutes plus 40 minutes
of buffer; adapt the event schedule after rehearsal. Custom hosted code, SDK
scripts, tracing, azd/Inspector and Azure deployment automation are not required.

**Nothing is pre-created for participants.** They create their repo/workspace,
group, Foundry resource/project/model, grants and validation workflow.
There is **no CI Azure identity in the core**. The presenter coordinates access;
an authorized owner performs restricted creation/grant actions during the guide.

### Before the event: verify permissions and rehearse, without populating attendee labs

| What must be ready | Responsible role | Evidence / handoff |
|---|---|---|
| Azure subscription and costs | Azure resource owner and event lead | Confirm funded subscription, permitted creation boundary, region/cloud, exposure/network, quota, budget and cleanup owner. Do not create a participant group/project/model. Budget alerts are not a hard cap. |
| Creation and role authority | Authorized Azure/RBAC owner | Confirm group/resource/project/model creation and scoped role grants. Be available during Step 2. No blanket subscription Owner grant or participant tenant administration. |
| Azure login and networking | Access/network owner | Verify provided login/tenant/subscription and network path. Grant scoped project/model access after creation. |
| Missing-tool installation | Lab/tooling owner | Rehearse approved VS Code/Copilot, Git, Python validator and Microsoft Foundry Toolkit installs, including its .NET runtime. No Azure CLI for this exercise, azd or Inspector is required. |
| GitHub policy and reviewers | GitHub/account owner and coach | Verify template-copy permission, Actions minutes/runners, approved actions and peer/coach review. Core workflow has contents:read only, no Azure credentials, model calls or deployment. |
| Rehearsed delivery and timing | Foundry coach | In a separate disposable scope, rehearse resource creation, Toolkit access, five Playground cases, offline CI and saving/testing a second version. Capture actual timings and results; this is not a guarantee of cloud availability. |
| Optional automation only | Identity/RBAC and GitHub owners | If explicitly offering stretch, verify new OIDC identity/federation, project-scoped agent permissions and supported environment protections. Do not make this a core readiness gate. |

Use Microsoft's [Foundry resource quickstart](https://learn.microsoft.com/en-us/azure/foundry/tutorials/quickstart-create-foundry-resources),
[Toolkit installation guide](https://learn.microsoft.com/en-us/azure/foundry/how-to/develop/install-foundry-toolkit-visual-studio-code)
and [prompt-agent Agent Builder guide](https://learn.microsoft.com/en-us/azure/foundry/how-to/develop/create-prompt-agent-visual-studio-code)
for current creation, access and versioning requirements. Rehearsal assets are
separate and disposable; do not hand them to attendees as existing targets.
Protect time for the planned outcomes; stop adding scope if the buffer is being consumed.
Rehearse that **Save to Foundry** creates a saved agent version, not a published
application with a stable endpoint. Verify the selected version in the Toolkit
before recording each set of test results. Tracing is not part of the core.

### During the event: create resources and access in dependency order

| Exercise stage | Attendee / Copilot action | Authorized owner / coach action |
|---|---|---|
| Shared setup / Step 1 | Create/clone own repo; install missing tools; sign in using the approved Azure identity; confirm new names, scope and costs | Help with approved installs/sign-in and exact creation permissions; no credential sharing |
| Step 2 | Create a new resource group/project/model deployment using Foundry; confirm model access | Perform restricted grants/creation; verify actual outputs and access |
| Step 3 | Use Copilot to review instructions/cases and create a standard-library validator; no cloud calls | Keep scope to one model/instructions; confirm validator checks files only |
| Step 4 | Create validation workflow, PR, human review and merge | Confirm green run and no Azure login, secrets, id-token or deployment in CI |
| Step 5 | Use Foundry Toolkit to create version 1, test five cases, improve files through a reviewed PR, save version 2 and retest | Verify real responses and selected versions; green file validation alone is not agent quality |
| Optional stretch | Add separately approved OIDC deployment job, or choose the longer hosted-agent alternative | Requires extra time and scoped identity/protections; not a core completion requirement |
| Close | Save safe evidence and request scoped cleanup | Verify exact owned resources, separately approve cleanup/access removal and disable future deployment triggers |

Use the [exercise's creation/access check](../labs/exercises/02-foundry-agent-cicd.md#dependencies-and-day-of-access).
An Azure login authenticates the attendee; documented scoped assignments authorize
Foundry use. Creating/saving an agent version in Toolkit is separate from GitHub
validation CI and does not publish an application endpoint.
Values are captured from **this exercise's outputs**, not a pre-created pack.
Do not post account-specific values or credentials in the public source.

GitHub credentials/Copilot alone cannot fund or authorize Azure creation.
If access or quota is unavailable, state the blocker and preserve offline/source
work or select another enabled path. Remote model testing needs the project
and model created in Step 2. Plan restricted-owner availability so grants do not
become an unbounded queue.

## Day of and afterward

Adapt the [presenter flow](Day2-Track3-Plan.md) to the event schedule. Keep a private
blocker log and adapt scope, not the data/permission boundary. Reserve the opening
session for choice, environment/access confirmation and the short demo; coaches
handle approved installations/access while the lead demonstrates. If blocked
for ten minutes, use approved pairing or help select another enabled path;
do not assume a replacement blank lab already has resources. End with owned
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
