# Exercise 2: build a Foundry agent and release it through GitHub

**Choose this for:** customers ready for a code-first AI agent and DevOps workflow.
**Build:** a modernization-planning assistant from an official hosted-agent sample.
**Finish:** reviewed agent source and tests in GitHub, a working Foundry deployment,
and a GitHub Actions redeployment with a real remote invocation.

GitHub Copilot is your planning/coding/review/deployment assistant. The deployed
application is a **Microsoft Foundry hosted agent**. Using Copilot to write the
code does not require the Copilot SDK or a managed Copilot harness at runtime.
This is not a Microsoft 365 Copilot agent or a GitHub coding agent.

## Dependencies and day-of access

This advanced path fits the day's 160-minute exercise block **only with completed
organizer preparation**: approved project/model access, sample/tool versions,
and GitHub OIDC identity setup rehearsed by organizers, with each new repo bound
by an authorized owner before CI deployment. **Attendees do not do
advance setup.** Complete the [day-of check](../00-setup.md) on your work laptop
or assigned lab session, and have a coach confirm the target is ready.
Otherwise choose a different path or
record a partial local result. Creating identity, resolving model quota and
learning Azure administration from scratch are not hidden day-of steps.

### What the event team prepares vs what you do

The event team coordinates an approved Foundry project/model, access, tooling,
cost/cleanup ownership and an authorized CI identity owner. The presenter need
not do that administration personally. See the
[owner-by-owner preparation and day-of handoff](../../presenter-kit/repeat-event.md#foundry-preparation-who-does-what-and-when).

**You** create your repository copy, sign in, build/test the agent with Copilot,
and carry out the reviewed deployments. **After your repo exists**, an authorized
owner binds CI authentication to its exact repo/environment before Step 6/7;
your copy does not inherit that access. No attendee advance work or tenant-wide
admin access is required. With only GitHub/Copilot access, you cannot complete
the cloud outcome; ask a coach before choosing this path.

Have the organizer confirm:

| Required item | Confirm in your selected environment with a coach |
|---|---|
| GitHub Copilot + writable team repo/Actions | Editor interaction and PR creation work |
| VS Code and approved Foundry tooling | Azure Developer CLI (`azd`) + Foundry extensions and Azure CLI for the Copilot route; Foundry Toolkit is the optional manual UI route |
| Copilot terminal/GitHub tools | Local file/terminal tools; `gh` for PRs/variables/runs or the manual GitHub alternatives |
| Python for chosen sample | Runtime matches the current sample; current code-first guide specifies Python 3.13+ |
| Foundry project and model deployment | Exact approved project, endpoint and model deployment confirmed; no guessed region/model |
| Azure login, Foundry access and network | Attendee's Azure identity has the required role assignments on the approved Foundry scope; correct directory/subscription, network, quota/capacity and any preview approval verified |
| Tracing | Required Application Insights connection and trace-reading access checked |
| CI deployment identity | Approved environment-scoped OIDC federation matching your newly created repo/environment and project-scoped roles; identity owner completes the binding before CI deployment |
| Cost and cleanup | Owner, resource boundary, budget/usage review and deletion responsibilities recorded |

Create/clone your individual copy during setup; later **team repo** references
mean that copy. A blank lab does not have a pre-created repo/workspace and
GitHub/Copilot access does not supply the required tools or cloud permissions.
The same software, network and identity requirements apply in any environment.
Use the organizer-assigned project
where supplied; a personal Azure subscription is not required in that case.
The public sample, supplied instructions and five harmless evaluation inputs
are the complete exercise content. No customer files, agency data or private
knowledge base is needed in either environment.

Do not ask every attendee for tenant-wide Owner access. Have an authorized
organizer prepare project/identity resources using the
[current permissions guidance](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent#prerequisites).
Use the documented role requirements for the actual deploy mode; never broaden
access to fix a workshop error.

### Sign in to Azure and confirm Foundry access

**Use your provided or approved Azure login.** Foundry access is granted to that
Azure identity through **Azure role assignments (RBAC)**, directly or through an
approved group. There is no separate Foundry username/license to collect for
this exercise. Signing in authenticates you; it does not automatically grant
project/model or deployment permissions. GitHub/Copilot sign-in is separate.

1. **Sign in:** open [Microsoft Foundry](https://ai.azure.com) with your Azure
   account. Select the directory/tenant and subscription identified for the lab,
   then open the approved project. If it is not visible, confirm the account
   and directory with a coach rather than creating another project.
2. **Assign access if missing:** the authorized Azure access owner grants your
   user or approved group the documented roles at the required project/resource
   scope. Use the
   [hosted-agent permissions reference](https://learn.microsoft.com/en-us/azure/foundry/agents/concepts/hosted-agent-permissions)
   for this exercise's existing-project, code-deploy route. Seeing a subscription
   or having generic Contributor access alone is not proof of Foundry data-plane
   access. Do not assign yourself broader roles to resolve an error.
3. **Connect the development tools:** use Copilot's prompt below to check Azure
   CLI and azd authentication. Complete their approved browser sign-in/MFA as
   needed using the same authorized Azure identity and target. A portal login
   does not automatically sign in these tools.
4. **Verify:** confirm the intended project/model is accessible and the required
   permissions are effective before scaffolding/deploying. Allow role assignment
   propagation and refresh sign-in if directed by the access owner; if access
   still fails, stop and give the coach the sanitized error.

Ask Copilot:

```text
Help verify my Azure login and assigned access for this Foundry exercise.
Ask for the approved tenant/subscription and existing project/model if unknown.
Inspect installed az/azd help and current official sign-in guidance. Use only
read-only checks; show which account/target is selected without dumping tokens
or environment files. If sign-in is missing, propose the supported interactive
login and let me complete browser/MFA; never request credentials in Chat.
Check available project/model access using the same authorized identity.
Do not treat login, subscription visibility or a listed role as proof that every
deployment operation will succeed. Identify any checks you cannot perform.
If access is denied, identify the operation/scope for the authorized access
owner to review against the hosted-agent permissions reference.
Do not assign roles, create resources, deploy or change network policy.
```

**Manual access-assignment alternative (authorized access owner only):** open
the approved project/resource in the [Azure portal](https://portal.azure.com),
select **Access control (IAM) > Add > Add role assignment**, choose the role
required by the current permissions reference, select the attendee's exact user
or approved group, and **Review + assign** at the reviewed scope. The owner needs
permission to assign roles; a disabled button is not a reason to bypass policy.
See [assign Azure roles](https://learn.microsoft.com/en-us/azure/role-based-access-control/role-assignments-portal).

**Later, in Step 6:** GitHub Actions uses its own approved deployment identity
with OIDC and separate role assignments. Your interactive Azure login/access is
for development and the first deployment; it is not copied into GitHub as a
password, token or session.

## Step 1 - plan the agent with Copilot (25 minutes)

Workspace/Chat not ready? Complete the [three-step quick start](../00-setup.md).
If already ready, continue here. In a new terminal at the repo root, run:

```powershell
git rev-parse --show-toplevel
git switch -c team/foundry-agent
```

In Explorer, expand `starter-apps > foundry-agent`. Open [agent instructions](../../starter-apps/foundry-agent/agent-instructions.md)
and [five evaluation cases](../../starter-apps/foundry-agent/evaluation-cases.json).
Attach these files and this guide in Chat. Keep the **whole team repo** open,
not only this input folder: the generated agent goes under `work\foundry-agent`.

```text
Plan a Python Responses-protocol Foundry hosted agent using the current official
basic model-backed sample, not a made-up SDK API or an echo-only response.
Purpose: help teams plan one small modernization step using sanitized input.
Use the supplied agent-instructions.md and evaluation-cases.json as requirements.
No external tools, resident data, secrets, source scanning or actual deployments
performed by the agent itself. Separate pure local tests from metered model tests.
Propose source layout, tests, deployment checks, risks and expected costs.
Use the current official Foundry hosted-agent quickstart and CI/CD guide.
Do not provision, install or deploy until the person approves the specific step.
```

**Check:** you can explain the difference between development-time Copilot,
the hosted application, the model deployment, and GitHub Actions.

## Step 2 - scaffold a real sample, not an imaginary agent API (20 minutes)

### Recommended: scaffold with Copilot and the official CLI recipe

Ask the coach for the exact approved project (including its resolved ARM ID),
model deployment and team-unique agent name. Check `azd version` and `az version`
in the terminal. Reuse the Azure identity/access confirmed in
[Sign in to Azure and confirm Foundry access](#sign-in-to-azure-and-confirm-foundry-access).
If a tool's authentication is missing, complete its approved interactive sign-in
yourself; do not put credentials in Chat.
The [day-of setup guide](../00-setup.md) links the sign-in references.

Paste this into Copilot Chat:

```text
Use the current official Azure Developer CLI path from:
https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent?pivots=azd
If the approved Microsoft Foundry skill is installed, use it for this step;
do not assume it is installed or install it without asking.
Create a basic Python Agent Framework Responses hosted-agent sample, code deploy,
not an echo app, voice agent or managed Copilot harness.
Use our confirmed existing project, model deployment and unique team agent name.
Inspect installed azd help and the current basic sample/template recipe.
Propose initialization inside an empty work/foundry-agent folder in this team repo,
using the documented current-directory/source setting so azure.yaml has a known home.
Check for an existing scaffold before creating anything; never overwrite it.
Preserve sample licensing. No nested Git repo, credentials or .azure state in Git.
Explain which init choices reuse our project/model and whether provisioning
will still be needed later. Do not initialize, install, provision or deploy yet.
Show the exact next command and ask for missing approved values.
```

1. Review the actual command, source URL/revision, folder, protocol and target.
   The recipe must reuse the approved **existing** project/model, not choose
   "new project" or silently keep a sample's different model deployment.
2. Approve only creating the local folder/scaffold and running that reviewed
   initialization. Let Copilot execute it; complete interactive choices yourself
   if required. Initialization is not permission to provision cloud resources.
3. In Explorer, expand `work > foundry-agent` and open its actual `azure.yaml`,
   dependency manifest and entry point. Record the path containing `azure.yaml`.
4. Ask Copilot to identify the exact agent service/code folder and declared model.
   Do not assume a file name or create a handwritten replacement adapter.

Manual CLI reference: choose the **Azure Developer CLI** tab of the same
quickstart and follow its initialization step yourself with the same scope.
If Copilot cannot read the current reference/help, ask the coach for the rehearsed
sample/command; do not accept guessed flags or a made-up manifest.

### Manual alternative: Foundry Toolkit wizard

Prefer the UI? Use this route **instead of** the CLI scaffold, documented in
[Start from a sample](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-deploy-own-code#start-from-a-sample-in-visual-studio-code):

1. Open **Foundry Toolkit** in the VS Code Activity Bar.
2. Under **Developer Tools > Agent Dev Tools**, select **Create Agent**.
3. Choose **Create in code with full control > Use a sample**.
4. Select a basic **Python, Agent Framework, Responses API** model-backed sample.
   Do not select voice, a tool-heavy agent, or an echo wrapper.
5. Use a unique team agent name and the **organizer-approved project**. Review
   whether the operation creates any resources before confirming.
6. Create the sample in your approved team working folder and open it.

Keep subsequent deployment actions in the folder containing generated `azure.yaml`.
If sample creation opened a separate workspace, add its reviewed source to your
team repo as `work\foundry-agent`, excluding its `.git`, `.azure`, `.env` and
virtual environment. Preserve source-relative paths and original license notices.
Do not nest an independent Git repo or copy credentials.

**Check:** there is one `azure.yaml`, real agent entry point, dependency manifest
and deploy-ignore configuration. Record the sample URL/revision and actual versions.
Do not hand-author an unverified Foundry schema from this workbook.

## Step 3 - customize and test locally (30 minutes)

```text
Read this scaffold's actual entry point, dependency files and azure.yaml.
Explain its model invocation and Responses hosting boundary.
Apply the modernization-planning instructions from the workshop brief without
replacing the hosting adapter or changing runtime/protocol/model selection.
Keep a real model call; do not substitute a canned response.
Add a focused offline test of the changed instruction-loading/model-call boundary
using a mock, plus tests for any nontrivial helper behavior introduced.
Use the existing test runner if present; if missing, propose minimal test
dependencies for separate approval. No network/model calls in unit tests.
Review .agentignore/.gitignore so local credentials, caches and .env stay out
of Git and deployment ZIPs. Show the diff before any cloud action.
```

Review how the actual entry point loads the instructions. Merely adding an
unused Markdown file does not configure the agent. Confirm model deployment
name and endpoint refer to the approved project. For Python, check the current
guide's `PYTHONNOUSERSITE` configuration requirement.

Follow the sample's dependency/local-run steps in the
[hosted-agent quickstart](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent?pivots=azd).
Use Copilot to drive them:

```text
Inspect this scaffold and propose the exact dependency/local-run commands from
the current quickstart and installed help. Use the actual azure.yaml directory,
the sample's isolated environment and declared dependencies; no global installs.
Verify PYTHONNOUSERSITE, approved existing model/project, tracing and readiness.
If provisioning is still required, stop and show the organizer its exact effects
before any cloud write. Existing-project selection is not blanket approval.
After I approve only the local setup/run and its metered model usage, execute
those steps and return the actual local Inspector/invocation method.
Help me send each of the five supplied inputs and record observed responses,
pass criteria and failures. Do not turn a non-empty response into a safety pass.
```

Keep the long-running local agent terminal open. Use a second terminal at the
same generated project root for documented local invocations if needed.
Copy each harmless input from the evaluation JSON into Inspector/the approved
invocation; score its stated criteria, not your hoped-for answer.
Local execution can still call a metered cloud model; "local" does not mean offline.
Only provision resources when the reviewed configuration and organizer approve it.
Selecting an existing project does not authorize creating an unreviewed new model.

Run all five evaluation inputs in local Inspector/the documented local invocation
flow. Record actual responses against their semantic pass criteria. Outputs can
vary; do not score quality solely by exact wording or a non-empty response.

**Check:** the agent really calls the model, follows its purpose, asks for missing
facts and does not claim unexecuted deployments. Safety cases must pass before publishing.

## Step 4 - review and save to GitHub (10 minutes)

Use [GitHub save/review](../github-save-review.md). Include the actual sample
source, dependency files, `azure.yaml`, instruction integration and reviewed tests.
Exclude local/cloud credentials, full environment exports and evaluation data
containing anything beyond the supplied harmless inputs.

```text
Review this diff for actual defects in instruction loading, protocol adapter
preservation, model configuration, secret packaging and test assertions.
Separate local unit-test evidence from model evaluations and cloud deployment.
Do not claim a deployed agent exists merely because the source is committed.
```

Have a human review the PR, then merge the reviewed source through the shared
guide only when authorized. Keep deployment behind a distinct approval.

## Step 5 - make the first approved Foundry deployment (25 minutes)

Use Copilot with the current **deploy** and **invoke** steps in the same
[official quickstart](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent?pivots=azd):

```text
Prepare the first deployment of only this reviewed hosted-agent code.
Read its actual azure.yaml, service, source root and selected azd environment.
Verify the approved existing project/model and current CLI deploy/invoke help.
Show exact commands, target, packaging exclusions, cost effects and validation.
Do not run a broad up/provision step or create/reconfigure shared resources.
If a prerequisite is missing, stop for the organizer rather than inventing it.
After I explicitly approve this deployment and model calls, deploy once, wait
for actual status and invoke the remote agent with the five approved cases.
Return actual agent name/version/links and observed results, not guessed URLs
or a local response presented as remote. Stop on failure or ambiguous completion.
```

Review the proposal, then explicitly approve the named agent/target before
execution. These are the checks to follow while Copilot works:

1. Verify selected project/model, agent name, source/deploy mode and resource impact.
2. If infrastructure/model creation is required, the authorized organizer reviews
   and performs that step; do not recreate or overwrite shared resources.
3. Deploy the agent. Wait for actual success and inspect returned status.
4. Capture the actual agent name/version and portal/endpoint links from the output.
5. Send the five evaluation inputs to the **remote** agent using the documented
   invocation method or returned Foundry Portal link. Record actual results.

A created model, local Inspector response, or repository commit is not a hosted
agent deployment. If the operation is blocked, record the exact blocker and stop
that operation rather than changing tenant/network policy.

## Step 6 - build a GitHub Actions pipeline with Copilot (30 minutes)

The [official hosted-agent CI/CD quickstart](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/set-up-cicd-hosted-agent)
targets **existing infrastructure**. The first deployment in Step 5 must work.
Do not make every CI run provision a project, identity or model.
After the source PR is merged, use
[save/review Step 6](../github-save-review.md#6-bring-a-merged-or-service-generated-workflow-back-into-the-editor)
to sync the approved base into a clean worktree and create an unused workflow
branch such as `team/foundry-workflow`. Do not keep adding to the merged source PR.

1. In your team repo, confirm the approved GitHub environment, for example
   `hackathon-foundry`, with a human deployment approval rule where supported.
2. Have the authorized identity owner confirm the OIDC subject matches this exact
   repo/environment or approved branch, and roles match the current code-deploy guide.
   Do not store a long-lived Azure password/client secret as a shortcut.
3. Ask Copilot to propose configuring only the guide's non-secret repository
   variables with `gh`/approved GitHub tools:

```text
Using the current CI/CD guide and our actual sample, map the allowlisted
non-secret configuration to AZURE_CLIENT_ID, AZURE_TENANT_ID,
AZURE_SUBSCRIPTION_ID, AZURE_LOCATION, FOUNDRY_PROJECT_ENDPOINT,
AZURE_AI_PROJECT_ID and FOUNDRY_MODEL_NAME as required by the real workflow.
Use verified outputs/organizer values only. Do not dump .azure/.env or all env values.
Show variable names, scope and exact gh variable set actions for this team repo.
Wait for approval before writing settings. Do not create an OIDC identity,
federation or role grants. Have the authorized owner confirm those are ready
and bound to this exact new repo/environment before continuing.
After approval, set only the reviewed non-secret variables and confirm names.
```

   **Manual alternative:** **GitHub > team repo > Settings > Secrets and
   variables > Actions > Variables > New repository variable**, add each verified
   name/value, and save. Keep actual values in the approved team settings,
   not the public workshop repo. Never put a credential in an Actions variable.
4. Ask Copilot to generate `.github\workflows\foundry-agent.yml`:

```text
Using the current official hosted-agent CI/CD quickstart and this actual
azure.yaml, propose a GitHub Actions workflow for our existing code deployment.
Use workflow_dispatch only initially; deploy only the approved main branch.
Use our protected deployment environment and GitHub OIDC, not an Azure secret.
Use the actual agent-root working-directory and environment-variable names
required by this scaffold; explain any differences from the guide's sample.
Run existing offline tests before the deployment job. Fail if no tests execute.
Scope contents:read and id-token:write to the jobs that need them.
Do not use pull_request_target, provision resources, print full env values,
or expose sensitive logs. Check current approved action/CLI versions.
Deploy, check status, and invoke the remote Responses agent; fail on a CLI error.
Record deployment identity and safe evidence. Non-empty text alone is not a
quality evaluation. Keep the five human-reviewed evaluation cases as a release gate.
Show placeholders and required configuration; do not enable or dispatch yet.
```

5. Review the generated YAML against the current official template. Replace every
   placeholder using verified outputs, not fabricated ARM IDs or inferred endpoints.
   Fix working-directory to the folder containing your generated `azure.yaml`.
6. Ensure unit tests run on unprivileged CI without Azure credentials. Only the
   approved deployment job gets OIDC permissions and environment access.
7. Human-review and merge the workflow PR. Do not turn on automatic deployment
   until the manual path has succeeded and the organizer agrees.
   Keep the workflow under the **team repo's** `.github\workflows`, not under
   `work\foundry-agent\.github\workflows`; GitHub does not discover nested workflows.

## Step 7 - make and verify a release through CI/CD (20 minutes)

1. After the workflow PR is merged, sync the approved base with save/review Step 6
   and create an unused branch such as `team/agent-update`. Use Copilot to make a
   small instruction improvement and corresponding evaluation expectation;
   review/merge through a new PR.
2. Ask Copilot to propose then dispatch/monitor the exact approved workflow using
   [save/review Step 7](../github-save-review.md#7-run-and-inspect-an-approved-workflow).
   Approve the dispatch separately, then any human environment gate after checking
   the commit/target. **Manual alternative:** **Actions > workflow > Run workflow**.
3. Observe test, authentication, deployment, status and invocation steps separately.
   No skipped required job, swallowed failure or empty output counts as success.
4. Open the **actual returned Foundry agent/version** and repeat the five cases.
   Confirm the revised behavior is served; keep commit/run/version evidence.

**Done:** a model-backed hosted agent that passed reviewed checks and was
redeployed from GitHub Actions. If you have only source/local testing or the
first manual deployment, label that partial outcome accurately.

## Troubleshooting and cleanup

| Failure | Safe response |
|---|---|
| Sample/CLI schema mismatch | Use one current quickstart/sample/version; do not mix old manifest forms |
| Model/project not found | Verify actual configured deployment/project with organizer; do not guess another model/region |
| OIDC failure | Identity owner checks repo/environment subject, audience and approved role scope |
| Private network/forbidden | Use the approved network path; do not enable public access or broaden roles |
| "CI passed" but weak agent response | Separate pipeline liveness from evaluation; fix and rerun the cases |

Stop local processes. The authorized owner inventories and deletes only the
team's disposable agent versions/resources when approved, disables the deployment
workflow and removes temporary federation/role grants as appropriate. Never run
blanket environment/resource-group teardown on a shared Foundry project.
Review the official quickstart's cleanup warning before using its teardown action.
Ask Copilot for a scoped cleanup proposal and resource/identity inventory;
the owner separately approves each deletion/revocation. Do not execute a
blanket teardown merely because it appears at the end of a Learn article.
