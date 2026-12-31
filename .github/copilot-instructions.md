# Copilot instructions for PaxBdd

PaxBdd is a small BDD-style library on top of xUnit v3. `docs/requirements.md` says what to build and what is out of scope. If an issue conflicts with it, stop and ask.

## How we work

- One issue, one behaviour, one small pull request. No unrelated changes.
- Work test first, one test at a time:
  1. **List.** In the pull request, list the tests you expect to need, one line each, simplest case first.
  2. **Red.** Write only the next test, plus any empty types it needs to compile. Run it and see it fail for the expected reason. Commit.
  3. **Green.** Write just enough code to pass that test, even if it looks too simple. Do not write code for tests still on the list. Run all the tests. Commit.
  4. **Refactor.** After every green, look for duplication, long methods and unclear names in the code and tests. Fix what you find, with every test still passing, and commit separately. If nothing needs it, the `Green:` message says why.
  5. Repeat from step 2 until the list is done, then ask for review.
- Start each commit message with `Red:`, `Green:` or `Refactor:`. A `Red:` message says how the test failed. Push the commits as they are; do not squash or reorder them.
- If a new test passes straight away, say so and why. Keep it only if it protects something the other tests do not.
- Keep the list up to date as you learn. If a requirement is unclear or looks wrong, stop and ask.
- A refactoring issue has no red step. Change no behaviour, and keep the same tests passing before and after.
- Never change, skip or delete a test to make it pass. If a test looks wrong, say so and stop.

## Tests

What to test:

- Test PaxBdd's behaviour, not xUnit's. If no change to PaxBdd could make a test fail, do not write it. If an issue asks for one, say so.
- One logical outcome per `[Then]`. Several assertions are fine when together they describe one thing, such as an exception's type, message and status code. Split it when the assertions check separate behaviours. A `[Then]` only looks; it changes nothing.

How to write them:

- Write tests as PaxBdd specifications, with `[Given]`, `[When]` and `[Then]`. Use a plain `[Fact]` only when a fault in PaxBdd could hide its own failure.
- To test a specification that should fail, follow `RunningAnUnsupportedStep`: `[When]` starts it and keeps the `Task`, and each `[Then]` checks the error. The failing specification is a private nested class with no `[Then]`, so runners never pick it up.

How to organise them:

- Group files in folders named for what the library is doing, starting with an "-ing" verb, for example `HandlingMultipleGivens`. Namespaces match folders.
- One class per file by default, with two exceptions:
  - Private nested classes stay with the specification that uses them.
  - Small, closely related specifications that share a setup may be nested in one abstract base class, as in `BowlingSpecification`. If the file becomes hard to scan, split it.

How to name them:

- Name each `[Then]` as a "should" sentence: what you are checking, `Should`, then the verb. For example `TheScoreShouldBeSixteen`, `TheErrorShouldNameTheStep`, `CleanupShouldRunOnce`.
- Use the natural verb. Do not reword a sentence to fit `ShouldBe`: not `TheStepShouldBeNamedInTheError`.
- For something that should not happen, use `ShouldNot` or `No...Should`: `TheWhenShouldNotRun`, `NoStepsShouldRun`. Do not invent an opposite such as `ShouldBeUnrun`.
- Be as specific as the assertion: not `TheErrorShouldBeClear`.

## Comments

- Do not write comments in C# code. Say it with a name or a test instead. Tool directives, such as a ReSharper suppression, are fine.
- Write XML documentation on public types and members only where it tells the user something the name does not.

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
