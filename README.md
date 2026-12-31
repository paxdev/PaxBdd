# PaxBdd

Write BDD-style specifications as ordinary xUnit v3 tests.

## Install

In a .NET 10 xUnit v3 test project, install PaxBdd and Shouldly:

```sh
dotnet add package PaxBdd --prerelease
dotnet add package Shouldly --version 4.3.0
```

For example:

```csharp
using PaxBdd;
using Shouldly;

public class IncrementingANumber : Specification
{
    private int number;

    [Given]
    public void TheNumberOne() => number = 1;

    [When]
    public void TheNumberIsIncremented() => number++;

    [Then]
    public void TheResultShouldBeTwo() => number.ShouldBe(2);
}
```

Each `[Then]` runs as a separate xUnit test, after its `[Given]` and `[When]`.
Its method name is displayed as words, preserving acronyms and separating numbers. Set `[Then(DisplayName = "your name")]` to use a custom name instead.

We name each `[Then]` as a "should" sentence, such as `TheScoreShouldBeSixteen`, so it reads like its Shouldly assertion.

## Organising specifications

Start with one specification per file. When several small ones describe the same thing and share a setup, nesting them in an abstract base class can be easier to read than many tiny files. The [bowling kata sample](https://github.com/paxdev/PaxBdd/blob/main/samples/PaxBdd.Sample/BowlingSpecification.cs) does this.