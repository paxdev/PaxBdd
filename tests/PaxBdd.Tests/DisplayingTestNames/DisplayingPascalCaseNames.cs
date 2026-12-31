using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingPascalCaseNames : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingPascalCaseNames).GetMethod(nameof(TheOrderShouldBeAccepted))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then]
    public void TheOrderShouldBeAccepted() =>
        displayName.ShouldBe("The order should be accepted");
}
