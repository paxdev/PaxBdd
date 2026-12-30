using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class RunningAnotherSpecification : Specification
{
    private readonly bool nested;
    private NestedSpecification specification = null!;

    public RunningAnotherSpecification()
    {
    }

    private RunningAnotherSpecification(bool nested) => this.nested = nested;

    [Given]
    public void AnotherSpecification() => specification = new NestedSpecification();

    [When]
    public async Task ItIsRun()
    {
        await specification.InitializeAsync();
        if (!nested)
            await new RunningAnotherSpecification(true).InitializeAsync();
    }

    [Then]
    public void OnlyTheRunningTestIsWritten()
    {
        specification.Steps.ShouldBe("given,when");
        TestContext.Current.TestOutputHelper!.Output.ShouldBe(
            $"Given another specification{Environment.NewLine}" +
            $"When it is run{Environment.NewLine}" +
            $"Then only the running test is written{Environment.NewLine}");
    }

    private sealed class NestedSpecification : Specification
    {
        public string Steps { get; private set; } = "";

        [Given]
        public void AContext() => Steps = "given";

        [When]
        public void AnAction() => Steps += ",when";
    }
}
