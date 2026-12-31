using Shouldly;

namespace PaxBdd.Tests.ReportingStepFailures;

public class RunningAFailingWhen : Specification
{
    private FailingWhen specification = null!;
    private Task run = null!;

    [Given]
    public void ASpecificationWithAFailingWhen() => specification = new FailingWhen();

    [When]
    public void TheSpecificationRuns() => run = specification.InitializeAsync().AsTask();

    [Then]
    public async Task TheOriginalExceptionShouldBeReported() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).ShouldBeSameAs(specification.Error);

    private sealed class FailingWhen : Specification
    {
        public InvalidOperationException Error { get; } = new("When failed");

        [When]
        public void AnAction() => throw Error;
    }
}
