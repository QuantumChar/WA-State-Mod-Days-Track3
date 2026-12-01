[Workshop home](../README.md) / [Participant guide](README.md) / **Mission use cases**

# Mission use cases and exercise mapping

Choose one [complete exercise](README.md), then adapt its mission framing if
needed. Supplied public/sample content and fictional fixtures mean a customer
need not bring source code or data, including when using the lab environment.

| Mission outcome | Exercise | Bounded result |
|---|---|---|
| Make public information easier to use | [1 - Public-data website](exercises/01-public-data-website.md) | USGS snapshot -> accessible web explorer -> GitHub/Static Web Apps release |
| Help teams plan a small modernization step | [2 - Foundry agent + GitHub review/CI](exercises/02-foundry-agent-cicd.md) | Prompt agent -> reviewed instructions/scripts and offline CI -> approved Foundry publish/evaluation; deployment automation is optional |
| Keep applications supportable | [3 - .NET upgrade](exercises/03-dotnet-upgrade.md) | Supplied legacy app/tests -> approved .NET 10 target with GitHub Copilot upgrade |
| Explore a public-service modernization scenario | [4 - Washington public-service prototypes](https://github.com/QuantumChar/ai-hackathon-use-cases/blob/main/WA-STATE-LAB.md) | Choose a Washington training mock -> Copilot-reviewed improvement -> tests and PR |
| Plan an ADO-to-GitHub move | [Optional migration extension](optional-migration.md) | Prepared disposable rehearsal or explicitly labeled plan; not an enterprise cutover |

## Adaptations for future states/accounts

| Agency mission | Safe adaptation | Gate before changing the starter |
|---|---|---|
| Natural resources / public information | Replace the website feed with an approved environmental observation dataset | License/attribution, absence of sensitive records, schema and snapshot checks rehearsed |
| Parks / recreation | Public facility directory or service-information site | Approved API/static source, accessible content and no resident booking/payment data |
| Licensing / workforce | Improve the fictional jobs UI or plan modernization of a sanitized service description | No applicant ranking, real licensing decisions or production case data |
| Transportation | Publish an approved public service directory or upgrade an existing sample application | No live operational control, identifiable crash records or unreviewed safety guidance |
| Cross-agency IT | Foundry modernization assistant, framework pilot, test safety net or delivery workflow | Correct tool/host/model permissions and owned follow-up |

The website exercise is application development, public-source handling and
delivery automation. It does not become a Fabric/data-platform lab merely
because it displays data. Foundry is an application/agent delivery path here,
not an assumption that all public-sector clouds expose the same capabilities.

**Five-minute intake:** who benefits, what one result will you demonstrate,
what data/source is permitted, and can you meet the selected path's prerequisites?
If not, change paths or pair on an approved station; do not broaden access.

Java, Web Forms/VB.NET and service extraction remain coach-led bring-your-own-code
ideas, not supplied step-by-step runnable exercises in this version. Stretch
ideas start only after the selected path's required evidence is complete.
