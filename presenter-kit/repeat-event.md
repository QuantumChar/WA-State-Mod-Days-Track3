# Repeat this workshop for another state or account

Keep the core labs and acceptance evidence consistent. Put event-specific
logistics in an `events` brief using the same fields as the
[event setup template](../events/event-setup.md). Do not put customer-sensitive
decisions in a public repo just because the folder is called presenter/instructor.
**Attendees do not complete advance preparation.** Everything below is an
organizer responsibility; choices and access confirmation happen at the event.
Preparation means verifying permissions/policy and rehearsing a blank start,
not supplying pre-created participant tools, repositories or cloud resources.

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
| Runtime | Training exception or supported variant approved; day-of SDK/runtime install route tested |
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

For Foundry, rehearse creating a **new** managed identity and least-privilege
binding for **each new owner/repo/environment** during Exercise 2 Step 7.
No deployment identity is handed out. Do not claim CI readiness before creation,
federation and role checks.
Website teams authorize their own copy's GitHub integration at the deployment step.
Never bulk-grant org access or reuse another attendee's deployment secrets.

The same three-action route applies in every environment. Reuse an existing
correct copy rather than making duplicates. Before a lab expires, have participants
push reviewed work and save safe evidence to approved persistent storage.

## Foundry preparation: who does what and when

For **Exercise 2**, preparation means arranging authorized account access, policy
decisions and a rehearsal. **Nothing is pre-created for participants**: no
workspace/repo, resource group, Foundry account/project/model, tracing, CI identity,
federation or workflow. The guide creates all of these during the event.
The presenter need not be an administrator. Name an authorized owner who can
perform restricted actions during the exercise; do not make attendees invent access.

### Before the event: verify permissions and rehearse, without populating attendee labs

| What must be ready | Responsible role | Evidence / handoff |
|---|---|---|
| Azure subscription and costs | Azure resource owner and event lead | Confirm funded subscription, permitted creation boundary, region/cloud, exposure/network, quota, budget and cleanup owner. Do not create a participant group/project/model. Budget alerts are not a hard cap. |
| Creation and role authority | Authorized Azure/RBAC owner | Confirm who can create a group, Foundry resources/model, monitoring and managed identity/federation, and who can grant scoped roles. Make that owner available during Steps 3/7. No blanket subscription Owner grant. |
| Azure login and networking | Access/network owner | Verify provided login/tenant/subscription eligibility and approved network path. Project/model/trace roles are assigned only after those resources are created during the exercise. Portal, CLI and azd sign-in are distinct. |
| Missing-tool installation | Lab/tooling owner | Rehearse official approved installs of VS Code/Copilot, Git, Python, Azure CLI and azd/Foundry extensions on a blank station. A license does not install software; include installation time. |
| CI identity creation policy | Identity/RBAC owner | Verify that a new user-assigned managed identity, exact repo/environment federation and project-scoped grants can be created during the exercise. No prepared shared identity or client secret. |
| GitHub policy and reviewers | GitHub/account owner and coach | Verify template-copy permission, Actions runners/budget, permitted action versions and reviewer access. Confirm the chosen GitHub plan supports required environment approval rules, especially for private copies; do not promise an unavailable protection. |
| Rehearsed delivery and timing | Foundry coach | In a separate disposable scope, rehearse tool installs, new resource creation, scaffold/provision/local testing/deploy/invoke and new OIDC CI. Record actual versions, elapsed time and evidence. Clean up rehearsal assets; never hand them to attendees as an assumed target. |

Use the [hosted-agent prerequisites](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent#prerequisites)
and [CI/CD permissions/configuration](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/set-up-cicd-hosted-agent)
for the selected deploy mode, rather than inventing role requirements.
The 160-minute block is not a guaranteed cold-start completion time. If rehearsal
shows full Foundry plus CI will exceed it, announce the checkpoint/continuation
plan before participants choose. Keep the six-hour agenda and all end-to-end
instructions; do not label source-only or first-deploy results as CI completion.

### During the event: create resources and access in dependency order

| Exercise stage | Attendee / Copilot action | Authorized owner / coach action |
|---|---|---|
| Shared setup / Step 1 | Create/clone own repo; install missing tools; sign in using the approved Azure login; confirm new names, scope and costs | Help with approved installs/sign-in and exact creation permissions; no credential sharing |
| Step 2 | Scaffold official sample choosing a **new** Foundry project | Review real sample/model declarations; no existing project handoff |
| Step 3 | Review/approve creation of group, account/project, model and tracing | Create/grant only actions attendee cannot perform; assign scoped user/group/agent roles after resources exist; verify actual outputs |
| Steps 4-6 | Customize, offline/local-model tests, review/save, deploy/invoke first agent | Verify first deployment and five semantic cases; this is before CI |
| Step 7 | Create GitHub environment, new CI identity/federation, verified variables | Authorize/perform restricted identity/role actions; bind only exact owner/repo/environment; no wildcard or shared identity |
| Step 8 | Review/merge workflow, approve run, verify redeploy and second release | Confirm enforced protections, actual commit/run/version and semantic evidence; no bypass of unavailable controls |
| Close | Save safe evidence and request scoped cleanup | Verify exact owned resources, separately approve cleanup/access removal and disable future deployment triggers |

Use the [exercise's creation/access check](../labs/exercises/02-foundry-agent-cicd.md#sign-in-to-azure-and-confirm-creation-permissions).
An Azure login authenticates the attendee; documented scoped assignments authorize
Foundry use. The new GitHub Actions OIDC identity is separate. Values are captured
from **this exercise's outputs**, not supplied as a pre-created configuration pack.
Do not post account-specific values or credentials in the public source.

GitHub credentials/Copilot alone cannot fund or authorize Azure creation.
If access or quota is unavailable, state the blocker and preserve offline/source
work or select another enabled path. Even local model testing needs the project
and model created in Step 3. Plan restricted-owner availability so grants do not
become an unbounded queue.

## Day of and afterward

Deliver the [canonical six-hour agenda](Day2-Track3-Plan.md). Keep a private
blocker log and adapt scope, not the data/permission boundary. Reserve the opening
35 minutes for choice, environment/access confirmation and the short demo; coaches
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
