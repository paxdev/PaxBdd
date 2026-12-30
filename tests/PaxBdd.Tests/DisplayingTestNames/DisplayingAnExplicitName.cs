using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingAnExplicitName : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingAnExplicitName).GetMethod(nameof(TheNameIsUnchanged))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then(DisplayName = "CUSTOM: Keep This 404!")]
    public void TheNameIsUnchanged() =>
        displayName.ShouldBe("CUSTOM: Keep This 404!");
}
