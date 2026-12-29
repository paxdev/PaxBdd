using Shouldly;

namespace PaxBdd.Tests;

public class RunningASpecification : Specification
{
    private string steps = "";

    [Given]
    public void AContext() => steps += "given,";

    [When]
    public void AnAction() => steps += "when";

    [Then]
    public void TheStepsRunInOrder() =>
        steps.ShouldBe("given,when");
}
