using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class DisplayingAnExplicitThenName : Specification
{
    private int outcome;

    [Then(DisplayName = "THE custom Then 42!")]
    public void TheDefaultNameIsDisplayed()
    {
        outcome++;
        outcome.ShouldBe(1);
        TestContext.Current.TestOutputHelper!.Output.ShouldBe(
            $"Then THE custom Then 42!{Environment.NewLine}");
    }
}
