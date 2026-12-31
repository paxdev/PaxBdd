using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingPascalCaseNames : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingPascalCaseNames).GetMethod(nameof(EachWordShouldBeSeparate))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then]
    public void EachWordShouldBeSeparate() =>
        displayName.ShouldBe("Each word should be separate");
}
