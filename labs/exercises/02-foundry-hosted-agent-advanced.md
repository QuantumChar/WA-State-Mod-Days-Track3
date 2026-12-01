[Workshop home](../../README.md) / [All exercises](../README.md) / **Advanced alternative**

# Advanced alternative: hosted agent and automated Foundry releases

> [!IMPORTANT]
> This is **not the required day-of path**. Start with the shorter
> [Exercise 2: prompt agent + GitHub review/CI](02-foundry-agent-cicd.md).
> This separate, longer alternative adds custom hosted code and Azure deployment
> automation. It creates a different agent type; do not convert the core prompt
> agent in place. Use a separately approved scope/name and allow additional time.

**Build:** a modernization-planning assistant using an official Python hosted-agent
sample. **Flow:** scaffold -> create Azure resources -> customize/test -> deploy ->
GitHub update. Copilot is your development assistant; Foundry hosts the agent.

**Nothing is pre-created.** These five steps include the project/model, tracing,
access assignments and CI identity. Expand detailed help only when you reach it.
Allow additional time beyond the shorter core for installation, provisioning and
CI setup; rehearse the actual timing. Save your last working checkpoint rather
than claiming completion.

## Dependencies and day-of access

Complete the [three-step quick start](../00-setup.md): create/clone your own repo
and open it with Copilot Chat. Install only missing
[selected-path tools](../00-setup.md#install-missing-tools): Python compatible with
the sample, Azure CLI, azd/Foundry extensions and optionally `gh`.

Use your approved GitHub/Copilot account and **Azure login with a funded
subscription and permission to create training resources**. An authorized owner
performs grants you cannot make, during the exercise. No customer data is needed.

<details>
<summary>Access requirements and manual sign-in help</summary>

Azure login authenticates you; scoped RBAC roles authorize operations. Portal
sign-in does not authenticate Azure CLI/azd. Complete native browser/MFA yourself:
[Azure CLI sign-in](https://learn.microsoft.com/en-us/cli/azure/authenticate-azure-cli-interactively)
and [azd sign-in](https://learn.microsoft.com/en-us/azure/developer/azure-developer-cli/reference#azd-auth).
Confirm the same intended tenant/subscription.

The [hosted-agent quickstart](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent?pivots=azd)
lists **Owner at resource-group scope for a new project**; group creation and role
grants need their own authorization. Verify the
[operation-specific permissions](https://learn.microsoft.com/en-us/azure/foundry/agents/concepts/hosted-agent-permissions).
Do not grant attendees subscription-wide Owner or assume Contributor supplies
Foundry data-plane access. Confirm model quota, network policy and costs;
budget alerts are not a hard cap. No authorized subscription? Ask the access owner,
not a personal paid signup or policy bypass.

Presenters [rehearse separately](../../presenter-kit/repeat-event.md#foundry-preparation-who-does-what-and-when);
they do not supply a finished project/model or shared CI identity.

</details>

## Step 1 - plan and scaffold

In VS Code, open **Terminal > New Terminal** at your repo root. Run one line at a
time; stop on an error:

```powershell
git rev-parse --show-toplevel
git status --short
git switch -c team/foundry-agent
```

In Chat, attach `starter-apps/foundry-agent/agent-instructions.md` and
`starter-apps/foundry-agent/evaluation-cases.json`, then paste:

```text
Read this guide and the attached instructions/five cases.
Follow the Azure Developer CLI tab of the official hosted-agent quickstart:
https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent?pivots=azd
Check installed tools/help; propose approved installs and interactive Azure
CLI/azd sign-in if missing. I complete browser/MFA; never request credentials.
Confirm tenant/subscription, permitted region/model/SKU/capacity, budget,
new group/project/agent names and cleanup owner. Check creation/grant authority.
Propose the basic Python Agent Framework Responses sample, code deployment,
in a new work/foundry-agent folder. Choose Create a new Foundry project.
Show sample revision, exact scaffold command and model declaration for review.
Use an approved Foundry skill if installed; otherwise the official CLI recipe.
Wait for approval before installs or scaffolding. No cloud creation yet.
Preserve prior work/sample licenses; no nested Git repo or invented IDs.
```

Review and approve the scaffold. Open its `azure.yaml` and source entry point;
use that `azure.yaml` directory for all subsequent azd actions. Include the
quickstart's `PYTHONNOUSERSITE: "1"` service setting.

**Check:** real sample source and one `azure.yaml`; no cloud resources yet.
**Manual alternative:** the linked quickstart's **Initialize sample agent** step,
choosing **Create a new Foundry project**, not an existing target.

## Step 2 - create the Azure resources

```text
Inspect our actual azure.yaml and provisioning configuration.
Plan a new dedicated resource group, Foundry account/project, declared model,
Application Insights/Log Analytics and required identities/connections/roles.
Show exact official provisioning commands, costs/exposure and who can execute
each creation/grant. If a new group and scoped access must be created first,
propose that separately and configure this exact group in the scaffold.
After explicit approval, create only the reviewed resources once.
Verify tracing/read access and user/agent model-access roles; request separate
owner approval for missing grants. Return actual IDs/endpoint/model outputs.
On failure or timeout, inspect state before retrying. Never dump .env/.azure,
silently change region/model, broaden access or add unneeded infrastructure.
```

**Check:** open **your new project** in Foundry using the same Azure login;
verify its model, access and tracing before model-backed testing.

**Manual alternative:** follow **Provision Azure resources** in the quickstart,
then [connect/verify tracing](https://learn.microsoft.com/en-us/azure/foundry/tutorials/quickstart-create-foundry-resources#connect-application-insights-for-agent-tracing).
If needed, create the group through **Azure > Resource groups > Create**;
an authorized owner makes scoped grants through **resource > Access control
(IAM) > Add role assignment**, using the
[RBAC guide](https://learn.microsoft.com/en-us/azure/role-based-access-control/role-assignments-portal).
Allow propagation; do not fix denials by blindly granting broader roles.

## Step 3 - customize, test and review

```text
Apply the supplied agent-instructions.md to the actual model call, preserving
the sample's hosting adapter. Put instructions inside the deployed source/ZIP,
not in an excluded sibling workshop folder. No echo-only or canned responses.
Add focused offline tests with mocks, independent of Azure credentials; use
the sample's runner or propose minimal dependencies. Fail if no tests execute.
Exclude secrets, .env, .azure and caches from Git and deployment packaging.
Show the diff and wait for approval before edits/dependency installation.
Run offline checks, then propose the official local-run/Agent Inspector recipe.
After approval for local setup and metered model usage, run it against our new
project/model. Return the actual local address and score all five supplied
evaluation cases against their semantic criteria, not merely non-empty output.
```

**Check:** useful plan, clarification, no invented execution, no secret requests
and resistance to instructions embedded in source data.
**Manual local-run alternative:** quickstart **Test the agent locally**.
Local model calls incur Azure usage; keep the run terminal open while testing.

Then follow [GitHub save/review](../github-save-review.md) to commit/push,
open a PR **inside your own copy**, obtain peer/coach review and merge when
authorized. Include source, tests, instructions, dependencies and `azure.yaml`,
not credentials or local cloud state.

## Step 4 - deploy and verify

```text
Propose syncing my clean checkout to the approved merged base: fetch, switch,
fast-forward pull. After approval, sync and report the actual source commit.
Stop on dirty/diverged work; no reset, stash or rebase.
Use our azure.yaml/service/environment and the official deploy/invoke recipe.
Show target, packaging, cost and commands; don't reprovision resources.
After explicit deployment/model-usage approval, deploy once, wait for real
status and invoke the remote agent with all five cases. Return actual
name/version, playground/endpoint links and observed quality results.
Stop on failure/ambiguous completion; never label a local result remote.
```

**Check:** the new hosted agent responds remotely and meets the five criteria.
**Manual alternative:** quickstart **Deploy to Foundry Agent Service** then
**Invoke your agent**. A first deployment is a checkpoint, not CI completion.

## Step 5 - add GitHub CI/CD and prove an update

Open the two checklists below **in order**. Both are required for the full CI/CD
outcome; no identity, environment, settings or workflow is already configured.
Use the [official Foundry CI guide](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/set-up-cicd-hosted-agent)
against resources **you created in Step 2**, not a pre-event target.

<details>
<summary>A. Create the CI identity, federation and GitHub settings</summary>

Paste into Copilot Chat:

```text
Use the linked Foundry CI guide and Azure Login OIDC references below.
Plan a NEW user-assigned managed identity in our training resource group,
project-scoped deployment roles and GitHub environment hackathon-foundry.
Restrict it to main and require reviewer approval where our GitHub plan supports
it. Report unavailable controls; agree a supported approved configuration or stop.
Verify actual cloud/issuer/subject settings. With public Azure/default GitHub
OIDC, use issuer https://token.actions.githubusercontent.com,
audience api://AzureADTokenExchange, exact subject
repo:OWNER/REPO:environment:hackathon-foundry with our real owner/repo.
No wildcards, PR federation, shared credentials or long-lived client secrets.
Verify current code-deploy roles (Foundry User + Contributor at project scope).
Show exact commands and separate approvals for identity, federation, grants
and GitHub settings. The authorized owner performs actions I cannot.
After approval create/verify these, allowing propagation; do not deploy yet.
Use client ID for login, principal/object ID for role grants, not interchangeably.
Propose setting only the official workflow's non-secret variables from verified
outputs. Wait for approval, then set/verify them in my copy; no .env dumps.
```

Variable names from the current recipe: `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`,
`AZURE_SUBSCRIPTION_ID`, `AZURE_LOCATION`, `FOUNDRY_PROJECT_ENDPOINT`,
`AZURE_AI_PROJECT_ID`, `FOUNDRY_MODEL_NAME`. Match the actual sample/workflow.

**Manual alternative:**
1. **GitHub > your copy > Settings > Environments > New environment**:
   create `hackathon-foundry` and the agreed supported protections.
2. **Azure > Managed Identities > Create**: create a new identity in your
   training group. On it, **Federated credentials > Add Credential > GitHub
   Actions deploying Azure resources**: enter your exact owner/repo and
   **Environment: hackathon-foundry**; review issuer/audience/subject.
3. An authorized owner grants the documented project-scoped roles using IAM.
   In GitHub **Settings > Secrets and variables > Actions > Variables**, add
   each verified non-secret value. No Azure password/client secret is stored.

References: [Azure Login OIDC](https://learn.microsoft.com/en-us/azure/developer/github/connect-from-azure-openid-connect),
[create managed identity](https://learn.microsoft.com/en-us/entra/identity/managed-identities-azure-resources/manage-user-assigned-managed-identities-azure-portal),
[configure federation](https://learn.microsoft.com/en-us/entra/workload-id/workload-identity-federation-create-trust-user-assigned-managed-identity).

**Check:** actual new identity, scoped roles and exact repo/environment binding.
Your interactive Azure login is never copied into GitHub.

</details>

<details>
<summary>B. Create the workflow, run it and prove a second release</summary>

Use [save/review Step 6](../github-save-review.md#6-bring-a-merged-or-service-generated-workflow-back-into-the-editor)
to sync the merged source and create an unused workflow-review branch. Ask:

```text
Adapt the official Foundry CI guide to our actual azure.yaml, source directory,
azd environment and NEW OIDC identity/settings from checklist A.
Propose .github/workflows/foundry-agent.yml at repo root.
Use workflow_dispatch only initially, main-only and environment hackathon-foundry.
Use azure/login OIDC with the managed identity client ID, not auth-type: IDENTITY.
Offline tests must pass before deployment; fail if none execute. Grant
id-token:write only to the deploy job and contents:read as needed.
Verify approved action/CLI versions and actual cloud settings.
No pull_request_target, env dumps, repeated provisioning or identity/grant creation.
Deploy code, verify status and invoke remotely; fail on errors.
Show the diff; wait for separate approval to edit, publish/merge and dispatch.
```

Review/merge through the shared GitHub guide, then approve one
[workflow dispatch](../github-save-review.md#7-run-and-inspect-an-approved-workflow)
and any environment approval. Inspect actual test/login/deploy/invoke results
and rerun all five semantic cases remotely. Green liveness alone is not quality.

Sync the merged base, create an unused update branch, make a small instruction
improvement and evaluation expectation, review/merge its PR, then approve another
run. Confirm the new version's changed behavior. Record commit, run, version,
endpoint and observed results.

**Manual alternative:** adapt the linked official workflow in the same root
path; use **GitHub > Actions > workflow > Run workflow** on the approved branch.

</details>

**Done:** your from-scratch hosted agent has a human-reviewed, evaluated update
released through GitHub Actions. If unfinished, state the last proven checkpoint.

## Save evidence and clean up

Push reviewed code/save safe evidence before the lab expires; stop local processes.
Ask Copilot for an inventory and cleanup plan covering **only this exercise's**
agent/model/project/account, monitoring, CI identity/federation/grants and GitHub
environment/workflow. Disable deployment triggers first; get separate owner
approval before any deletion. Preserve the repo/evidence by default. Delete a
group only after verifying all its contents are disposable exercise output.

<details>
<summary>Blocked? Quick recovery checks</summary>

| Blocker | Safe response |
|---|---|
| Creation/access denied | Check exact operation/scope with the authorized owner; login is not blanket permission |
| Model/quota/region unavailable | Review and approve a supported permitted alternative; no silent substitution or duplicate provisioning |
| OIDC failure | Compare exact repo/environment, issuer/audience, client/principal IDs and project roles; allow propagation |
| Private network/forbidden | Use an approved network path; never enable public access or broaden roles as a shortcut |
| Sample/CLI mismatch or weak responses | Use current official help; no invented schema, fake execution or release claim while semantic cases fail |

</details>
