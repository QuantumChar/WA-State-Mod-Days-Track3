# Foundry exercise inputs

Follow [Exercise 2](../../labs/exercises/02-foundry-agent-cicd.md).
This folder contains a purpose/instruction brief and evaluation cases, **not an
already deployable agent**. Customers scaffold current hosted-agent code from the
official Foundry sample with Copilot using the current CLI recipe, then customize
it. The manual Toolkit wizard remains an alternative. This avoids shipping a
made-up or outdated agent API implementation.

Use Python + Responses + a simple model-backed sample for the main path. Copilot
is the development assistant; the deployed runtime is a Foundry hosted agent.
The GitHub Copilot SDK and managed Copilot harness are not prerequisites.

Organizers must rehearse the exact sample, tool versions, model deployment,
project access and pipeline identity for their event. Deployment code and
pipeline commands come from the current official guides linked in Exercise 2.
No Azure resources, hosted-agent endpoint, or GitHub deployment identity has
been created by adding these files.
