using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingSingleLetterWords : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingSingleLetterWords).GetMethod(nameof(TheResultShouldBeAString))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then]
    public void TheResultShouldBeAString() =>
        displayName.ShouldBe("The result should be a string");
}
