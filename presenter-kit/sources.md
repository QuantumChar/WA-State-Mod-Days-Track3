# Sources, adaptation and scope

Reviewed November 30, 2026. Product access, supported versions and feature
availability change; check the target customer's environment before each run.
This repo is a workshop design, not an official Microsoft hackathon standard.

| Source | How this repo uses it | Boundary |
|---|---|---|
| [Microsoft Learn: Organize hackathons](https://learn.microsoft.com/en-us/power-platform/guidance/adoption/hackathons) | Sponsor, readiness, mission/use-case selection, teams, planned agenda, demo criteria and post-event follow-through | The source is Power Platform adoption guidance. Its event structure is adapted, not its product labs or an asserted mandatory standard. |
| [GitHub: Responsible use of inline suggestions](https://docs.github.com/en/copilot/responsible-use/inline-suggestions) | Human accountability, limitations, reviewing and testing suggestions | This card describes inline suggestions; it is not proof every Copilot surface has identical behavior or data handling. Verify the actual tool/policy. |
| [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) | Explicit legacy-runtime training warning and supported-target upgrade option | The copied .NET 8 sample is not a production recommendation. Verify current servicing/runtime availability before delivery. |
| [GitHub: Understand migrations from Azure DevOps](https://docs.github.com/en/migrations/using-github-enterprise-importer/ado/understand-migrations-from-azure-devops-to-github) | GEI scope, ADO Cloud source limitation, repository metadata and hybrid considerations | Does not migrate all Boards/pipelines/secrets or authorize a cutover. Confirm current host/source support and limitations. |
| [GitHub Skills](https://github.com/skills) | Optional introductory practice for teams needing more enablement | External courses may require accounts, workflow permissions or additional prerequisites. Not required by the local lab. |
| [GitHub Copilot upgrade overview](https://learn.microsoft.com/en-us/dotnet/core/porting/github-copilot-upgrade/overview) and [install](https://learn.microsoft.com/en-us/dotnet/core/porting/github-copilot-upgrade/install) | Current tool name, host-specific Upgrade/Modernize entry points, guided assessment/plan/execution | Installation/availability varies by host; verify actual installed integration |
| [Static Web Apps portal quickstart](https://learn.microsoft.com/en-us/azure/static-web-apps/get-started-portal) and [build configuration](https://learn.microsoft.com/en-us/azure/static-web-apps/build-configuration) | Team GitHub source -> Azure static-site publication and no-build folder settings | Requires specific public-content/integration/plan approval; repo privacy does not establish site privacy |
| [USGS GeoJSON feed](https://earthquake.usgs.gov/earthquakes/feed/v1.0/geojson.php) and [copyrights/credits](https://www.usgs.gov/information-policies-and-instructions/copyrights-and-credits) | Documented public API, normalized snapshot and attribution | Snapshot is not live emergency information; public-domain data does not license all media/branding |
| [First Foundry hosted agent](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-hosted-agent), [code/sample route](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/quickstart-deploy-own-code) and [project initialization](https://learn.microsoft.com/en-us/azure/foundry/agents/how-to/init-agent-project) | Actual scaffold, protocol/runtime/model configuration and local/remote distinction | Rehearse selected sample/version; inspect resource effects; do not invent schema or cloud support |
| [Foundry hosted-agent CI/CD](https://learn.microsoft.com/en-us/azure/foundry/agents/quickstarts/set-up-cicd-hosted-agent) | GitHub OIDC, existing-infrastructure deployment and remote invocation | Tailor to actual generated configuration; pipeline liveness is not a quality/safety evaluation |

The user-designated internal event deck was read through WorkIQ. Its relevant
text is mapped in the [event brief](../events/wa-state-mod-days.md); no internal
deck/registration files or private links are redistributed here. Text extraction
does not establish image-only details, final staffing or confirmed lab logistics.

## Workshop-specific choices, not sourced mandates

The six-hour timing, suggested team size/coach ratio, synthetic sample, scenario
menu, evidence rubric and workbook are proposed facilitation decisions. Agency
data classification, accessibility, records retention, software approval,
procurement, identity and cloud controls must be validated by the actual owners.
Nothing in this repo establishes Washington or any other state's compliance.

The expanded menu intentionally includes public-data website creation and Foundry
agent delivery as application/tool-learning paths, alongside .NET upgrade and
safe app-change paths. A documented public API and snapshot replace unbounded
scraping. These additions reflect the requested workshop design, not an assertion
that every detail appears in the source event deck.

Authored guides and checked local artifacts do not establish that customer-specific
Azure/Foundry resources or GitHub OIDC pipelines have been deployed. Record those
rehearsal results separately for each event before delivery.
