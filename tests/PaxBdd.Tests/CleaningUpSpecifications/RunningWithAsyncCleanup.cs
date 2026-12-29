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
        var cleanup = ((IAsyncDisposable)specification).DisposeAsync().AsTask();
        completedBeforeRelease = cleanup.IsCompleted;
        specification.ReleaseCleanup();
        await cleanup;
    }

    [Then]
    public void CleanupIsAwaited() => completedBeforeRelease.ShouldBeFalse();

    [Then]
    public void CleanupRunsOnceAfterTheObservation()
    {
        specification.DisposeCount.ShouldBe(1);
        specification.ObservedWhenDisposed.ShouldBeTrue();
    }

    private sealed class AsyncDisposableSpecification : Specification, IAsyncDisposable
    {
        private readonly TaskCompletionSource release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private bool observed;

        public int DisposeCount { get; private set; }
        public bool ObservedWhenDisposed { get; private set; }

        public void Observe() => observed = true;

        public void ReleaseCleanup() => release.SetResult();

        async ValueTask IAsyncDisposable.DisposeAsync()
        {
            await release.Task;
            DisposeCount++;
            ObservedWhenDisposed = observed;
            GC.SuppressFinalize(this);
        }
    }
}
