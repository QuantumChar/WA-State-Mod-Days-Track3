[Workshop home](../README.md) / [Participant guide](README.md) / **Optional .NET reference**

# Lab 02: build a safety net

> [!NOTE]
> This is an optional .NET reference lab, not a prerequisite for the four exercises.

**Time:** 50 minutes. **Entry:** selected scope and baseline recorded.
**Exit:** a reviewed regression test that demonstrably detects a behavior change.

The exercise includes a small baseline suite for applied-state persistence,
invalid sample IDs, and invalid catalogs. It is not complete coverage or a
security assessment. Add protection relevant to the change you plan to make.

1. From repo root, run:

   ```powershell
   dotnet test .\starter-apps\EcologyJobs\EcologyJobs.Tests\EcologyJobs.Tests.csproj
   ```

2. Read `WorkshopBaselineTests.cs`. Explain one assertion and one gap in plain
   language. These tests invoke the controller directly; they do not prove
   HTTP anti-forgery middleware, browser JavaScript, or keyboard behavior.
3. Ask Copilot to propose a characterization test for an existing behavior.
   For this optional sample, a good addition checks that loading the list does not change
   an unrelated job's applied state. Use an isolated in-memory SQLite database,
   not your demo database or an external endpoint.
4. Review the expected result independently of the generated implementation.
   Run the test, temporarily change the relevant behavior in your exercise branch
   to prove the test fails, then undo only that intentional temporary change and
   rerun. Do not leave a mutation or weaken assertions just to obtain green.
5. Record the command, outcome, and what the test does **not** prove.

```text
Propose one focused characterization test for the existing jobs workflow before
we add search. Reuse the current xUnit/in-memory SQLite approach.
Explain which regression the test catches and why the expected result follows
from current behavior. No production database, new package, network call or
feature implementation. Show the proposed test for human review first.
```

After reviewing the assertion, use:

```text
Implement only the reviewed characterization test and run the focused test.
Propose one minimal, reversible local behavior mutation that should fail it;
show the exact mutation before applying it. After I approve that mutation,
run the test, record the expected relevant failure, undo only that intentional
mutation and rerun. Preserve all unrelated changes; stop if the state differs
from what we reviewed. Never weaken the test or leave the mutation behind.
```

Manual alternative: use the test command in Step 1 and make/undo only the
reviewed temporary line change in your editor. The three actual outcomes
(pass/fail/pass) are required regardless of who types the commands.

**If blocked:** ask a coach to pair on one existing test and a narrow extension.
Do not spend the whole block creating a new test framework or chasing coverage.
Business participants can define and independently check the expected results.

**Coach checkpoint:** passing test, evidence it can fail for the right reason,
and agreement on the new-feature checks in Lab 03.

Next: [Lab 03](03-modernize.md).
