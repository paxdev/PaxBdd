using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class OmittingSetupSteps : Specification
{
    private readonly ITestOutputHelper output = TestContext.Current.TestOutputHelper!;

    [Then]
    public void TheOutcomeRuns()
    {
        output.Output.ShouldBe(
            $"Then the outcome runs{Environment.NewLine}");
    }
}
