# Foundry exercise inputs

Follow [Exercise 2](../../labs/exercises/02-foundry-agent-cicd.md).
This folder contains a purpose/instruction brief and evaluation cases, **not an
already deployable agent**. In the shorter core, Copilot helps create a few small
Python scripts from the current official prompt-agent SDK quickstart, loads these
instructions, and validates these cases. No custom hosted application is needed.

The runtime is an ordinary **Foundry prompt agent** with a model and instructions.
Copilot is the development assistant, not the agent's runtime/harness.
GitHub CI validates files offline; an approved local command publishes using the
attendee's Azure login. No azd, Inspector, container or CI identity is needed.
Core target: 120 minutes plus 40 minutes of buffer.

Organizers rehearse tool installation and **new** resource-group, Foundry
account/project/model/tracing creation in a separate disposable scope.
Participants create their own resources and scoped grants during Exercise 2.
CI deployment identity/federation is **optional stretch**, not a supplied prerequisite.
The [advanced hosted-agent alternative](../../labs/exercises/02-foundry-hosted-agent-advanced.md)
retains the longer custom-code/automated-release path as a separate exercise.
No Azure resources, agent endpoint or GitHub deployment identity is created by
adding these input files.
