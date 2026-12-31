using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingAnExplicitName : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingAnExplicitName).GetMethod(nameof(TheNameShouldBeUnchanged))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then(DisplayName = "CUSTOM: Keep This 404!")]
    public void TheNameShouldBeUnchanged() =>
        displayName.ShouldBe("CUSTOM: Keep This 404!");
}
