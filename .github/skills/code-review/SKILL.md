---
name: code-review
description: Review a PaxBdd pull request. Use for every code review of this repository.
---

# Reviewing a PaxBdd pull request

Report anything that should change before the merge, most important first. Code that is not needed, or was not asked for, counts even when it works. Do not praise or summarise the change. If you find nothing, say so.

For each comment, say what goes wrong and when.

## Check the change

- It does what the linked issue asks, and nothing else.
- It follows `.github/copilot-instructions.md` and stays within `docs/requirements.md`.
- Error messages tell a developer what to fix and where.
- Names say what things do. Look for duplication, and for classes and methods doing more than one job.
- Question code that handles cases nobody asked for.
- Changes under `.github/`, or to `build.ps1`, packages or suppressed warnings, were asked for in the issue.

## Check the tests

- Each test would fail if the behaviour it names were broken.
- Ask for another test only if you can name the bug it would catch that the existing tests would not.
- No existing test was weakened, skipped or deleted.
- Question an assertion that is looser than its neighbours, such as `ShouldContain` where the others use `ShouldBe`.

## Check the commits, if you can see them

- Each `Red:` adds one failing test and no working code.
- Each `Green:` does no more than pass that test.
- Each `Refactor:` changes no behaviour.
- Question a `Green:` that says no refactoring was needed without saying why.
