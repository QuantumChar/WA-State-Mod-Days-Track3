[Workshop home](../README.md) / [Participant guide](README.md) / **Adoption plan**

# Lab 04: turn the change into an adoption plan

**Time:** 30 minutes. **Entry:** working slice or an honestly documented partial result.
**Exit:** four decision cards in the [team workbook](../templates/team-workbook.md).

| Time | Card | Minimum decision |
|---|---|---|
| 0-8 min | Migration / hybrid | What stays in ADO, what could move, and which pilot is safe? If not an ADO customer, record "not applicable" and the current source-control improvement instead. |
| 8-15 min | Copilot rollout | Approved users/teams, entitlement/feature check, enablement owner, human review expectations, and pilot success measure |
| 15-23 min | Governance / security | Approved host/data class, identity/SSO owner, repository visibility, branch/review controls, security capability validation, and production approval boundary |
| 23-30 min | Cost / usage | Who sees metered usage, who owns the budget, what alert/action is agreed, and when to review cost against demonstrated value |

**Separate a plan from an executed migration.** Repository source/history,
PR metadata, Boards items, pipelines, identities, packages, secrets, and service
connections need distinct handling. GEI source/destination support and migrated
metadata have limits. A git push alone does not migrate a platform.
Use the [optional migration rehearsal](optional-migration.md) only if preapproved.

**Cost and token discussion:** record the actual plan, included usage and metered
features confirmed by an administrator. Keep prompts scoped to relevant files,
reuse verified context, and choose an approved model/tool suitable for the task.
An alert is not necessarily a spending cap; verify enforcement. Do not invent
token savings, promise fixed licensing prices, or use sensitive prompts in metrics.
Compare pilot cost with observed cycle time, rework, quality, and adoption.

```text
Using only our sanitized team workbook and the observed workshop result, draft
four adoption decision cards: migration/hybrid, Copilot rollout, governance,
and cost/usage. Separate known facts, decisions, assumptions and open questions.
Assign proposed owner roles, not invented people or approvals.
Do not claim compliance, savings or an executed migration.
```

Close with one 30-day pilot, one accountable owner role, one measurable
acceptance condition, and one agreed review date. Put 60/90-day expansion behind
evidence and approval gates. Your workshop prototype is not a production release.
