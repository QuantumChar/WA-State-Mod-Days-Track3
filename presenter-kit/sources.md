[Workshop home](../README.md) / [Presenter kit](README.md) / **Sources and scope**

# Sources, adaptation and scope

Reviewed November 30, 2026. Product access, supported versions and feature
availability change; check the target customer's environment before each run.
This repo is a workshop design, not an official Microsoft hackathon standard.

| Source | How this repo uses it | Boundary |
|---|---|---|
| [Microsoft Learn: Organize hackathons](https://learn.microsoft.com/en-us/power-platform/guidance/adoption/hackathons) | Sponsor, readiness, mission/use-case selection, teams, planned agenda, demo criteria and post-event follow-through | The source is Power Platform adoption guidance. Its event structure is adapted, not its product labs or an asserted mandatory standard. |
| [GitHub: Responsible use of inline suggestions](https://docs.github.com/en/copilot/responsible-use/inline-suggestions) | Human accountability, limitations, reviewing and testing suggestions | This card describes inline suggestions; it is not proof every Copilot surface has identical behavior or data handling. Verify the actual tool/policy. |
| [GitHub: Responsible use of Copilot features](https://docs.github.com/en/copilot/responsible-use) | Check guidance for the actual Chat, agent or review surface used in the event | Features, policy and data handling differ by surface, plan and configuration. |
| [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) | Explicit legacy-runtime training warning and supported-target upgrade option | The copied .NET 8 sample is not a production recommendation. Verify current servicing/runtime availability before delivery. |
| [GitHub: Understand migrations from Azure DevOps](https://docs.github.com/en/migrations/using-github-enterprise-importer/ado/understand-migrations-from-azure-devops-to-github) | GEI scope, ADO Cloud source limitation, repository metadata and hybrid considerations | Does not migrate all Boards/pipelines/secrets or authorize a cutover. Confirm current host/source support and limitations. |
| [GitHub Skills](https://github.com/skills) | Optional introductory practice for teams needing more enablement | External courses may require accounts, workflow permissions or additional prerequisites. Not required by the local lab. |
| [GitHub Copilot upgrade overview](https://learn.microsoft.com/en-us/dotnet/core/porting/github-copilot-upgrade/overview) and [install](https://learn.microsoft.com/en-us/dotnet/core/porting/github-copilot-upgrade/install) | Current tool name, host-specific Upgrade/Modernize entry points, guided assessment/plan/execution | Installation/availability varies by host; the tool may make task commits, so review branch history as well as local changes. .NET 10 remains the chosen LTS target; .NET 11 is a supported STS alternative, not this exercise's target. |
| [Static Web Apps CLI reference](https://learn.microsoft.com/en-us/cli/azure/staticwebapp?view=azure-cli-latest), [portal alternative](https://learn.microsoft.com/en-us/azure/static-web-apps/get-started-portal) and [build configuration](https://learn.microsoft.com/en-us/azure/static-web-apps/build-configuration) | Copilot-led CLI create/integration -> reviewed GitHub workflow -> Azure publication; no-build folder settings | Requires actual installed/authenticated tools and approved scope/integration/plan; creation can trigger deployment; repo privacy does not establish site privacy |
| [USGS GeoJSON feed](https://earthquake.usgs.gov/earthquakes/feed/v1.0/geojson.php) and [copyrights/credits](https://www.usgs.gov/information-policies-and-instructions/copyrights-and-credits) | Documented public API, normalized snapshot and attribution | Snapshot is not live emergency information; public-domain data does not license all media/branding |
| [Create a prompt agent](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/prompt-agent), [set up Foundry resources](https://learn.microsoft.com/en-us/azure/foundry/tutorials/quickstart-create-foundry-resources), [install Foundry Toolkit](https://learn.microsoft.com/en-us/azure/foundry/how-to/develop/install-foundry-toolkit-visual-studio-code), [select/create a Toolkit project](https://learn.microsoft.com/en-us/azure/foundry/how-to/develop/set-up-foundry-project-visual-studio-code) and [create/test/version in Agent Builder](https://learn.microsoft.com/en-us/azure/foundry/how-to/develop/create-prompt-agent-visual-studio-code) | Faster core: new group/project/model and visual agent creation, Playground tests and saved versions | Ordinary prompt agent, no custom hosted code/harness, SDK script or pre-created resources. Saving a version is not publishing an application endpoint. |
| [GitHub: Licensing a repository](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/licensing-a-repository) | Organizer rights review before repeat-event redistribution | Public visibility and template status do not themselves select a repository-wide license. |
| [First Foundry hosted agent](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent), [code/sample route](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-deploy-own-code) and [project initialization](https://learn.microsoft.com/en-us/azure/foundry/agents/how-to/init-agent-project) | Optional advanced hosted-agent alternative only | Rehearse actual sample/version and resource effects; not required for the faster core |
| [Foundry hosted-agent CI/CD](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/set-up-cicd-hosted-agent) | Automated release in the optional hosted-agent alternative | Not the core's credential-free validation workflow; don't copy hosted deployment roles/commands blindly into prompt-agent publishing |
| [Foundry RBAC](https://learn.microsoft.com/en-us/azure/foundry/concepts/rbac-foundry), [hosted-agent permissions](https://learn.microsoft.com/en-us/azure/foundry/agents/concepts/hosted-agent-permissions) and [assign Azure roles](https://learn.microsoft.com/en-us/azure/role-based-access-control/role-assignments-portal) | Azure login plus scoped assignments for the selected agent type | Login is not authorization; only authorized owners grant roles; hosted prerequisites are not core prompt-agent requirements |
| [GitHub cloning](https://docs.github.com/en/repositories/creating-and-managing-repositories/cloning-a-repository), [GitHub CLI](https://cli.github.com/manual/) and [VS Code AI/Chat](https://code.visualstudio.com/docs/agents/overview) | Explicit team clone, editor/context setup, Copilot-assisted PRs and workflow inspection | CLI/editor identities and permissions differ; human approvals cannot be fabricated |
| [Create from a template](https://docs.github.com/en/repositories/creating-and-managing-repositories/creating-a-repository-from-a-template) and [fork a repo](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/working-with-forks/fork-a-repo) | Individual repo creation in a blank lab, then clone/open that copy | Template copies have independent history/settings; forks of the public source are public and need explicit in-fork PR targeting; no secrets or cloud access are inherited |
| [Use the Microsoft Foundry Skill](https://learn.microsoft.com/en-us/azure/foundry/how-to/develop/use-microsoft-foundry-skill) | Optional approved Copilot skill for the official scaffold/deployment route | Not assumed installed in every customer environment; current documented CLI route remains usable without it |
| [VS Code setup](https://code.visualstudio.com/docs/setup/setup-overview), [Copilot setup](https://code.visualstudio.com/docs/copilot/setup), [Git](https://git-scm.com/downloads), [Python](https://www.python.org/downloads/), [PowerShell](https://learn.microsoft.com/en-us/powershell/scripting/install/installing-powershell), [Azure CLI](https://learn.microsoft.com/en-us/cli/azure/install-azure-cli) and [Foundry Toolkit](https://learn.microsoft.com/en-us/azure/foundry/how-to/develop/install-foundry-toolkit-visual-studio-code) | Install missing selected-path tools during day-of setup | Use approved channels and compatible sample versions; Foundry Toolkit requires a .NET runtime; no policy bypass or assumed preinstalled lab tools |
| [Foundry project and model deployment quickstart](https://learn.microsoft.com/en-us/azure/foundry/tutorials/quickstart-create-foundry-resources) | Create a new resource group, project and model deployment in the Foundry portal | Azure login/funded subscription and creation/role authority required; use an actually available model, region and quota rather than a copied default |
| [Azure Login OIDC](https://learn.microsoft.com/en-us/azure/developer/github/connect-from-azure-openid-connect), [create managed identity](https://learn.microsoft.com/en-us/entra/identity/managed-identities-azure-resources/manage-user-assigned-managed-identities-azure-portal) and [configure federation](https://learn.microsoft.com/en-us/entra/workload-id/workload-identity-federation-create-trust-user-assigned-managed-identity) | Optional deployment-automation stretch only | No CI Azure identity in the core; if adding automation create new exact scoped trust, not a shared identity/client secret |

## Workshop-specific choices, not sourced mandates

The event timing, suggested team size/coach ratio, synthetic sample, scenario
menu, evidence rubric and workbook are proposed facilitation decisions. Agency
data classification, accessibility, records retention, software approval,
procurement, identity and cloud controls must be validated by the actual owners.
Nothing in this repo establishes any state's compliance.

The expanded menu intentionally includes public-data website creation and Foundry
agent delivery as application/tool-learning paths, alongside .NET upgrade and
local public-service prototype paths. A documented public API and snapshot replace unbounded
scraping. No customer source code, private knowledge base or dataset is needed
for the supplied exercises. Organizer environment preparation is separate from
day-of attendee access checks; attendees have no advance preparation requirement.
Rehearsal uses separate disposable assets. No attendee cloud project/model/group
or CI identity is pre-provisioned; the guides create these during the event.
The smaller Foundry core targets 120 minutes plus 40 minutes of buffer, not a
measured guarantee. Core CI validates files offline; the attendee's Azure login
is used in Foundry Toolkit to create/test/save agent versions. Semantic quality
is checked against observed responses. Automated publishing and the hosted-agent
alternative are optional extensions.

Authored guides and checked local artifacts do not establish that customer-specific
Azure/Foundry resources or GitHub OIDC pipelines have been deployed. Record those
rehearsal results separately for each event before delivery.
