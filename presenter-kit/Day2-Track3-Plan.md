# Presenter run of show: Day 2, Track 3

**Audience:** developers, application owners, platform/security leads, and
mission stakeholders. **Duration:** 360 minutes including lunch and two breaks.
**Working promise:** one useful, evidenced improvement, not a production-ready rewrite.
Use this file as the canonical agenda; HTML entry pages link here rather than
maintaining a second schedule.

## Before opening the room

Complete the [organizer checklist](repeat-event.md) and
[prework](../labs/00-prework.md). Rehearse on an attendee-equivalent account/device,
not only an administrator's machine. Open the repo README, sample app, test output,
Copilot Chat, and [team workbook](../templates/team-workbook.md).
Have preapproved clean starters and recorded/screenshot demos available for the
paths being offered. Confirm attendee choices before the day so coaches and
cloud prerequisites match demand. Use the [exercise coaching matrix](exercise-coaching.md).
Do not include real tenant IDs, attendees, or credentials in projected windows.

For .NET paths, the starter is a modernized-for-training copy of an existing .NET 8 MVC
app, not a .NET Framework/Web Forms migration demonstration. Be explicit about
what it proves. Its unsupported runtime requires a training exception or a
rehearsed supported-runtime variant. Do not advertise a completed runtime upgrade.

## Six-hour run of show

| Elapsed / minutes | Lead says or does | Participants do | Checkpoint / coaching action |
|---|---|---|---|
| 0:00-0:15 / 15 | Welcome; frame mission, four selectable paths, safety rules and outcomes. | Choose one path/team and driver, reviewer, mission owner, storyteller. | Path and prerequisites confirmed; one bounded mission outcome. |
| 0:15-0:35 / 20 | Deliver a short plan/code/review/check demo; orient all four paths. | Follow shared screen; open selected guide/starter and workbook. | Move access blockers to a coach; pair or change path without bypassing policy. |
| 0:35-1:00 / 25 | Open the [exercise chooser](../labs/README.md); coach each guide's plan/baseline step. | Plan selected website/agent/upgrade/app-change outcome with Copilot. | Verified baseline/source/target; small acceptance condition. |
| 1:00-1:10 / 10 | Break. | Break. | Coaches triage without consuming the next lab. |
| 1:10-2:00 / 50 | Coach selected guide's scaffold/build/assessment and checks; see path matrix. | Build website, scaffold/customize agent, assess/plan upgrade, or characterize app behavior. | Source and proposed change understood; checks/evaluation criteria reviewed. |
| 2:00-2:45 / 45 | Coach incremental changes and explicit approval of cloud/release steps. | Continue selected guide; get a working increment or reviewed upgrade progress. | Happy path or bounded partial result before lunch; no surprise tenant administration. |
| 2:45-3:30 / 45 | Lunch. | Lunch. | Do not depend on working lunch to finish. |
| 3:30-4:10 / 40 | Coach validation, PR review and approved deployment/CI for the selected path. | Complete path evidence, including actual run/endpoint for cloud paths. | No local-only result mislabeled as cloud deployment; disclose gaps. |
| 4:10-4:20 / 10 | Break. | Break. | Decide whether any stretch work should stop. |
| 4:20-4:50 / 30 | Open [Lab 04](../labs/04-adopt.md); cover deck's migration, rollout, governance, and cost commitments. | Complete four decision cards in workbook. | Named owner and unresolved decision per card; no production migration. |
| 4:50-5:10 / 20 | Freeze new features. Explain demo format and rubric. | Prepare evidence, PR/diff, and 30/60/90-day next steps. | Demo rehearsed; secrets and personal data absent. |
| 5:10-5:50 / 40 | Facilitate six team slots: four-minute demo + two-minute feedback; four-minute buffer. | Present value, before/after behavior, evidence, and next step. | If more than six teams, use parallel review groups or a preannounced shorter format. |
| 5:50-6:00 / 10 | Recognize learning; ask for owned follow-up commitments; explain retention/cleanup. | Name the next pilot owner and review date. | No claim that workshop output is production-approved. |

## Opening talk track

> Today you choose one result: an Azure website, a Foundry agent release, a .NET
> upgrade, or a tested application change with CI. Copilot helps us understand code,
> propose a plan, write tests, and implement a small improvement. People remain
> accountable for the decisions and the code. We use approved public data or
> fictional fixtures and approved tools. A compelling demo includes evidence, a limitation, and a next
> step, not just generated code.

> Track 3 connects the app change to the operating model: where code lives,
> how Copilot is enabled, who reviews changes, and how usage is governed.
> You do not need a production migration. Azure deployment is part of the website
> and Foundry paths; the local .NET paths do not require Azure.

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

Keep all activities inside **event Track 3**; call internal choices Exercises
1-4, not event Tracks 1/2/3. Public-data HTML development and Foundry agent
delivery are intentional paths. A full data-platform analytics or low-code
project remains a different event track; no need to exclude a website because
its input is public data.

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
| Usability and safeguards | Keyboard/labels checked, synthetic data, limitations disclosed |
| Repeatability and next steps | Reproduction commands, migration/adoption decisions, owned next action |

Recorded demos, accessible alternatives, and screenshots with test evidence
receive the same treatment as live demos. Do not reward token volume, fabricated
time savings, or unsupported "production-ready" claims.
