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
and GitHub OIDC identity setup rehearsed by organizers. **Attendees do not do
advance setup.** Complete the [day-of check](../00-setup.md) on your work laptop
or assigned lab session, and have a coach confirm the target is ready.
Otherwise choose a different path or
record a partial local result. Creating identity, resolving model quota and
learning Azure administration from scratch are not hidden day-of steps.

Have the organizer confirm:

| Required item | Confirm in your selected environment with a coach |
|---|---|
| GitHub Copilot + writable team repo/Actions | Editor interaction and PR creation work |
| VS Code and approved Foundry tooling | Current Foundry Toolkit or azd/Foundry extension installed through approved channels |
| Python for chosen sample | Runtime matches the current sample; current code-first guide specifies Python 3.13+ |
| Foundry project and model deployment | Exact approved project, endpoint and model deployment confirmed; no guessed region/model |
| Hosted-agent access and network | Roles, preview approval where applicable, quota/capacity and target-cloud support validated |
| Tracing | Required Application Insights connection and trace-reading access checked |
| CI deployment identity | Environment-scoped GitHub OIDC federation and project-scoped roles approved |
| Cost and cleanup | Owner, resource boundary, budget/usage review and deletion responsibilities recorded |

The lab supplies tools for the offered sample, but installed tools alone do not
grant model/project or CI deployment access. On a work laptop, the same software,
network and identity requirements apply. Use the organizer-assigned project
where supplied; a personal Azure subscription is not required in that case.
The public sample, supplied instructions and five harmless evaluation inputs
are the complete exercise content. No customer files, agency data or private
knowledge base is needed in either environment.

Do not ask every attendee for tenant-wide Owner access. Have an authorized
organizer prepare project/identity resources using the
[current permissions guidance](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent#prerequisites).
Use the documented role requirements for the actual deploy mode; never broaden
access to fix a workshop error.

## Step 1 - plan the agent with Copilot (25 minutes)

Open [agent instructions](../../starter-apps/foundry-agent/agent-instructions.md)
and [five evaluation cases](../../starter-apps/foundry-agent/evaluation-cases.json).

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

Use one route, not both. The organizer should rehearse a specific sample/version.

**Recommended VS Code route**, documented in
[Start from a sample](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-deploy-own-code#start-from-a-sample-in-visual-studio-code):

1. Open **Foundry Toolkit** in the VS Code Activity Bar.
2. Under **Developer Tools > Agent Dev Tools**, select **Create Agent**.
3. Choose **Create in code with full control > Use a sample**.
4. Select a basic **Python, Agent Framework, Responses API** model-backed sample.
   Do not select voice, a tool-heavy agent, or an echo wrapper.
5. Use a unique team agent name and the **organizer-approved project**. Review
   whether the operation creates any resources before confirming.
6. Create the sample in your approved team working folder and open it.

**CLI alternative:** use the **Azure Developer CLI** tab of
[Deploy your first hosted agent](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent?pivots=azd).
Copy its current initialization command for the basic Python Responses sample,
using your approved project/model selection. Do not mix older manifest syntax,
an SDK-only recipe and a different protocol.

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
Add focused offline tests for any pure helper/configuration logic you introduce,
using the sample's existing test runner if present. No network in unit tests.
Review .agentignore/.gitignore so local credentials, caches and .env stay out
of Git and deployment ZIPs. Show the diff before any cloud action.
```

Review how the actual entry point loads the instructions. Merely adding an
unused Markdown file does not configure the agent. Confirm model deployment
name and endpoint refer to the approved project. For Python, check the current
guide's `PYTHONNOUSERSITE` configuration requirement.

Follow the sample's dependency/local-run steps in the
[hosted-agent quickstart](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent?pivots=azd).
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

Have a human approve the PR. Keep deployment behind a distinct approval.

## Step 5 - make the first approved Foundry deployment (25 minutes)

Use the current **deploy** and **invoke** steps in the same
[official quickstart](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent?pivots=azd).
Ask Copilot to explain the generated configuration and propose the exact next
command from that guide; review it before execution.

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

1. In your team repo, confirm the approved GitHub environment, for example
   `hackathon-foundry`, with a human deployment approval rule where supported.
2. Have the authorized identity owner confirm the OIDC subject matches this exact
   repo/environment or approved branch, and roles match the current code-deploy guide.
   Do not store a long-lived Azure password/client secret as a shortcut.
3. In **Settings > Secrets and variables > Actions**, configure the guide's
   non-secret variables: client ID, tenant ID, subscription ID, location, project
   endpoint, project ARM ID and model deployment name. Keep actual values within
   the approved team repo/settings, not the public workshop repo.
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

## Step 7 - make and verify a release through CI/CD (20 minutes)

1. Use Copilot to make a small instruction improvement. Add a corresponding
   evaluation expectation; review/merge through a PR.
2. Open **Actions > your Foundry workflow > Run workflow** on the approved branch.
   Approve its deployment environment only after checking the commit and target.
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
