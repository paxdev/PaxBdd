using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingAcronyms : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingAcronyms).GetMethod(nameof(TheURLShouldBeDisplayedAsAnAcronym))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then]
    public void TheURLShouldBeDisplayedAsAnAcronym() =>
        displayName.ShouldBe("The URL should be displayed as an acronym");
}
