using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingNumbers : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingNumbers).GetMethod(nameof(TheResultShouldBe404WhenMissing))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then]
    public void TheResultShouldBe404WhenMissing() =>
        displayName.ShouldBe("The result should be 404 when missing");
}
