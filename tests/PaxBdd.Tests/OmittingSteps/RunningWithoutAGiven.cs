using Shouldly;

namespace PaxBdd.Tests.OmittingSteps;

public class RunningWithoutAGiven : Specification
{
    private string steps = "";

    [When]
    public void AnAction() => steps += "when";

    [Then]
    public void TheActionShouldRun() => steps.ShouldBe("when");
}
