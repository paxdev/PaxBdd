using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class DisplayingAnAcronym : Specification
{
    private string url = "";

    [When]
    public void TheURLIsValidated() => url = "valid";

    [Then]
    public void URLShouldBeValid()
    {
        url.ShouldBe("valid");
        TestContext.Current.TestOutputHelper!.Output.ShouldBe(
            $"When the URL is validated{Environment.NewLine}" +
            $"Then URL should be valid{Environment.NewLine}");
    }
}
