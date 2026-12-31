using Shouldly;

namespace PaxBdd.Tests.RunningSteps;

public class RunningASpecification : Specification
{
    private string steps = "";

    [Given]
    public void AContext() => steps += "given,";

    [When]
    public void AnAction() => steps += "when";

    [Then]
    public void TheStepsShouldRunInOrder() =>
        steps.ShouldBe("given,when");
}
