using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingAcronyms : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingAcronyms).GetMethod(nameof(TheURLShouldBeValid))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then]
    public void TheURLShouldBeValid() =>
        displayName.ShouldBe("The URL should be valid");
}
