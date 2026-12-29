using Shouldly;

namespace PaxBdd.Tests.OmittingSteps;

public class RunningWithoutAGivenOrWhen : Specification
{
    [Then]
    public void TheOutcomeRuns() => true.ShouldBeTrue();
}
