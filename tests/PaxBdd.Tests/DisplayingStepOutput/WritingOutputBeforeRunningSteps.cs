using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class WritingOutputBeforeRunningSteps : Specification
{
    private string? outputAtStartOfGiven;
    private bool whenRan;

    [Given]
    public void TheFirstStepStarts() =>
        outputAtStartOfGiven = TestContext.Current.TestOutputHelper!.Output;

    [When]
    public void TheSecondStepRuns() => whenRan = true;

    [Then]
    public void TheWholeSpecificationShouldAlreadyBeWritten()
    {
        var expected =
            $"Given the first step starts{Environment.NewLine}" +
            $"When the second step runs{Environment.NewLine}" +
            $"Then the whole specification should already be written{Environment.NewLine}";

        whenRan.ShouldBeTrue();
        outputAtStartOfGiven.ShouldBe(expected);
        TestContext.Current.TestOutputHelper!.Output.ShouldBe(expected);
    }
}
