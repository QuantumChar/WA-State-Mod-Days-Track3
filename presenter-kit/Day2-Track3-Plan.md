[Workshop home](../README.md) / [Presenter kit](README.md) / **Run of show**

# Presenter run of show

> [!NOTE]
> **Audience:** developers, application owners, platform/security leads, and
> mission stakeholders.
>
> **Duration:** set by the organizer for the event.
>
> **Working promise:** one useful, evidenced improvement, not a production-ready rewrite.

Use this file as the facilitation flow. Choose and communicate local timing,
including setup, breaks, exercise work, demos and follow-up.

## Before opening the room

Complete the [organizer checklist](repeat-event.md) and
[event setup template](../events/event-setup.md). This is **organizer preparation,
not attendee homework**. Attendees choose their exercise and complete the
[day-of access check](../labs/00-setup.md) during the opening session.
Rehearse on an attendee-equivalent account/device,
not only an administrator's machine. Open the repo README, sample app, test output,
Copilot Chat, and [team workbook](../templates/team-workbook.md).
Have preapproved clean starters and recorded/screenshot demos available for the
paths being offered. Enable the offered lab paths and assign coaches before the
day; attendees choose on arrival. Include the documented approved tool installs
and resource creation during the event. Do not rely on personal datasets,
pre-provisioned participant resources or attendees holding tenant-admin roles.
Use the [exercise coaching matrix](exercise-coaching.md).
Demonstrate one Copilot prompt driving a reviewed local/CLI action, not only
copying code or navigating a portal. Keep manual Learn/UI routes as alternatives.
Share the public template URL. Demonstrate **Use this template > Create a new
repository** for paths 1-3; path 4 instead uses a separate public fork and its
own guide. Clone/open the chosen copy, guide and Chat. No repo, workspace or
cloud project/model/identity is pre-created. Verify each origin and keep
PRs/Actions in that copy.
Only GitHub credentials and Copilot licensing are assumed supplied; check tools
and cloud access rather than assuming them.
Do not include real tenant IDs, attendees, or credentials in projected windows.

For .NET paths, the starter is a modernized-for-training copy of an existing .NET 8 MVC
app, not a .NET Framework/Web Forms migration demonstration. Be explicit about
what it proves. Its unsupported runtime requires a training exception or a
rehearsed supported-runtime variant. Do not advertise a completed runtime upgrade.

Exercise 2's smaller prompt-agent core estimates **120 minutes + 40 minutes of buffer**.
It creates resources from scratch, uses offline
GitHub validation CI and Foundry Toolkit to create/test/save agent versions.
Automated deployment is optional stretch. Rehearse actual installs/provisioning
and allow a buffer. Do not confuse file CI with agent quality.

## Adaptable run of show

Set the duration of each phase for the audience and offered paths. Include
appropriate breaks and enough time for approved installs, resource creation,
coaching and demos; do not depend on a working lunch.

| Phase | Lead says or does | Participants do | Checkpoint / coaching action |
|---|---|---|---|
| Welcome | Show the chooser, laptop/lab options, supplied content and safety rules. | Choose one path/team and environment; start access checks. | No own data/code required; identify missing tools or access. |
| Demonstrate and set up | Show a short plan/code/review/check loop while coaches help with approved installs/access. | Create and clone the appropriate repo, open the guide and Chat, and confirm dependencies. | If blocked, get authorized help, use approved pairing or switch path; no assumed ready-made resources. |
| Plan and baseline | Open the [exercise chooser](../labs/README.md); coach the selected guide's plan and baseline. | Plan a website, agent, upgrade or local prototype with Copilot. | Verify the baseline/source/target and a small acceptance condition. |
| Build and validate | Coach incremental work, resource creation and checks; see the path matrix. | Follow the chosen guide and obtain a working increment or bounded partial result. | Review source, acceptance criteria and relevant checks; authorized owners handle scoped grants. |
| Review and release | Coach human review and approved deployment or CI where the path requires it. | Capture path-specific evidence, including actual runs or endpoints when applicable. | Do not label local-only work as cloud deployment; disclose gaps. |
| Adoption | Open [Lab 04](../labs/04-adopt.md) for migration, rollout, governance and cost decisions. | Complete the four decision cards in the workbook. | Name an owner and unresolved decision for each card; no production migration. |
| Showcase | Freeze new features; explain the demo format and feedback rubric. | Show user value, before/after behavior, evidence and next steps. | Use parallel review groups or a shorter format when group size requires it. |
| Close | Recognize learning; request owned follow-up commitments; explain retention and cleanup. | Name the next pilot owner and review date. | Do not claim workshop output is production-approved. |

## Opening talk track

> Today you choose one result: an Azure website, a Foundry agent version, a .NET
> upgrade, or an improvement to a local public-service prototype. Copilot helps us
> understand code, propose a plan, write tests, and implement a small improvement. People remain
> accountable for the decisions and the code. We use approved public data or
> fictional fixtures and approved tools. A compelling demo includes evidence, a limitation, and a next
> step, not just generated code.

> You were not expected to prepare anything in advance. Use your approved work
> laptop or the lab session we provide. Public/sample content and fictional test
> fixtures are included; your own application and data are not needed. Choose a
> path now, then a coach can help check its tools and access.
> For cloud paths, no project is waiting for you: your guide creates the resources
> with Copilot, your Azure login and authorized access assignments. The Foundry core
> uses Foundry Toolkit to create/test agent versions and file-validation CI, not
> a separate Azure deployment identity.

> We will use Copilot throughout, including reviewed terminal commands for
> GitHub and Azure. Manual walkthroughs are there if you prefer them. You still
> perform sign-in/MFA, review the result and approve each publishing step.

> We also connect the app change to the operating model: where code lives,
> how Copilot is enabled, who reviews changes, and how usage is governed.
> You do not need a production migration. The website and Foundry paths require
> Azure for their cloud outcomes; the upgrade and local prototype paths do not.

## Twenty-minute demonstration script

Use the first two minutes to show the four links and which prerequisites each
needs. Demonstrate one bounded Copilot loop using the app below or the rehearsed
website/Foundry sample; do not imply every team must first do the .NET exercise.
Path-specific talking points and recovery plans are in [exercise coaching](exercise-coaching.md).

| Minute | Show | Say / avoid |
|---|---|---|
| 0-3 | Exercise chooser, then a short before-state in the rehearsed starter. | "Choose one path. Here is the behavior/source we will build on." |
| 3-7 | `HomeController`, catalog, view, SQLite registration. Ask Copilot to trace the request with file references. | "Check its explanation against the files. A plausible answer is not evidence." |
| 7-10 | Ask for a plan to add title search + region selection, preserving applied state and anti-forgery. | Accept only a bounded plan. Do not ask for a whole replacement app. |
| 10-15 | Review one proposed test and run the existing baseline tests. If demonstrating an edit, use a separate presenter copy. | Explain assertions and expected results. Do not pre-solve every participant acceptance case. |
| 15-18 | Inspect the diff and show the quality checklist. | Explain one uncertainty or rejected suggestion; never fake a successful command. |
| 18-20 | Reopen all four exercise links and workbook. | "Follow your selected guide only. Your team owns the change and proof." |

Prepared prompt:

```text
Explain the GET / request from Program.cs through HomeController.Index,
SampleJobCatalog, AppDbContext and Views/Home/Index.cshtml.
Cite actual files and distinguish facts from assumptions. Do not edit.
Then propose the smallest plan for title search and exact region filtering,
preserving all existing applied-state behavior. No cloud services or new packages.
```

## Topic boundaries for presenters

Use the four exercise names consistently. Public-data HTML development and
Foundry agent delivery are intentional paths. Full data-platform analytics,
low-code builds or production migrations are outside these supplied exercises;
no need to exclude a website because its input is public data.

Present migration as a decision plus optional disposable rehearsal. GEI handles
supported repository migrations; it is not a blanket Boards/pipelines/secrets
mover. Current entitlement, identity, migration-source support, security feature
availability, and Copilot metering must be checked for the actual customer host.
No government-cloud parity, compliance, license, or savings guarantees.
See [sources](sources.md) and the [migration extension](../labs/optional-migration.md).

## Evidence-based feedback rubric

Score each area 0 (missing), 1 (partial), or 2 (demonstrated); maximum 10.
Use this for learning and feedback, not agency procurement or compliance ranking.

| Area | Evidence for 2 points |
|---|---|
| Mission value | Specific user pain and a measurable acceptance criterion demonstrated |
| Correctness | Relevant tests, edge cases, and preserved baseline behavior |
| Responsible Copilot use | One reviewed suggestion/assumption and human decision explained |
| Usability and safeguards | Keyboard/labels checked, approved public/fictional content, limitations disclosed |
| Repeatability and next steps | Reproduction commands, migration/adoption decisions, owned next action |

Recorded demos, accessible alternatives, and screenshots with test evidence
receive the same treatment as live demos. Do not reward token volume, fabricated
time savings, or unsupported "production-ready" claims.
