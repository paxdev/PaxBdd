using Shouldly;

namespace PaxBdd.Tests.CleaningUpSpecifications;

public class RunningWithSynchronousCleanup : Specification
{
    private DisposableSpecification specification = null!;

    [Given]
    public void ASpecificationWithSynchronousCleanup() => specification = new DisposableSpecification();

    [When]
    public async Task TheSpecificationRuns()
    {
        await specification.InitializeAsync();
        specification.Observe();
        await ((IAsyncDisposable)specification).DisposeAsync();
    }

    [Then]
    public void CleanupRunsOnce() => specification.DisposeCount.ShouldBe(1);

    [Then]
    public void CleanupRunsAfterTheObservation() => specification.ObservedWhenDisposed.ShouldBeTrue();

    private sealed class DisposableSpecification : Specification, IDisposable
    {
        private bool observed;

        public int DisposeCount { get; private set; }
        public bool ObservedWhenDisposed { get; private set; }

        public void Observe() => observed = true;

        public void Dispose()
        {
            DisposeCount++;
            ObservedWhenDisposed = observed;
            GC.SuppressFinalize(this);
        }
    }
}
