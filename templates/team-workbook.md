[Workshop home](../README.md) / [Participant guide](../labs/README.md) / **Team workbook**

# Team handoff workbook

> [!IMPORTANT]
> Copy to your approved team workspace. Replace bracketed fields; do not enter
> confidential agency information in a shared/public workshop repository.

## Team and mission

| Field | Your entry |
|---|---|
| Team / exercise | [Name; selected exercise 1-4 or coach-approved extension] |
| Participation mode | [Hands-on / pair / evidence walkthrough] |
| Environment and dependency check | [Work laptop / provided lab; required tools/access confirmed or blocker; no credentials] |
| Driver / reviewer / mission owner / storyteller | [Approved names or role labels] |
| User and current pain | [One sentence] |
| Desired outcome | [One observable behavior, not an unmeasured savings claim] |
| In scope / non-goals | [One slice / what you will not do] |
| Data and tools authorized | [Fictional fixture/approved public source; approved workspace, target and tool choices] |

## Baseline and acceptance

| Field | Your entry |
|---|---|
| Baseline reference | [Commit/branch/version; state if no commit exists] |
| Runtime / SDK | [Actual versions; legacy-runtime approval or limitation] |
| Reproduction commands | [Exact approved commands from your working directory] |
| Existing behavior | [What must not change] |
| New acceptance checks | [Inputs and independently checked expected outputs] |
| Stop / rollback condition | [How to abandon only your change without affecting others] |
| Cloud/release scope, if applicable | [Approved website/project/agent/repo/environment; do not put credentials here] |

## Evidence log

| Check / command | Expected | Actual result / approved evidence link | Limitation |
|---|---|---|---|
| Baseline build/test | [Expected] | [Observed] | [Not proved] |
| Characterization test + deliberate mutation | [Pass; then relevant failure; then pass after restoring] | [Observed] | [Not proved] |
| Changed behavior + edge cases | [Expected] | [Observed] | [Not proved] |
| Path-specific behavior or evaluation | [Expected] | [Observed] | [Not proved] |
| Keyboard, labels, empty/error state | [Expected] | [Observed] | [Not an accessibility certification] |
| GitHub PR / CI or release | [Expected for selected path] | [Actual commit/run result] | [Blocked/not applicable if so] |
| Azure website / Foundry remote result | [Expected for cloud path] | [Actual URL/version/invocation evidence] | [Not a deployment if local-only] |

## Human review of Copilot work

Task/prompt summary: [Sanitized; no secrets or restricted code.]

Suggestion accepted or rejected: [What and why.]

Assumption checked against source: [File/behavior and conclusion.]

Reviewer / unresolved risks: [Role and specific limitations.]

## Four adoption decision cards

| Card | Facts and decision | Open question / approval gate | Owner role / review date |
|---|---|---|---|
| Migration / hybrid | [Current host; pilot; what stays/moves; N/A if no ADO] | [Source/destination support, metadata, downtime, Boards/pipeline disposition, rollback] | [Owner / date] |
| Copilot rollout | [Pilot team, approved entitlements/models/tools, enablement and success measure] | [Licensing/policy validation and human review approach] | [Owner / date] |
| Governance / security | [Data class/host, visibility, identity, branch review, security capabilities] | [Required agency/platform/security approvals; no compliance assertion] | [Owner / date] |
| Cost / usage | [Budget owner, verified meter, usage visibility, alert/action, review cadence] | [Does the control alert or enforce a cap? What is not included?] | [Owner / date] |

## 30/60/90-day follow-through

| Horizon | Small outcome | Accountable owner role | Measure and evidence | Gate / review date |
|---|---|---|---|---|
| 30 days | [Approved pilot] | [Owner] | [Baseline and target] | [Decision/date] |
| 60 days | [Expand only if pilot evidence supports it] | [Owner] | [Quality/adoption/cost evidence] | [Decision/date] |
| 90 days | [Operationalize, revise or stop] | [Owner] | [Supportability and value] | [Decision/date] |

## Four-minute demo

| Time | Show |
|---|---|
| 0:00-0:30 | Who benefits and what problem you chose |
| 0:30-2:00 | Before/after behavior using fictional data |
| 2:00-3:00 | Diff, tests, and one human decision about Copilot output |
| 3:00-4:00 | Limitation, adoption decision, and owned next step |

Repo/branch/PR or approved local diff: [Link/location; no credential-bearing URLs.]

Artifact retention / cleanup owner: [Approved location, retention decision and owner.]

Completion statement: [Complete / partial / walkthrough only; exact unfinished items.]
