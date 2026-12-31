using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class OmittingSetupSteps : Specification
{
    private readonly ITestOutputHelper output = TestContext.Current.TestOutputHelper!;

    [Then]
    public void OnlyTheThenShouldBeWritten()
    {
        output.Output.ShouldBe(
            $"Then only the then should be written{Environment.NewLine}");
    }
}
