using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class OmittingSetupSteps : Specification
{
    private int outcome;

    [Then]
    public void TheOutcomeRuns()
    {
        outcome++;
        outcome.ShouldBe(1);
        TestContext.Current.TestOutputHelper!.Output.ShouldBe(
            $"Then the outcome runs{Environment.NewLine}");
    }
}
