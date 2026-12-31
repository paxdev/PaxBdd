using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingSingleLetterWords : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingSingleLetterWords).GetMethod(nameof(ASingleLetterShouldBeAWord))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then]
    public void ASingleLetterShouldBeAWord() =>
        displayName.ShouldBe("A single letter should be a word");
}
