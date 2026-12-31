using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class DisplayingAnAcronym : Specification
{
    [Then]
    public void URLShouldBeDisplayedAsAnAcronym()
    {
        TestContext.Current.TestOutputHelper!.Output.ShouldBe(
            $"Then URL should be displayed as an acronym{Environment.NewLine}");
    }
}
