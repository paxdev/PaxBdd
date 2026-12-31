using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class OmittingSetupSteps : Specification
{
    private readonly ITestOutputHelper output = TestContext.Current.TestOutputHelper!;

    [Then]
    public void TheOutcomeShouldRun()
    {
        output.Output.ShouldBe(
            $"Then the outcome should run{Environment.NewLine}");
    }
}
