using Shouldly;

namespace PaxBdd.Tests.CleaningUpSpecifications;

public class RunningWithAFailingGivenAndAsyncCleanup : Specification
{
    private FailingSpecification specification = null!;
    private Task run = null!;

    [Given]
    public void ASpecificationWithAFailingGiven() => specification = new FailingSpecification();

    [When]
    public async Task TheSpecificationRuns()
    {
        run = specification.InitializeAsync().AsTask();
        await Task.WhenAny(run);
    }

    [Then]
    public void CleanupShouldRunOnce() => specification.DisposeCount.ShouldBe(1);

    [Then]
    public async Task TheOriginalExceptionShouldBeReported() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).ShouldBeSameAs(specification.Error);

    private sealed class FailingSpecification : Specification
    {
        public InvalidOperationException Error { get; } = new("Given failed");
        public int DisposeCount { get; private set; }

        [Given]
        public void AContext() => throw Error;

        public override async ValueTask DisposeAsync()
        {
            await Task.Yield();
            DisposeCount++;
            await base.DisposeAsync();
        }
    }
}
