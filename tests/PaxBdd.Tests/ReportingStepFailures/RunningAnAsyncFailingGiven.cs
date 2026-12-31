using Shouldly;

namespace PaxBdd.Tests.ReportingStepFailures;

public class RunningAnAsyncFailingGiven : Specification
{
    private FailingGiven specification = null!;
    private Task run = null!;

    [Given]
    public void ASpecificationWithAFailingGiven() => specification = new FailingGiven();

    [When]
    public void TheSpecificationRuns() => run = specification.InitializeAsync().AsTask();

    [Then]
    public async Task TheOriginalExceptionShouldBeReported() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).ShouldBeSameAs(specification.Error);

    [Then]
    public async Task TheWhenShouldNotRun()
    {
        await Task.WhenAny(run);
        specification.WhenRan.ShouldBeFalse();
    }

    private sealed class FailingGiven : Specification
    {
        public InvalidOperationException Error { get; } = new("Given failed");
        public bool WhenRan { get; private set; }

        [Given]
        public async Task AContext()
        {
            await Task.Yield();
            throw Error;
        }

        [When]
        public void AnAction() => WhenRan = true;
    }
}
