using Shouldly;

namespace PaxBdd.Tests.OmittingSteps;

public class RunningWithoutAWhen : Specification
{
    private string steps = "";

    [Given]
    public void AContext() => steps += "given";

    [Then]
    public void TheContextShouldRun() => steps.ShouldBe("given");
}
