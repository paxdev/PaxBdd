using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class DisplayingAnExplicitThenName : Specification
{
    private readonly ITestOutputHelper output = TestContext.Current.TestOutputHelper!;

    [Then(DisplayName = "THE custom Then 42!")]
    public void TheExplicitNameIsDisplayed()
    {
        output.Output.ShouldBe(
            $"Then THE custom Then 42!{Environment.NewLine}");
    }
}
