using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingAcronyms : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingAcronyms).GetMethod(nameof(TheURLIsValid))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then]
    public void TheURLIsValid() =>
        displayName.ShouldBe("The URL is valid");
}
