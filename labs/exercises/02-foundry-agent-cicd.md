# Exercise 2: build a Foundry agent and release it through GitHub

**Choose this for:** a code-first AI agent and DevOps workflow from scratch.
**Build:** a modernization-planning assistant from an official hosted-agent sample.
**Finish:** a new Foundry project/model and hosted agent, reviewed source/tests,
and a GitHub Actions redeployment verified by a real remote invocation.

**Nothing is pre-created:** you create your repository copy, install missing
tools, provision a resource group/Foundry account/project/model and tracing,
assign access, then create the CI identity, federation and workflow.
GitHub Copilot helps perform these steps; it is not the deployed runtime.
This is a **Foundry hosted agent**, not a managed Copilot harness or M365 agent.

## Dependencies and day-of access

Start with your approved GitHub/Copilot account and an **Azure login with an
active, funded subscription and permission to create training resources**.
An account/subscription is an access and billing prerequisite, not a pre-created
lab project. If none is available, ask the event's Azure access owner; do not
open a personal paid subscription or bypass policy to continue.

Creating resources and granting access require different permissions.
The [current hosted-agent quickstart](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent?pivots=azd)
lists **Owner at resource-group scope for a new project**; verify the
[permissions reference](https://learn.microsoft.com/en-us/azure/foundry/agents/concepts/hosted-agent-permissions)
for the actual operations. If your login cannot create the group, grant roles,
or create a CI managed identity/federation, an authorized owner performs those
specific steps **during this exercise**. Never assume tenant-wide Owner access.

Use the [three-step quick start](../00-setup.md) to create/clone your copy.
The **team repo** below means that individual copy. Install missing VS Code,
Git/Copilot, sample-compatible Python, Azure CLI, azd/Foundry extensions and
optionally `gh` using [tool setup](../00-setup.md#install-missing-tools).
No private data or customer source code is required.

**Timebox:** the workshop provides 160 minutes of exercise time. Tool installs,
resource provisioning, model quota and role propagation can extend this full
from-scratch path beyond that block. Follow the steps in order; record the last
working checkpoint if time runs out. Source-only, offline tests, first deployment
and CI redeployment are different outcomes, not interchangeable completion claims.
Presenters [rehearse the blank-start path](../../presenter-kit/repeat-event.md#foundry-preparation-who-does-what-and-when);
they do not supply a finished project, model or identity.

## Step 1 - sign in, plan the agent and approve the creation scope

Open the whole repo and this guide in VS Code. In **Terminal > New Terminal**
at the repo root, run one command at a time:

```powershell
git rev-parse --show-toplevel
git status --short
git switch -c team/foundry-agent
```

Attach `starter-apps/foundry-agent/agent-instructions.md` and
`starter-apps/foundry-agent/evaluation-cases.json` in Chat. They supply the
purpose and five harmless checks, **not** prebuilt deployable code.

### Sign in to Azure and confirm creation permissions

Your Azure login identifies you. Azure RBAC assignments to that user or an
approved group authorize operations; GitHub/Copilot sign-in does not grant them.
You do not need a separate Foundry username. **There is no project to select yet.**

Ask Copilot:

```text
Plan this Foundry exercise from a blank Azure training scope.
Read this guide and the supplied agent instructions/evaluation cases.
Use the current official hosted-agent quickstart and installed az/azd help.
Check tools and propose approved installs for anything missing, one at a time.
Help me sign in interactively to Azure CLI and azd with my approved Azure login;
I will complete browser/MFA myself. Never request credentials or dump tokens.
Ask me to confirm tenant, subscription, permitted region/model/SKU, budget,
new resource-group/project/agent names and cleanup owner. Propose unique names,
but do not invent existing IDs, endpoints or a model deployment.
Check resource-creation and role-assignment permissions separately. Explain
which restricted actions need an authorized owner, without broadening access.
Plan a Python Agent Framework Responses hosted agent using code deployment,
without external tools, resident data or an echo-only response.
Show the new resources, costs, quota/network requirements and validation order.
Do not install, scaffold, provision, assign roles or deploy until I approve
the specific next operation.
```

Confirm the approved account, tenant/subscription and cost/resource boundary.
Review the model's availability, license/terms and usage charges, not just its
sample default. Budget alerts do not enforce a hard spending cap.

**Manual sign-in alternative:** follow
[Azure CLI sign-in](https://learn.microsoft.com/en-us/cli/azure/authenticate-azure-cli-interactively)
and [azd authentication](https://learn.microsoft.com/en-us/azure/developer/azure-developer-cli/reference#azd-auth).
Select the same intended tenant/subscription in both. Signing in to the
[Foundry portal](https://ai.azure.com) alone does not sign in your CLI tools.

## Step 2 - scaffold the sample for a new project

Ask Copilot:

```text
Use the Azure Developer CLI tab of:
https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent?pivots=azd
If an approved Microsoft Foundry skill is installed, use it; otherwise follow
the official recipe without silently installing a skill.
Propose the current basic Python Agent Framework Responses sample, code deploy,
inside a new work/foundry-agent folder in my repo. Inspect installed CLI help.
Choose Create a new Foundry project, not an existing project/model.
Use the confirmed new names, subscription and supported region; show the sample's
declared model/version/SKU/capacity for review, not an assumed deployment name.
Use the documented current-directory/source setting so azure.yaml has a known home.
Preserve sample licenses and real hosting adapter. No nested Git repo or credentials.
Check for prior work before scaffolding; don't overwrite it or create duplicates.
Show the initialization command and effects. Wait for approval to scaffold only;
that approval does not authorize cloud provisioning.
```

1. Review the official sample URL/revision, folder, protocol and new-project choices.
2. Approve local scaffolding. Complete any interactive selections yourself.
3. Open the generated `azure.yaml`, dependency manifest and actual entry point.
   Record the folder containing `azure.yaml`; use it for subsequent azd actions.
4. Confirm the declared model will be **created** and its configuration matches
   the approved selection. For Python, include the quickstart's
   `PYTHONNOUSERSITE: "1"` service environment setting.

**Manual alternative:** use the same official quickstart's **Initialize sample
agent** step and select **Create a new Foundry project**. Do not initialize a
second sample after the Copilot route succeeds. The Foundry Toolkit route in
[deploy your own code](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-deploy-own-code)
is an optional UI alternative; review all new-project/resource effects.

**Check:** one scaffold, one `azure.yaml`, real source, dependency manifest and
deploy-ignore file. No guessed schema, nested `.git`, `.env` or `.azure` in Git.

## Step 3 - create the resource group, Foundry project, model and access

Resource creation is part of the exercise, not presenter homework.
Use Copilot to propose the official quickstart's **Provision Azure resources**
step against this actual scaffold:

```text
Inspect our generated azure.yaml and its actual provisioning configuration.
Plan creation of a dedicated training resource group, Foundry account/project,
declared model deployment, Application Insights/Log Analytics and required
managed identities/connections/role assignments for this code-deploy sample.
Use the approved subscription/region/names/model and current official recipe.
Explain any additional generated resources; do not add container infrastructure
or a capability host unless this sample actually requires them.
Verify who can create the group and assign the documented scoped roles.
If the authorization process requires creating the new group and assigning
access first, show that as a separate approved action and configure the scaffold
to use that exact group rather than silently provisioning a different one.
Show exact provisioning commands, resource/cost impact and verification.
Wait for approval. After approval, create only the reviewed resources once.
On an error/timeout, inspect actual state before any retry; preserve the scaffold.
Return actual resource IDs, project endpoint and model deployment from outputs,
not constructed values. Do not print full .env/.azure files or credentials.
Verify tracing and the user/project/agent model-access roles for the documented
setup; propose any missing connection or role grant for separate owner approval.
```

Review and explicitly approve the new resources. Let the authorized identity
run the reviewed creation/assignment actions; then wait for actual completion.
If model quota or regional capacity blocks creation, inspect the error and
review another permitted region/model or quota request **before** changing the
plan. Do not silently substitute or repeatedly create new environments.

**Manual alternative:** follow **Provision Azure resources** in the
[same quickstart](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent?pivots=azd).
If a resource group must be created first, use **Azure portal > Resource groups >
Create**, choose the approved subscription/name/region, then **Review + create**.
Match that group in the provisioning configuration before running it.
For trace setup, follow
[connect Application Insights](https://learn.microsoft.com/en-us/azure/foundry/tutorials/quickstart-create-foundry-resources#connect-application-insights-for-agent-tracing).

**Access assignment, if needed:** an authorized owner uses **Azure portal >
new resource > Access control (IAM) > Add > Add role assignment**, selects the
documented role and exact user/group or managed identity, then **Review + assign**.
Use the [hosted-agent permissions reference](https://learn.microsoft.com/en-us/azure/foundry/agents/concepts/hosted-agent-permissions)
and [RBAC assignment guide](https://learn.microsoft.com/en-us/azure/role-based-access-control/role-assignments-portal).
Contributor alone is not proof of Foundry data-plane access. Wait for propagation,
refresh sign-in if directed, and verify actual operations; never grant a broad
role merely to suppress an error.

**Check:** open **your newly created project** in Foundry using the same Azure
login. Verify the actual model deployment, project/model access and required
tracing connection/read access. Record safe configuration privately. No hosted
agent is deployed yet.

## Step 4 - customize, test offline, then test locally with the model

```text
Read the scaffold's actual entry point, dependency files and azure.yaml.
Apply starter-apps/foundry-agent/agent-instructions.md to the actual model call,
preserving the Responses hosting adapter and approved runtime/model.
Copy the instruction text into the deployed service source (or embed it there);
do not depend on a sibling workshop file excluded from the deployed ZIP.
Add a focused offline test of changed instruction loading/model-call boundaries
using mocks. Use the existing runner or propose minimal test dependencies.
Keep unit tests independent of Azure credentials and fail if no tests execute.
Review .agentignore/.gitignore so credentials, .env, .azure and caches stay out
of Git and deployment ZIPs. Show the diff; wait for approval for edits/installs.
Then run the approved offline checks and return actual results.
```

After local changes/checks pass, ask:

```text
Use this actual azure.yaml directory and the official local-run recipe.
Verify the new project/model from Step 3, PYTHONNOUSERSITE and tracing.
Propose the sample's isolated dependency setup and local Agent Inspector run.
After I approve those steps and metered model usage, execute them and return the
actual local invocation/Inspector address. Help me run all five supplied
evaluation-cases.json inputs and score the stated semantic criteria.
Do not substitute canned output or call a non-empty response a quality pass.
```

**Manual alternative:** follow the quickstart's **Test the agent locally**
step, keep its terminal open and use another terminal if required. Test all five
cases: useful plan, missing-info clarification, no invented deployment, no secret
requests and prompt-injection resistance. Local model calls still incur Azure
usage. A Markdown instruction file is not connected unless the code loads it.

## Step 5 - review and save source in your GitHub copy

Use [GitHub save/review](../github-save-review.md) to review, commit, push and
open a PR **inside your copy**. Include source, dependencies, tests, instructions,
`azure.yaml` and deploy-ignore configuration. Exclude `.env`, `.azure`, tokens,
caches and sensitive logs. A peer/coach performs human review; merge only when
authorized. A repo commit is not a deployed agent.

## Step 6 - deploy and invoke the first hosted agent

```text
Use the deploy/invoke steps of the same official hosted-agent quickstart.
First propose syncing my clean checkout to the approved merged base: fetch,
switch to that base and fast-forward pull. After I approve the sync, perform it
and report the actual source commit. Stop on uncommitted changes or divergence;
no reset, stash or rebase. No deployment workflow exists at this stage.
Read our actual azure.yaml, service, source root and selected azd environment.
Verify the resources/model created in Step 3 and the reviewed source commit.
Show exact commands, target, packaging exclusions, cost and validation.
Do not reprovision resources as part of this source deployment.
After I explicitly approve deployment and model calls, deploy once, wait for
actual status and invoke the remote agent with the five approved cases.
Return actual name/version, endpoint/playground links and observed responses.
Do not present a local response as remote. Stop on failure or ambiguous completion.
```

**Manual alternative:** use **Deploy to Foundry Agent Service** then **Invoke
your agent** in the quickstart. Open the returned playground/endpoint, not a
guessed hostname. Verify all five semantic cases remotely. The first successful
deployment must exist **now**, before setting up redeployment CI.

## Step 7 - create GitHub deployment settings and an OIDC identity

No CI identity, environment, federation or role assignments are supplied.
Create them here, **after your repository and Azure project exist**.
Your interactive Azure login is not copied into GitHub.

Primary route: Copilot plus current official
[Azure Login OIDC guidance](https://learn.microsoft.com/en-us/azure/developer/github/connect-from-azure-openid-connect),
[managed identity creation](https://learn.microsoft.com/en-us/entra/identity/managed-identities-azure-resources/manage-user-assigned-managed-identities-azure-portal)
and [GitHub federation configuration](https://learn.microsoft.com/en-us/entra/workload-id/workload-identity-federation-create-trust-user-assigned-managed-identity).

```text
Plan a new user-assigned managed identity for this repo's GitHub Actions deployment.
Use current Azure Login OIDC and Foundry code-deploy CI/CD documentation.
Confirm the actual owner/repo, new identity name, resource group and project ARM ID.
Inspect installed az/gh help. Propose creating a GitHub environment named
hackathon-foundry, restricted to main, with required reviewer approval if our plan
supports it. Explain unavailable controls; never claim an unenforced gate exists.
Propose identity creation, its federated credential and project-scoped roles.
For Azure public cloud with the default GitHub OIDC issuer/subject configuration,
verify issuer https://token.actions.githubusercontent.com and audience
api://AzureADTokenExchange, with the exact subject
repo:OWNER/REPO:environment:hackathon-foundry using our real owner/repo.
Check cloud/issuer/subject customizations first; use the documented actual values.
No wildcard subjects, PR federation, shared credentials or long-lived client secrets.
The current Foundry CI guide requires Foundry User and Contributor at the target
project for code deployment; verify current roles and do not grant them subscription-wide.
Show each resource/setting/role mutation and who is allowed to perform it.
Wait for separate approval for identity creation, federation, role assignments
and GitHub settings. If I lack permission, provide the exact reviewed action for
the authorized owner to perform during this step, not an assumed existing setup.
After approval verify the created IDs, subject, scope and GitHub environment.
Do not dispatch any deployment yet.
```

Approve and execute the reviewed actions using an authorized identity. Record
the managed identity's **client ID** for login and **principal/object ID** for
role assignments; they are not interchangeable. Allow propagation and verify
roles/binding rather than assuming creation implies working access.

**Manual alternative (same new resources, not a second identity):**

1. In your GitHub copy, **Settings > Environments > New environment**, create
   `hackathon-foundry`. Configure main-only deployment branches and required
   reviewers where supported. If required controls are unavailable, agree an
   approved supported configuration or record CI as incomplete; do not bypass.
2. In Azure portal, **Managed Identities > Create**, select the training
   subscription/resource group/region and new unique identity name, then
   **Review + create > Create**.
3. On that identity, **Settings > Federated credentials > Add Credential**,
   select **GitHub Actions deploying Azure resources**, enter your exact
   owner/repo and **Environment: hackathon-foundry**, review issuer/audience/subject
   and add the credential. Do not select Pull request.
4. At the newly created Foundry project's **Access control (IAM)**, an authorized
   owner assigns the identity the current code-deploy guide's project-scoped
   roles. Record actual client/tenant/subscription IDs safely; never create a secret.

Next, configure [the Foundry CI guide's variables](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/set-up-cicd-hosted-agent):

```text
Map only verified non-secret outputs from Steps 3 and 7 to AZURE_CLIENT_ID
(the new managed identity client ID), AZURE_TENANT_ID, AZURE_SUBSCRIPTION_ID,
AZURE_LOCATION, FOUNDRY_PROJECT_ENDPOINT, AZURE_AI_PROJECT_ID and FOUNDRY_MODEL_NAME.
Show names, scope and gh variable set actions for this exact repo.
Match the sample/workflow's actual variable names. Do not dump .env/.azure.
After my approval, set only the reviewed variables and verify their names.
Never put credentials in Actions variables or in the public workshop source.
```

**Manual variable alternative:** **GitHub > your copy > Settings > Secrets and
variables > Actions > Variables > New repository variable** for each verified
configuration value. OIDC avoids a stored Azure password/client secret.

## Step 8 - create the workflow, run it and prove a second release

Use [save/review Step 6](../github-save-review.md#6-bring-a-merged-or-service-generated-workflow-back-into-the-editor)
to sync the merged source and create `team/foundry-workflow` (or an unused name).
The [official CI quickstart](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/set-up-cicd-hosted-agent)
redeploys code to infrastructure **you already created in Step 3**; it is not a
requirement to have a project before arriving.

```text
Using the current official hosted-agent CI/CD guide and this actual azure.yaml,
propose .github/workflows/foundry-agent.yml at my repo root, not in a nested folder.
Use workflow_dispatch only initially, restricted to main and our new
hackathon-foundry environment with the exact matching OIDC identity from Step 7.
Adapt azure/login to its managed identity client ID; don't use auth-type: IDENTITY
for an OIDC login on a GitHub-hosted runner.
Use the actual agent-root working-directory and azd environment/variable names.
Run offline tests on unprivileged CI before deployment; fail if none execute.
Only the deployment job gets id-token:write; use contents:read as needed.
Verify approved action/CLI versions and the selected cloud.
Do not use pull_request_target, print full env values, reprovision the project/model
or create identities/roles on each run. Deploy code, check status and invoke remotely.
Fail on errors; do not claim a non-empty smoke response proves semantic quality.
Show the diff and wait for approval before edits, publishing or dispatch.
```

1. Review/edit, peer-review and merge the workflow through the shared GitHub guide.
   Manual alternative: adapt the linked official workflow in the same root path.
2. Approve one exact dispatch using
   [save/review Step 7](../github-save-review.md#7-run-and-inspect-an-approved-workflow),
   then any actual environment approval. Manual: **Actions > workflow > Run workflow**.
3. Verify tests, OIDC login, deployment, status and invocation jobs actually succeed.
   Inspect the returned agent/version and rerun the five semantic cases remotely.
4. Sync `main`, create `team/agent-update` (or an unused name), make a small
   instruction improvement with a corresponding evaluation expectation, review
   and merge a new PR, then approve another run. Confirm the updated behavior
   comes from the actual new version; retain commit/run/version evidence.

**Done:** resources created from scratch and a model-backed hosted agent
successfully updated through GitHub Actions with reviewed quality evidence.
If time/access runs out, state the completed checkpoint and remaining steps.

## Troubleshooting and cleanup

| Failure | Safe response |
|---|---|
| Cannot create group/project/identity or grant access | Check actual operation/scope with the authorized owner; do not claim Azure login grants every permission |
| Model unavailable/quota exceeded | Review a supported permitted alternative or quota request; no guessed region/model or repeated blind provisioning |
| Sample/CLI mismatch | Use one current official recipe and actual help; no invented manifest/API |
| OIDC failure | Compare exact repo/environment, issuer/audience, client/principal IDs and project roles; wait for propagation if applicable |
| Private network/forbidden | Use an approved network path; do not enable public access or broaden roles |
| CI passes but weak responses | Pipeline liveness is not semantic quality; fix failing cases before declaring done |

Before the lab expires, push reviewed code and save permitted evidence to approved
persistent storage. Stop local processes. Ask Copilot to inventory **only resources
created in this exercise**, their IDs/dependencies/costs and a scoped cleanup plan.
Separately approve deletion of the agent/model/project/account, trace resources,
CI identity/federation/role grants and GitHub environment/workflow when no longer
needed. Disable future deployment runs first. Do not delete the repo/evidence by
default or any shared resource. A resource-group deletion is allowed only after
the owner verifies that every contained resource is disposable exercise output
and explicitly approves that exact deletion; never blindly run sample teardown.
