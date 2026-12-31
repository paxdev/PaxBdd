using Shouldly;

namespace PaxBdd.Tests.CleaningUpSpecifications;

public class RunningWithAsyncCleanup : Specification
{
    private AsyncDisposableSpecification specification = null!;
    private bool completedBeforeRelease;

    [Given]
    public void ASpecificationWithAsyncCleanup() => specification = new AsyncDisposableSpecification();

    [When]
    public async Task TheSpecificationRuns()
    {
        await specification.InitializeAsync();
        specification.Observe();
        var cleanup = specification.DisposeAsync().AsTask();
        completedBeforeRelease = cleanup.IsCompleted;
        specification.ReleaseCleanup();
        await cleanup;
    }

    [Then]
    public void CleanupShouldBeAwaited() => completedBeforeRelease.ShouldBeFalse();

    [Then]
    public void CleanupShouldRunOnceAfterTheObservation()
    {
        specification.DisposeCount.ShouldBe(1);
        specification.ObservedWhenDisposed.ShouldBeTrue();
    }

    private sealed class AsyncDisposableSpecification : Specification
    {
        private readonly TaskCompletionSource release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private bool observed;

        public int DisposeCount { get; private set; }
        public bool ObservedWhenDisposed { get; private set; }

        public void Observe() => observed = true;

        public void ReleaseCleanup() => release.SetResult();

        public override async ValueTask DisposeAsync()
        {
            await release.Task;
            DisposeCount++;
            ObservedWhenDisposed = observed;
            await base.DisposeAsync();
        }
    }
}
