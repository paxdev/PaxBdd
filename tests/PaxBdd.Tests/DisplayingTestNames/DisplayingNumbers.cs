using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingNumbers : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingNumbers).GetMethod(nameof(Returns404WhenMissing))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then]
    public void Returns404WhenMissing() =>
        displayName.ShouldBe("Returns 404 when missing");
}
