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
    public void TheResultIsTwo() => number.ShouldBe(2);
}
```

Each `[Then]` runs as a separate xUnit test, after its `[Given]` and `[When]`.
Its method name is displayed as words, preserving acronyms and separating numbers. Set `[Then(DisplayName = "your name")]` to use a custom name instead.

## Build

Run `./build.ps1` in PowerShell 7 to build and test version `0.0.0-dev`.
Pass `-Version 0.1.0-alpha.10` to build and test a different version.
The package is written to `artifacts/packages`.
