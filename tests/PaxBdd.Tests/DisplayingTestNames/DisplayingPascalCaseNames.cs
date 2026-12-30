using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingPascalCaseNames : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingPascalCaseNames).GetMethod(nameof(TheOrderIsAccepted))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then]
    public void TheOrderIsAccepted() =>
        displayName.ShouldBe("The order is accepted");
}
