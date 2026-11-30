# Shared step: save, review and release through GitHub

Use this after your selected exercise's local checks. The organizer supplies a
writable **team repo**, its clone URL, approved visibility and base branch.
Do not push workshop changes to another customer's or the shared source repo.
Creating a public fork is not a workaround for denied access.

## 1. Confirm the destination

From your approved clone:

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
Review only this exercise's diff against its acceptance criteria.
Identify concrete correctness, data exposure and workflow permission problems.
Check tests and evidence; distinguish commands actually run from recommendations.
Draft a short PR summary with purpose, files, checks, limitations and next step.
Do not stage, commit, push, merge, approve permissions or deploy without my review.
```

Review the actual files yourself. Copilot review is available only where your
entitlement/policy supports it; a human reviewer is required regardless.

## 3. Stage only the exercise changes

Use VS Code **Source Control** to inspect and stage individual changed files.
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

In the team repo, choose **Compare & pull request** (or **Pull requests > New pull
request**), compare your branch with the approved base, and use the proposed PR
summary. Add actual commands/outcomes, safe evidence and limitations.

Have a teammate review. Request Copilot review if enabled, inspect its comments,
and decide what to change. Re-run checks after fixes. Do not treat generated
approval text as a real review or passing check.

## 5. Separate merge from deployment

Merge only if authorized and required checks/approvals pass. For the website,
merging to its deployment branch can publish content. For the Foundry path,
initial deployment is manually dispatched behind the approved environment.
For local .NET paths, the quality workflow only builds/tests; it does not deploy.

Record the actual PR/commit and relevant run URL. If you cannot push or merge,
keep an approved local diff and mark the GitHub/release step incomplete.
