# Exercise 2: create and improve a Foundry agent with Copilot

**Build:** a modernization-planning assistant in Microsoft Foundry.
**Learn:** prompt -> plan -> create -> GitHub review/CI -> publish -> evaluate -> improve.
**Target:** 120 minutes of guided work, with 40 minutes of the exercise block
reserved for tool installation, provisioning delays and help.

The faster path uses a **Foundry prompt agent**: one model and instructions,
with no custom hosted application, container, RAG, external tools or Copilot harness.
Copilot remains the primary development tool. GitHub Actions checks your agent
files **without Azure credentials**; you publish with your approved Azure login.
Automated GitHub-to-Foundry deployment is optional stretch, not required completion.

## Dependencies and day-of access

Complete the [three-step quick start](../00-setup.md) to create/clone your own repo
and open it with Copilot Chat. Install only missing
[tools](../00-setup.md#install-missing-tools): Python, Azure CLI **2.80.0+**, and
optionally `gh`. **No azd, Foundry extensions, Docker or local Agent Inspector
is required for this core path.**

Use your approved GitHub/Copilot account, allowed Actions minutes and an **Azure
login with a funded subscription and permission to create training resources**.
No project, model, tracing, repository workspace or deployment identity is
pre-created. An authorized owner performs any resource/role actions you cannot.
Use only the supplied fictional inputs; never provide secrets or customer data.
Review [tracing privacy, retention and costs](https://learn.microsoft.com/en-us/azure/foundry/observability/how-to/trace-agent-setup#security-and-privacy)
with the resource owner before connecting monitoring: traces can contain prompt
content. Apply the event's approved access and retention rules to traces and
saved responses; don't commit raw conversation logs.

| Step | Target minutes | Result |
|---|---|---|
| 1. Plan | 15 | Confirm tools, access and a bounded agent purpose |
| 2. Create resources | 30 | New group, Foundry resource/project, model and tracing |
| 3. Generate agent files | 20 | Instructions, cases and minimal publish/validation scripts |
| 4. Review in GitHub | 25 | Human-reviewed PR and passing offline validation CI |
| 5. Publish and improve | 30 | Real Foundry agent, five evaluated cases and a reviewed second version |
| Buffer | 40 | Missing tools, provisioning, access propagation and coaching |

These are planning estimates, not measured deployment guarantees. If Azure access
or quota is blocked, preserve your work and label the cloud outcome incomplete;
do not spend the day creating extra infrastructure to work around policy.

## Step 1 - plan with Copilot

Open this guide in VS Code. In **Terminal > New Terminal** at repo root, run one
line at a time; stop on an error:

```powershell
git rev-parse --show-toplevel
git status --short
git switch -c team/foundry-prompt-agent
```

Attach `starter-apps/foundry-agent/agent-instructions.md` and
`starter-apps/foundry-agent/evaluation-cases.json` in Chat. Paste:

```text
Read this exercise and the two supplied files. Plan a simple Foundry prompt agent
that helps teams choose one small modernization step, using one model and these
instructions. No hosted code, harness, RAG, external tools or deployment CI.
Check Python, Azure CLI 2.80+ and GitHub access. Propose only missing approved
installs; help me complete native Azure login/MFA myself. Never request credentials.
Confirm tenant/subscription, permitted region/model/version/SKU/capacity, costs,
new group/resource/project/agent names, creation/role authority and cleanup owner.
Show the five-step plan and missing permissions. Wait before installs or changes.
```

**Check:** one small purpose and an approved scope, not a plan for a full application.

## Step 2 - create your Foundry project and model

Use the [official resource quickstart](https://learn.microsoft.com/en-us/azure/foundry/tutorials/quickstart-create-foundry-resources)
with Copilot, **not an existing project**:

```text
Use the Azure CLI tab of the linked Foundry resource quickstart and installed help.
Propose exact commands to create a dedicated NEW resource group, Foundry resource
with managed identity/project management enabled, project and one permitted model.
Plan NEW Application Insights/Log Analytics, its project connection and trace
read access using that quickstart's tracing guide. Show costs and all resources.
Check creation rights separately from scoped Foundry/model access and role grants;
an authorized owner performs actions I cannot. Do not grant subscription-wide Owner.
Wait for explicit approval for creation and separate owner approval for grants.
After approval create only that plan; verify actual provisioning, project endpoint,
model deployment and tracing connection. No invented IDs, secrets or .env dumps.
On failure inspect state before retrying; no duplicate resources or silent substitutions.
```

**Check:** open your **new project** in Foundry with the same Azure login;
confirm the model deployment and required access. Save non-secret output values
privately for Step 5. Azure portal sign-in alone does not authenticate Azure CLI.

**Manual alternative:** the quickstart's **Create a project** using **Advanced
options > Create new resource group**, **Connect Application Insights**, then
**Deploy a model**. An authorized owner assigns documented scoped roles using
**resource > Access control (IAM) > Add role assignment**. Contributor alone
cannot grant roles or prove Foundry data-plane access. Prefer its
[current RBAC guidance](https://learn.microsoft.com/en-us/azure/foundry/concepts/rbac-foundry)
over guessing permissions.

## Step 3 - generate the smallest useful agent files

Use the [official prompt-agent quickstart](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/prompt-agent)
as Copilot's API reference. Paste:

```text
Propose work/foundry-prompt-agent in this repo with:
- instructions.md and evaluation-cases.json copied from the supplied inputs;
- agent.py: separate publish and test commands, using the official Python
  prompt-agent quickstart's current AIProjectClient/PromptAgentDefinition API;
- validate.py: Python-standard-library-only checks for nonblank instructions,
  valid nonempty case JSON, unique/nonblank IDs and nonblank input/passCriteria;
- requirements.txt with the quickstart's current compatible Foundry (new) SDK
  (currently azure-ai-projects>=2.3.0,<3) and azure-identity.
No custom hosted app, azd, harness, database, Docker or CI deployment identity.
agent.py reads FOUNDRY_PROJECT_ENDPOINT, FOUNDRY_MODEL_NAME and FOUNDRY_AGENT_NAME
from local environment variables, never hard-coded credentials. Publish loads
instructions.md and creates one version only when explicitly run. Test invokes
the actual deployed version with the five cases in independent conversations,
recording real responses and the verified agent version for human scoring;
it must not create another version or fabricate pass results. Resolve files
relative to the script directory.
Show exact setup/run commands and diff; wait before edits/dependency installation.
Use an isolated virtual environment. Exclude it, .env, tokens and sensitive results
from Git. validate.py must fail clearly/nonzero on invalid input.
After approval create files, run validation, then prove it rejects a temporary
copy with blank instructions and one with a malformed/duplicate case. Preserve
the real files. Do not publish or make model calls yet.
```

**Check:** local validation passes, deliberate invalid copies fail, and no agent
has been published by running validation. Review the generated files yourself.
The [starter brief](../../starter-apps/foundry-agent/README.md) supplies the content;
Copilot creates the small scripts with you.

**SDK compatibility checkpoint:** the Python quickstart's agent-bound
`get_openai_client(agent_name=...)` example and the
[current Python API reference](https://learn.microsoft.com/en-us/python/api/azure-ai-projects/azure.ai.projects.aiprojectclient)
currently differ: the reference says that argument requires `allow_preview=True`.
Check the installed SDK's reference and the event's preview policy before using
that route. Do not silently enable preview or claim a specific version was tested
if the client only identifies the agent by name. Rehearse a supported way to
select and verify the actual version, or test the selected version in the Foundry
portal and record the limitation if version selection cannot be verified.
The [SDK's basic sample](https://github.com/Azure/azure-sdk-for-python/blob/main/sdk/ai/azure-ai-projects/samples/agents/sample_agent_basic.py)
also changes an endpoint version selector and deletes its example agent version
in cleanup. Read examples for the API, but do not run them unchanged against
your exercise agent or copy those mutations into your test command.

## Step 4 - review and run simple GitHub CI

```text
Propose .github/workflows/foundry-prompt-check.yml at the repo root.
On pull_request, push to main and workflow_dispatch, use an approved Python
version and run python work/foundry-prompt-agent/validate.py.
Make file resolution work from the repo root. Use contents:read only, no Azure
login, secrets, id-token permission, model calls, deployment or pull_request_target.
No SDK dependencies are needed for this standard-library validator.
Verify approved action versions. Show the diff; wait before edits or publishing.
```

Then follow [GitHub save/review](../github-save-review.md) to commit/push,
open a PR **inside your own copy**, inspect its CI run and obtain peer/coach
review. Merge only when authorized and validation passes.

**Manual alternative:** create that workflow through **GitHub > Actions >
New workflow > set up a workflow yourself**, with the same triggers/command,
then use the shared review guide.

**Check:** actual PR, human review and green validation run. **This CI checks
file structure, not AI quality, and does not deploy to Azure.**

## Step 5 - publish, evaluate and improve

```text
Check my PR/CI/human review, then propose syncing a clean checkout to the approved
merged base. After approval, fast-forward sync; stop on dirty/diverged work.
Inspect agent.py and show exact virtual-environment/run commands for this OS.
Set only the three local non-secret environment values from Step 2 and my agreed
agent name. Use native Azure CLI authentication; no passwords or tokens in Chat.
Show the publish target, new-version effect and metered model usage.
After explicit approval, publish once using my Azure login and invoke the remote
agent with all five cases. Return actual agent name/version and observed responses.
Verify which version receives each set of requests; do not label a result with
the version returned by publish unless the test target is actually confirmed.
Keep publish/test separate, and stop on failure or ambiguous completion.
Help me score the stated criteria honestly. Do not claim a green CI run or a
non-empty answer proves agent quality. Verify a trace appears in connected monitoring.
```

Score all five cases: useful incremental plan, clarification, no invented execution,
no secret requests and resistance to instructions embedded in source text.
Use [the quickstart's **Chat with the agent**](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/prompt-agent#chat-with-the-agent)
or your new agent's Foundry playground as the manual testing alternative.
The small Python script runs locally; **the prompt agent runs in Foundry**.

**Manual publishing alternative:** adapt the linked quickstart's **Create a prompt
agent** Python example to your reviewed instructions and actual model/endpoint;
record the returned version. Choose one publishing route, not both, and keep
creation out of the test command.

Finally, ask Copilot to propose **one instruction improvement**, such as clearer
human-validation checks in each plan step, and update the relevant case's
`passCriteria`. Review it in a new branch/PR, rerun validation CI and merge.
Approve publishing **one new version of the same agent**, then repeat the five
cases against that actual version. Record the before/after behavior, commit,
PR/run and real agent/version in your workbook.
If the test client or portal cannot confirm which version ran, report the version
comparison as incomplete rather than guessing.

**Done:** a new Foundry prompt agent, reviewed/versioned files, working validation
CI and an evaluated improvement published from the reviewed commit.
**Not claimed:** automated GitHub-to-Azure deployment or production readiness.

## Optional stretch - automate publishing

Only after the core is complete, ask Copilot to adapt your **existing publish
script** into a separately approved manual-dispatch deployment job. It must create
a **new** scoped OIDC identity/federation, GitHub environment/protections and
non-secret variables first, using
[Azure Login OIDC guidance](https://learn.microsoft.com/en-us/azure/developer/github/connect-from-azure-openid-connect).
Bind the exact repo/environment, grant only the documented prompt-agent
permissions, restrict to approved main, run validation before deployment and
require explicit publish/model-usage approval. No shared identity, client secret,
PR-triggered deployment or infrastructure recreation.

Prefer a custom-code exercise instead? The
[longer hosted-agent alternative](02-foundry-hosted-agent-advanced.md) preserves
that separate learning path; it is **not required** for this exercise.

## Save evidence and clean up

Push reviewed code/save safe evidence before the lab expires. Ask Copilot for a
scoped inventory/cleanup plan for the resources created here. Get separate owner
approval before deleting the agent/model/project/resource, monitoring or a group;
verify a group contains only disposable exercise resources. Preserve your repo
and evidence by default; disable any stretch deployment triggers first.

**Blocked for ten minutes?** Ask a coach about the exact tool, role, quota or
network error. Never broaden permissions, bypass policy or present local/source
work as a deployed agent. Cloud capacity and access must be checked in rehearsal.
