[Workshop home](../../README.md) / [Exercise 2](../../labs/exercises/02-foundry-agent-cicd.md) / **Foundry inputs**

# Foundry exercise inputs

Follow [Exercise 2](../../labs/exercises/02-foundry-agent-cicd.md).
This folder contains a purpose/instruction brief and evaluation cases, **not an
already created agent**. In the shorter core, GitHub Copilot helps review these
files and create a small Python-standard-library validator. The Microsoft
Foundry Toolkit for VS Code creates, tests and saves the real prompt agent in
your own Foundry project. No custom hosted application or Foundry SDK is needed.

The runtime is an ordinary **Foundry prompt agent** with a model and instructions.
Copilot is the development assistant, not the agent's runtime/harness.
GitHub CI validates files offline; Foundry Toolkit uses the attendee's Azure
login to create and save agent versions. Saving a version does not publish an
application endpoint. No azd, Inspector, container, tracing or CI identity is needed.
Core target: 120 minutes plus 40 minutes of buffer.

Organizers rehearse tool installation and **new** resource-group, Foundry
account/project/model creation in a separate disposable scope.
Participants create their own resources and scoped grants during Exercise 2.
CI deployment identity/federation is **optional stretch**, not a supplied prerequisite.
The [advanced hosted-agent alternative](../../labs/exercises/02-foundry-hosted-agent-advanced.md)
retains the longer custom-code/automated-release path as a separate exercise.
No Azure resources, agent endpoint or GitHub deployment identity is created by
adding these input files.
