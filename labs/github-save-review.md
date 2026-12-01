[Workshop home](../README.md) / [Participant guide](README.md) / **GitHub save and review**

# Shared step: save, review and release through GitHub

> [!IMPORTANT]
> Your **team repo** is the individual copy you created during setup, with its
> own origin and default branch (usually `main`). You do not need an
> organizer-created repo. Do not push workshop changes to another customer's
> or the shared source repo.

Use this after your selected exercise's local checks.
The template route is recommended; the documented fork alternative is allowed
only under event policy, never as a workaround for denied access.
Workspace/Chat not ready? Complete the [three-step quick start](00-setup.md)
first. These instructions assume the whole team repo is open in VS Code and
your selected exercise branch is active.

**Primary route:** ask Copilot to use Git/GitHub CLI or approved connected tools.
The browser/editor actions under each step are alternatives, not extra work.
If `gh` is unavailable or unauthenticated, complete the manual alternative or
ask a coach; a working editor Chat sign-in is not GitHub CLI authentication.

## 1. Confirm the destination

Ask Copilot:

```text
Before any GitHub write, inspect this exercise's current branch, origin remote,
worktree status and diff. Confirm the approved team repo and base branch with me.
Use read-only Git/gh commands or approved tools. Do not change remotes, create
another repo, stage, commit, push or deploy. Stop if this is the shared source
repo, the base branch, an unexpected account or someone else's uncommitted work.
```

Manual check from your approved clone:

```powershell
git remote -v
git branch --show-current
git status --short
```

Confirm these with the organizer before any push. Create the exercise's team
branch if you have not already done so. Preserve unrelated work.
If the remote is not configured/authorized, stop here; do not invent its owner/URL.

## 2. Ask Copilot for a scoped review

```text
Review only this exercise's changes against its acceptance criteria, including
commits already on the branch relative to the verified base, staged and unstaged
changes, and relevant untracked files. Do not rely on git diff alone.
Identify concrete correctness, data exposure and workflow permission problems.
Check tests and evidence; distinguish commands actually run from recommendations.
Draft a short PR summary with purpose, files, checks, limitations and next step.
Do not stage, commit, push, merge, approve permissions or deploy without my review.
```

Review the actual files yourself. Copilot review is available only where your
entitlement/policy supports it; a human reviewer is required regardless.
Some tools, including GitHub Copilot upgrade, can make commits while working.
For example, after verifying that `origin/main` is your actual base and fetching
it, `git log --oneline origin/main..HEAD` and
`git diff --stat origin/main...HEAD` show committed branch work; inspect the
full diff as well. `git status --short` identifies staged, unstaged and untracked
work. Use the actual approved base if it is not `origin/main`.

## 3. Stage only the exercise changes

Ask Copilot:

```text
Propose the exact exercise file list to stage and a commit message based on the
reviewed diff. Exclude unrelated starters, .env/.azure, tokens, databases, caches
and account exports. Explain whether a push can trigger any CI or deployment.
Show the proposed staged diff/check command and push destination/branch.
Do not stage, commit or push until I approve that exact file list and consequence.
```

After review, explicitly approve only those operations:

```text
I approve staging only the file list we just reviewed, committing that change,
and pushing this exercise branch to the verified team repo.
Check the staged diff and whitespace first. Preserve unrelated work.
Stop if a hook, policy error, workflow or deployment requires additional approval;
do not bypass it. Return the actual pushed commit and branch.
```

**Manual alternative:** use VS Code **Source Control** to inspect and stage individual changed files.
Exclude `.env`, `.azure`, tokens, databases, caches, internal decks, account
exports and unrelated starters. Check your staged diff:

```powershell
git diff --cached --stat
git diff --cached --check
```

Enter a meaningful commit message in Source Control and commit, then use
**Publish Branch/Push** to the verified team remote. If a cloud workflow can run
on this push, review that consequence and obtain the exercise's deployment
approval first. Do not commit dummy credentials or weaken policy to resolve a push failure.

## 4. Open and review the PR

Ask Copilot to propose a title/body with purpose, checks and limitations, then:

```text
Using the verified team repo, current pushed branch and approved base branch,
show the exact PR creation command or tool action. Include only observed checks.
Explain any CI/preview deployment that PR creation will trigger and get approval
for those effects first. Do not merge, elevate permissions or dispatch extra runs.
After I approve creating this PR and its declared workflow effects, create it
using gh or the approved GitHub tool
and return the actual PR URL. If a PR already exists, reuse it rather than duplicate it.
```

Approve creation after reviewing the comparison; this is not merge approval.
Creating a PR can itself launch preview workflows; review that consequence
even when you are not merging.

**Manual alternative:** in the team repo, choose **Compare & pull request** (or **Pull requests > New pull
request**), compare your branch with the approved base, and use the proposed PR
summary. Add actual commands/outcomes, safe evidence and limitations.

Have a teammate review. Request Copilot review if enabled, inspect its comments,
and decide what to change. Re-run checks after fixes. Do not treat generated
approval text as a real review or passing check.
Working individually? Ask a neighboring attendee or coach to review your diff.
If using a private copy, invite only an approved reviewer through **Settings >
Collaborators** using the normal authorization process, or review the diff
together on screen if permitted. Do not change visibility for convenience.

**Fork users:** make sure both the PR's base and head repositories are **your
fork**, with base `main` and head your exercise branch. For Copilot/`gh`, require
an explicit `--repo YOUR-OWNER/YOUR-REPO`; never accept an upstream default.

## 5. Separate merge from deployment

Ask Copilot to inspect the actual PR/check results and summarize unresolved
comments. A teammate performs the human review; Copilot cannot approve on their behalf.
If you are authorized and decide to merge, use:

```text
Confirm this exact PR, target branch, required checks and actual human review.
Explain any deployment that merging can trigger. Wait for my explicit merge
approval; then use our allowed merge method and return the actual merge commit.
Do not use admin bypass, force-push, disable checks or grant permissions.
If required approval/checks are missing, stop and identify what is missing.
```

**Manual alternative:** use the PR's allowed **Merge** control only after the
same checks/review and deployment approval.

Merge only if authorized and required checks/approvals pass. For the website,
merging to its deployment branch can publish content. For the Foundry path,
core CI validates files only; Foundry Toolkit uses the attendee's Azure login
to create and save agent versions. This does not publish an application endpoint.
Only optional automated deployments use a
separately created OIDC identity/environment and approved manual dispatch.
For local .NET paths, the quality workflow only builds/tests; it does not deploy.

Record the actual PR/commit and relevant run URL. If you cannot push or merge,
keep an approved local diff and mark the GitHub/release step incomplete.

## 6. Bring a merged or service-generated workflow back into the editor

This matters when Azure adds a workflow to your base branch. Do not keep editing
an older clone, create a second conflicting workflow, or overwrite remote changes.
Ask Copilot:

```text
Inspect my local worktree, branches and remote changes.
If the worktree is clean and my exercise PR is merged, propose fetching origin,
switching to the approved base branch, fast-forward pulling it and creating a
new exercise branch for the workflow review. Show the commands before running.
If there is uncommitted work or divergence, stop; do not reset, rebase or stash it
without a separate reviewed plan. Confirm the new workflow file exists locally.
```

**Manual alternative**, only with a clean worktree, merged PR and `main` as the
approved base. Run one line at a time; stop on an error. Use an unused branch name:

```powershell
git fetch origin
git switch main
git pull --ff-only origin main
git switch -c team/workflow-review
```

## 7. Run and inspect an approved workflow

Only for a workflow with a permitted manual trigger on the approved branch:

```text
Read this workflow's real filename, inputs, triggers, permissions and target.
Confirm it is merged to the default branch and explain what dispatch will do.
Show the exact gh workflow run command for the approved branch and wait for
my approval. After approval, dispatch once, identify that run by commit/event,
and monitor its jobs with gh run view/watch or the approved tools.
Return the actual run URL, commit and job conclusions; fail/stop on errors.
Do not rerun an ambiguous deployment automatically or bypass environment approval.
```

**Manual alternative:** open the team repo in GitHub, choose **Actions > the
named workflow > Run workflow**, select the approved branch/inputs, and confirm.
Open that run to inspect individual jobs/logs. If **Run workflow** is absent,
check that `workflow_dispatch` is present on the default branch and ask a coach
about permissions; do not repeatedly push random edits.
Sanitize any failure log before asking Copilot to troubleshoot it.
