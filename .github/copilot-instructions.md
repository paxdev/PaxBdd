# Copilot instructions for PaxBdd

PaxBdd is a small BDD-style library on top of xUnit v3. `docs/requirements.md` says what to build and what is out of scope. If an issue conflicts with it, stop and ask.

## How we work

- One issue, one behaviour, one small pull request. No unrelated changes.
- Test first, in two rounds:
  1. **Red.** Write only the failing tests, plus any empty types they need to compile. Cover every example in the issue. Show that each fails for the expected reason, then stop and wait for review.
  2. **Green, then refactor.** When asked, write the smallest code that passes, then tidy up with the tests still passing.
- A refactoring issue has no red step. Change no behaviour, and keep the same tests passing before and after.
- Never change, skip or delete a test to make it pass. If a test looks wrong, say so and stop.

## Tests

- Write tests as PaxBdd specifications, with `[Given]`, `[When]` and `[Then]`. Use a plain `[Fact]` only when a fault in PaxBdd could hide its own failure.
- To test a specification that should fail, follow `RunningAnUnsupportedStep`: `[When]` starts it and keeps the `Task`, and each `[Then]` checks the error. The failing specification is a private nested class with no `[Then]`, so runners never pick it up.
- One class per file. Private nested classes stay with the specification that uses them.
- Group files in folders named for what the library is doing, starting with an "-ing" verb, for example `HandlingMultipleGivens`. Namespaces match folders.

## Validate

Run `./build.ps1` in PowerShell 7. It restores, checks formatting, builds and tests, and CI runs the same script. Do not work around it or duplicate its steps.

## Ask first

Stop and ask in the pull request before you:

- change anything under `.github/`, or `build.ps1`, `global.json`, `nuget.config` or `.editorconfig`
- add, remove or upgrade a package
- suppress a warning, relax an analyzer rule or lower a check

An issue that explicitly asks for one of these counts as permission for that change only.

## Never

- Add secrets, tokens or credentials, or code that reads them.
- Add a custom xUnit runner, discoverer, test case or test framework. Test Explorer and ReSharper must see ordinary xUnit tests.
- Block on async code with `.Result`, `.Wait()` or `GetAwaiter().GetResult()`.
- Assert with anything but Shouldly, or reference Shouldly from the library project.

## Report

In the pull request, state what you ran and the result, anything you could not run or verify, and any assumption you made. You cannot test Visual Studio Test Explorer or ReSharper, so say when a change could affect them.