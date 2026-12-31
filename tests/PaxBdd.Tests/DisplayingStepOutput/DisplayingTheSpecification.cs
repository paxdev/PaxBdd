using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class DisplayingTheSpecification : Specification
{
    private string steps = "";

    [Given]
    public void AServiceWithStock() => steps = "given";

    [When]
    public void AnOrderIsPlaced() => steps += ",when";

    [Then]
    public void TheOrderShouldBeAccepted()
    {
        steps.ShouldBe("given,when");
        TestContext.Current.TestOutputHelper!.Output.ShouldBe(
            $"Given a service with stock{Environment.NewLine}" +
            $"When an order is placed{Environment.NewLine}" +
            $"Then the order should be accepted{Environment.NewLine}");
    }
}
