[Workshop home](../README.md) / [Participant guide](README.md) / **Optional extension**

# Optional extension: ADO-to-GitHub pilot rehearsal

> [!IMPORTANT]
> **Only for preapproved, prepared platform teams.** This does not add time to
> the agenda: replace a stretch activity or arrange separate office hours.
> All teams still complete the adoption cards. No production cutover is required.

## Readiness gate

Use a disposable source repository with synthetic code and an approved empty
destination. A platform owner must confirm GitHub host, enterprise type, source
type, migration tool support, least-privilege credentials, operator, destination
visibility, audit/log handling, limits, and rollback/cleanup responsibility.
Tokens never go in prompts, screenshots, this repo, or a command transcript.
Without that readiness, produce a read-only pilot plan instead.

Read [GEI's current ADO migration scope](https://docs.github.com/en/migrations/using-github-enterprise-importer/ado/understand-migrations-from-azure-devops-to-github).
The documented GEI source is ADO Cloud, not ADO Server directly. Resolve Server
or other source constraints with the platform owner; do not improvise a real migration.

Use Copilot as the operator's planning/review assistant:

```text
Read this optional extension and current official GEI ADO scope.
Using only our approved disposable source/destination and sanitized inventory,
draft a scoped rehearsal runbook with current supported commands, validation,
unsupported items and rollback gates. Ask for missing approved values.
No live credentials in prompts/commands you print. Do not execute migration,
create a destination, change policies or enable pipelines until the authorized
operator separately approves the exact action. Mark a runbook-only result as plan only.
```

The operator can ask Copilot to execute approved steps through allowed tools;
the same official walkthrough remains the manual alternative. Lack of importer
access is a blocker, not permission to substitute a clone/push and call it a migration.

## Rehearsal steps

1. Inventory source repository/history, PR metadata, policies, LFS, Boards links,
   pipelines, packages, identities, secrets, service connections and integrations.
2. Select a hybrid boundary: for example GitHub-hosted code with ADO Boards and
   Pipelines retained. Document authentication/integration and ownership.
3. Use the currently supported importer/tooling documented for the approved host.
   The operator obtains current commands/options from that documentation; this
   lab deliberately does not embed credentials or a one-size-fits-all migration command.
4. Validate actual migrated data against the inventory. Check history, sample PRs,
   identity attribution and policies. Handle unsupported items explicitly; LFS
   objects and pipeline/secrets work require separate consideration.
5. If assessing Actions, review pipeline translation tooling/support separately.
   An imported YAML file is not proof of working runners, credentials, approvals,
   artifacts, environments or equivalent deployment behavior. Do not enable a
   deployment trigger as a workshop side effect.
6. Document rollback decision, source-of-truth boundary, operator, communication
   and cleanup. Delete only approved disposable resources according to retention rules.

**Evidence:** inventory + actual validation + hybrid/cutover decision + unresolved
items and owners. A clone/push or drafted runbook alone is not a completed
platform migration. If no migration was executed, label the result **plan only**.
