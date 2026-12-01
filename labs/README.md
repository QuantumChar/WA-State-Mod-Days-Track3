[Workshop home](../README.md) / **Participant guide**

# Start here: choose one Copilot-led exercise

> [!NOTE]
> **Choose one independent path at the event.** No advance preparation,
> application or customer data is required. Use your approved **work laptop
> or provided lab environment**.

This repo supplies .NET and website starters plus a Foundry agent brief and
evaluation cases. Public/sample content and fictional fixtures work without
files from your laptop, including in the lab. The paths are alternatives, not
prerequisites for one another.
New to Git or cloud terms? See the [quick glossary](00-setup.md#quick-glossary).

## Which path fits me?

### [1. Public data -> Azure website](exercises/01-public-data-website.md)

- **Best fit:** beginner-intermediate web builders learning plan/code/review/publish.
- **Outcome:** public-data HTML site, reviewed GitHub changes and an Azure HTTPS URL.
- **Tools and access:** Azure CLI for the Copilot route; approved Static Web Apps/GitHub
  integration, PowerShell 7 and local static server.

### [2. Foundry agent + GitHub review/CI](exercises/02-foundry-agent-cicd.md)

- **Best fit:** a focused AI/DevOps introduction; 120-minute core + 40-minute buffer.
- **Outcome:** new project/model, prompt agent, reviewed files, offline CI and evaluated second version.
- **Tools and access:** Python validator, Foundry Toolkit for VS Code/.NET runtime,
  Actions access and authorized Azure creation/model quota; no custom hosting or CI identity.

### [3. Legacy .NET -> .NET 10](exercises/03-dotnet-upgrade.md)

- **Best fit:** .NET teams learning specialized upgrade tooling.
- **Outcome:** upgrade assessment/plan, changed app/tests, behavior evidence and reviewed PR.
- **Tools and access:** approved .NET 8 baseline + .NET 10 target, **GitHub Copilot upgrade**.

### [4. Washington public-service prototypes](https://github.com/QuantumChar/ai-hackathon-use-cases/blob/main/WA-STATE-LAB.md)

- **Best fit:** teams exploring one of seven local training examples with Copilot.
- **Outcome:** reviewed mock improvement, tests and PR in your own fork.
- **Tools and access:** public fork; Python 3.14 and approved package feed for six paths,
  or .NET 10 SDK for the .NET path.

**New to the tools and approved for Azure?** Choose 1.
**No Azure access?** Choose 4, or 3 if its .NET training runtime is approved.
**Want Foundry?** Choose 2 after checking Azure creation/model access.
Deployment automation and custom hosted code are optional, not core requirements.
A local-only/walkthrough fallback is useful learning but not a completed cloud deployment.

## Get started

For paths 1-3, follow the **[three-step quick start](00-setup.md)**:
create your own repository from the public template, clone/open it with your
guide and Chat, and paste one readiness prompt. No repo, workspace or Azure
resource is pre-created; install missing tools and create path resources as directed.
Your individual copy is the **team repo** mentioned in the guides. Keep PRs and
Actions inside it, not the shared source. Expand help only if needed; a coach
handles access/tooling blockers.

For path 4, follow the linked WA exercise instead: create your own fork of its
separate repository and clone it. Public forks are public; use only safe sample data.
Then follow **only your chosen exercise's Step 1 onward**. Use the
[team workbook](../templates/team-workbook.md) when recording results.

Your organizer will set the schedule and allow time for your exercise,
[adoption decisions](04-adopt.md), demo preparation and sharing.
Setup/access confirmation starts at the event, not before attendance.
Cold-start installs, provisioning and access propagation take time; the Foundry
core suggests a 40-minute buffer for these in addition to its guided work.
Exercise 4's core runs a mock locally, not a deployed agent or live model. Record the last
working checkpoint if blocked; do not imply the mock invokes Foundry.
If blocked, get authorized setup help, use an approved paired station or change
to an enabled path; never assume another lab already has a project or identity.

## How to use Copilot in every path

Follow **plan -> inspect/review -> code -> test -> human review -> save/release -> verify**.
Each guide provides prompts and expected evidence. Select relevant files as context;
do not paste an entire agency codebase or secrets. Review every proposed command.
Copilot review is assistance, not a replacement for a human reviewer.
Use Copilot's local terminal/approved connected tools for the reviewed steps,
including Azure creation/deploy and GitHub PRs/workflows. Each guide retains
manual alternatives and official references; pick one route, not duplicate
resource creation. If tools or sign-in are missing, Copilot should report that,
not pretend it ran a command.

Suggested roles: driver, reviewer, mission owner and storyteller; roles can
overlap. Rotate the driver during the exercise. Ask for help after ten minutes blocked.
Pair on an approved station rather than share passwords or bypass policy.

## A common definition of done

- The selected path's observable outcome works, not merely a generated plan.
- Evidence identifies the actual commit, checks and deployment/run if applicable.
- Another team member can explain a human decision about Copilot's output.
- Tests/manual checks cover relevant edge cases and limitations are disclosed.
- Your workbook has owned follow-up actions and no sensitive information.

Existing [Labs 01-03](01-understand.md) remain optional .NET reference material;
they are not prerequisites for any selected path.
Use [GitHub save/review](github-save-review.md) where your path directs.
See [mission use cases](use-cases.md) for safe ways to adapt a path to another agency.
