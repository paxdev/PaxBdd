using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class RunningAnotherSpecification : Specification
{
    private NestedSpecification specification = null!;

    [Given]
    public void AnotherSpecification() => specification = new NestedSpecification();

    [When]
    public async Task ItIsRun() => await specification.InitializeAsync();

    [Then]
    public void OnlyTheRunningTestShouldBeWritten()
    {
        specification.Steps.ShouldBe("given,when");
        TestContext.Current.TestOutputHelper!.Output.ShouldBe(
            $"Given another specification{Environment.NewLine}" +
            $"When it is run{Environment.NewLine}" +
            $"Then only the running test should be written{Environment.NewLine}");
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
