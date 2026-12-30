using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingSingleLetterWords : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingSingleLetterWords).GetMethod(nameof(TheResultIsAString))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then]
    public void TheResultIsAString() =>
        displayName.ShouldBe("The result is a string");
}
