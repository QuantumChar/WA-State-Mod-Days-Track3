# Repeat this workshop for another state or account

Keep the core labs and acceptance evidence consistent. Put event-specific
logistics in an `events` brief using the same fields as the
[WA example](../events/wa-state-mod-days.md). Do not put customer-sensitive
decisions in a public repo just because the folder is called presenter/instructor.

## Two weeks before: decide

- Name sponsor, mission owner, presenter, coaches, access owner and follow-up owner.
- Confirm audience size/skills, six-hour slot, accommodations, team formation,
  demo capacity and communication/support channel.
- Select which of the four exercises to offer and collect team choices; prepare
  ready starters/fallbacks for participants without code or a strong use case.
- Confirm GitHub owner/host, visibility, redistribution rights and license,
  contribution model (template/copy/fork/branch), and attendee authorization.
- Approve the legacy-runtime exercise or prepare/rehearse a supported variant.
  Do not assume all agencies allow unsupported software in training.
- Verify Copilot entitlement, allowed models/features/tools, identity/SSO,
  acceptable data classes, usage controls and artifact retention.
- Prepare website/Foundry cloud scope, identity/model/integration/CI and costs for
  those paths; local .NET paths need no Azure subscription. No production access
  is required. Migration remains a separate optional extension.

## One week before: rehearse and publish prework

- Walk the workshop on an attendee-equivalent device/account and approved feeds.
- Publish one verified start URL and prework link; do not distribute machine-local
  paths or personal SharePoint planning links as participant dependencies.
- Confirm fictional fixtures and reviewed public snapshots stay clearly labeled,
  attribution is present and third-party notices remain intact.
- Freeze a reviewed starter version. Once the remote exists, use a named release
  or tag so teams and presenters can reproduce the same baseline; no tag is
  created by this iteration.
- Run a setup clinic; capture unresolved access blockers in an approved private
  channel, not a public issue with tenant/account identifiers.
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

## Day of and afterward

Deliver the [canonical six-hour agenda](Day2-Track3-Plan.md). Keep a private
blocker log and adapt scope, not the data/permission boundary. End with owned
30/60/90-day decisions. Confirm local app processes are stopped, optional
resources cleaned up by their owners, and artifact/account lifecycle followed.

Measure teams with runnable baseline, completed slice/evidence, substantive human
review, and an owned follow-up. Use aggregate feedback about setup friction,
learning and confidence. Do not collect sensitive prompts or claim causal ROI
from one day's self-reported time estimates.

## Creating the GitHub remote

No remote owner or visibility has been selected in this repo. After the above
gates and owner approval, create the destination in the approved GitHub host,
review the file list and ignore rules, and push only approved content.
Do not bulk-stage internal decks, registrations, `.env` files, databases, reports,
or personal planning material. Confirm the result with an attendee-equivalent
account before sharing the link.
