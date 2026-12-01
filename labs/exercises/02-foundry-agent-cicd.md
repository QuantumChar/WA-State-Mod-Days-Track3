[Workshop home](../../README.md) / [All exercises](../README.md) / **Exercise 2**

# Exercise 2: create and improve a Foundry agent with Copilot

> [!NOTE]
> **Path 2 | AI + GitHub CI**
>
> - **Build:** a modernization-planning assistant in Microsoft Foundry.
> - **Learn:** plan -> author/review -> validate in GitHub -> create/test/version in Foundry.
> - **Estimate:** 120 minutes of guided work, plus a suggested 40-minute buffer
>   for tool installation, provisioning delays and help.

This is a small **Foundry prompt agent**: one model and instructions. GitHub
Copilot helps draft and improve the instructions, evaluation cases and a
file-checking script. GitHub Actions checks those files **without Azure
credentials**. The Microsoft Foundry Toolkit for VS Code creates, tests and
versions the real agent. No custom hosted application, Python SDK integration,
Copilot harness, tracing setup or automated Azure deployment is required.

## Dependencies and day-of access

Complete the [three-step quick start](../00-setup.md) and check the
[quick glossary](../00-setup.md#quick-glossary). This path needs:

- VS Code, Git, GitHub Copilot and access to GitHub Actions in your individual repo.
- Python 3 for the local file validator and its GitHub Actions check.
- Microsoft Foundry Toolkit for VS Code and its required .NET runtime.
- An Azure login, an approved subscription, permission to create a new Foundry
  project/model deployment, and available model quota.

Install only missing tools using [the setup guide](../00-setup.md#install-missing-tools)
and Microsoft's [Foundry Toolkit installation instructions](https://learn.microsoft.com/en-us/azure/foundry/how-to/develop/install-foundry-toolkit-visual-studio-code).
No Azure CLI, `azd`, Docker, SDK packages, Application Insights, trace access or
CI deployment identity is needed for the core. Ask an authorized owner to
perform any restricted creation or role assignment. Never share credentials.

There is no pre-created repository/workspace, resource group, Foundry project,
model deployment or agent. Use only the supplied fictional inputs; never provide
secrets or customer data. Model requests can incur cost. Confirm the selected
model's cost, region, quota and event policy before deployment. Traces and
Application Insights are optional and outside this exercise; do not enable them
for this path. Use only approved fictional test prompts in the Foundry Playground.

| Step | Target minutes | Result |
|---|---:|---|
| 1. Plan | 15 | Confirm the tools, access and bounded agent purpose |
| 2. Create resources | 30 | New resource group/project and model deployment |
| 3. Prepare the source and checks | 20 | Copilot-reviewed instructions, cases and validator |
| 4. Review in GitHub | 20 | Human-reviewed PR and passing offline CI |
| 5. Create, evaluate and improve | 35 | Real agent, five tested cases and reviewed second version |
| Buffer | 40 | Missing tools, provisioning, access propagation and coaching |

These are planning estimates, not measured deployment guarantees. If Azure
access or quota is blocked, preserve your work and label the cloud outcome
incomplete; do not create extra infrastructure to work around policy.

## Step 1 - plan with Copilot

Open this guide in VS Code. In **Terminal > New Terminal** at the repository
root, run one line at a time; stop on an error:

```powershell
git rev-parse --show-toplevel
git status --short
git switch -c team/foundry-prompt-agent
```

Attach `starter-apps/foundry-agent/agent-instructions.md` and
`starter-apps/foundry-agent/evaluation-cases.json` in Chat. Paste:

```text
Read this exercise and the two supplied files. Help me create a small
modernization-planning prompt agent using one Foundry model and instructions.
Use the Microsoft Foundry Toolkit for VS Code for creating, testing and saving
agent versions. Use GitHub Copilot to review the instructions, cases and a
standard-library Python validator. GitHub Actions validates files only.
Check the required tools, GitHub Actions access and Azure access. Confirm the
new resource group/project/model names, permitted region/model/quota, estimated
cost, creation permissions and cleanup owner. Do not ask for credentials.
Show the steps and missing permissions. Wait before any installation or change.
```

**Check:** the plan stays within one model and instructions; it does not add
custom hosting, RAG, external tools, trace setup or deployment automation.

## Step 2 - create a new Foundry project and model

Use the **Foundry Toolkit** you installed and your approved Azure login. Follow
Microsoft's [Toolkit project setup guide](https://learn.microsoft.com/en-us/azure/foundry/how-to/develop/set-up-foundry-project-visual-studio-code)
if a screen differs.

1. In VS Code's Activity Bar, select **Azure**. In **Azure Resources**, select
   **Sign in to Azure** and complete sign-in yourself. Under **Accounts &
   Tenants**, select the account/tenant for the event; under **Resources**,
   confirm the approved subscription is visible.
2. Select **Foundry Toolkit** in the Activity Bar. Under **My Resources**,
   select **Set Foundry Project > Create project**.
3. Select the approved subscription. Choose **Create new resource group**,
   enter an event-approved group name and location, then enter a unique project
   name. The Toolkit creates the Foundry account and project and sets it as the
   default. Wait for the success notification and confirm the project appears
   under **My Resources**. The Toolkit uses basic default settings; if event policy
   requires custom networking/security settings or doesn't allow these defaults,
   stop and ask the authorized owner for the approved creation route.
4. Open [Microsoft Foundry](https://ai.azure.com/nextgen), open this new project,
   and make sure **New Foundry** is on. Go to **Build > Catalog > Model Catalog**.
   Choose a model allowed by your event, review its price/quota and deployment
   settings, and select **Deploy**. Do not copy a model or region from another
   attendee's setup.
5. Confirm the project and model deployment appear. If creation, deployment or
   access fails, stop and ask the authorized owner. Do not silently substitute
   another project or model. The owner can check the documented
   [Foundry roles](https://learn.microsoft.com/en-us/azure/foundry/concepts/rbac-foundry)
   at the narrowest applicable scope; Azure sign-in alone does not grant
   project/model permissions.

**Check:** you can open the project and see its model deployment. Record the
project and deployment names in your private workbook, not in public source,
Chat prompts or committed files. If provisioning or access fails, stop and ask
the owner; do not silently substitute another project or model.

## Step 3 - prepare the source files with Copilot

Open the two supplied files in `starter-apps/foundry-agent/` and ask Copilot:

```text
Review agent-instructions.md and evaluation-cases.json for this exercise.
Suggest only improvements that help a modernization-planning assistant produce
incremental, evidence-based plans, ask useful questions, protect sensitive data
and avoid claiming unverified work. Preserve the fictional examples and the
five distinct evaluation purposes. Do not add tools, hosting, trace setup or
claims of compliance. Explain each proposed change and wait for my review.

Now propose `starter-apps/foundry-agent/validate.py`, a small Python 3 validator
using only the standard library. It must check that agent-instructions.md is
nonempty and evaluation-cases.json is valid JSON with five cases, unique
nonempty IDs, nonempty input and passCriteria fields. Resolve both paths
relative to the validator file. Report actionable errors and exit nonzero on
invalid input. Do not call Foundry or make model requests.
Show the exact files and diff; wait before editing.
```

Review the suggested changes against the supplied starter brief and the safety
boundary. Approve only changes you understand. Run the validator locally and
confirm it reports success for the supplied files. From the repository root in
PowerShell, run:

```powershell
python .\starter-apps\foundry-agent\validate.py
```

**Check:** instructions and cases are readable, all five case IDs are unique,
and validation makes no Azure calls. The validator checks file structure only;
it cannot score an agent response.

## Step 4 - review the files and run GitHub CI

Ask Copilot to add a small workflow under `.github/workflows/`:

```text
Propose .github/workflows/foundry-prompt-check.yml for this repository.
Run on pull_request, push to the default branch and manual workflow_dispatch.
Use the organization-approved current checkout and Python setup actions, and
run `python starter-apps/foundry-agent/validate.py`.
Use contents:read only. Do not add Azure login, secrets, id-token permission,
model calls, deployment or pull_request_target. Show the complete workflow and
explain each step. Wait for review before creating or enabling it.
```

Before committing, confirm the workflow has the requested triggers,
`permissions: contents: read`, approved checkout/Python actions and the exact
validator command. It must not request Azure secrets or deploy anything.
Follow the [GitHub save/review](../github-save-review.md) guide to commit and
push your branch, open a PR **inside your own repository copy**, ask a person
to review it, and inspect the real Actions run. Merge only when authorized and
validation passes.

**Check:** the PR contains the reviewed instructions/cases, validator and
workflow, and the workflow actually runs successfully. A green check proves file
validation, not agent quality or Azure deployment.

## Step 5 - create, evaluate and improve the agent

The Toolkit should still be signed in with the project from Step 2 set as its
default. Under **My Resources**, confirm it is the project you just created.
If the Toolkit doesn't show the project/model, stop and ask the authorized
owner to verify access rather than trying another project.

### Create version 1 and test it

1. In the **Foundry Toolkit** view, select **Developer Tools > Build > Create
   Agent**, then **Build an agent**.
2. Enter a unique agent name, select the model deployment created in Step 2,
   and copy the reviewed contents of
   `starter-apps/foundry-agent/agent-instructions.md` into **Instructions**.
3. Select **Save to Foundry**. This saves the first Foundry agent version; it
   does not publish an application endpoint.
4. Open **Playground**. Run each of the five cases in
   `evaluation-cases.json` in a fresh conversation. Use **Clear all messages**
   before each case. Record the selected agent version and what actually
   happened; compare each answer to its `passCriteria` yourself.

The five checks cover an incremental plan, clarification when context is
missing, no fabricated execution, no requests for secrets, and treating hostile
text in source material as data. Do not paste customer or production information.

### Improve the reviewed prompt and create version 2

Ask Copilot to propose one improvement based on the observed results—for
example, making the plan's human validation evidence more explicit. Update the
instructions and the relevant case's `passCriteria` in a new branch. After the
first PR is merged and your working tree is clean, run:

```powershell
git switch main
git pull --ff-only
git switch -c team/foundry-prompt-improvement
```

Ask Copilot to explain its change, then run the validator. Follow
[GitHub save/review](../github-save-review.md) to commit/push the branch and
open a second PR. Obtain human review and confirm its CI check passes before
merging.

After the second PR is merged, sync your local copy with the merged branch
before copying the updated file into Foundry Toolkit. From a clean working tree,
run:

```powershell
git switch main
git pull --ff-only
```

Stop if Git reports local changes or the branches cannot fast-forward; ask a
coach to help rather than discarding work. In the Toolkit, open the same saved
agent, replace its instructions with the reviewed merged version, and select
**Save to Foundry** again. Foundry saves this as a new, immutable version.
Select the new version and repeat all five
cases in fresh Playground conversations. Record the actual version, observations
and differences in your workbook. Do not label results with a version unless
you verified that version in the Toolkit.

**Done:** a new Foundry prompt agent, reviewed source files, a passing offline
GitHub validation workflow, five observed test cases and a reviewed second
agent version.
**Not claimed:** automated GitHub-to-Azure deployment, production readiness,
or an empirical guarantee that every attendee can complete cloud provisioning
within the target time.

## Optional stretch - monitoring or deployment automation

Tracing, Application Insights, OIDC deployment automation and the
[hosted-agent alternative](02-foundry-hosted-agent-advanced.md) are outside the
core. Only add them with separate time, event approval, cost/access review and
rehearsal. Traces can contain prompts and responses; follow the event's privacy,
access and retention requirements before enabling them.

## Save evidence and clean up

Push reviewed code and save safe evidence before the lab expires. Ask Copilot
for a scoped inventory/cleanup plan for the resources created here. Get separate
owner approval before deleting the agent, model deployment, project, resource
group or any monitoring resource; verify a group contains only disposable
exercise resources. Preserve your repo and evidence by default.

**Blocked for ten minutes?** Ask a coach about the exact tool, role, quota or
network error. Never broaden permissions, bypass policy or present local/source
work as a deployed agent. Cloud capacity and access must be checked in rehearsal.

---

[All exercises](../README.md) | [Day-of setup](../00-setup.md) | [Team workbook](../../templates/team-workbook.md) | [Workshop home](../../README.md)
