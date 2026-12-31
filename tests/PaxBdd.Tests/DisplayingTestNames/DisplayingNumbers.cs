using Shouldly;

namespace PaxBdd.Tests.DisplayingTestNames;

public class DisplayingNumbers : Specification
{
    private string? displayName;

    [When]
    public void TheTestNameIsRead() =>
        displayName = ((ThenAttribute)Attribute.GetCustomAttribute(
            typeof(DisplayingNumbers).GetMethod(nameof(The404ShouldBeASeparateWord))!,
            typeof(ThenAttribute))!).DisplayName;

    [Then]
    public void The404ShouldBeASeparateWord() =>
        displayName.ShouldBe("The 404 should be a separate word");
}
