using Shouldly;

namespace PaxBdd.Tests.CleaningUpSpecifications;

public class RunningWithAFailingWhen : Specification
{
    private FailingSpecification specification = null!;
    private Task run = null!;

    [Given]
    public void ASpecificationWithAFailingWhen() => specification = new FailingSpecification();

    [When]
    public async Task TheSpecificationRuns()
    {
        run = specification.InitializeAsync().AsTask();
        await Task.WhenAny(run);
        await ((IAsyncDisposable)specification).DisposeAsync();
    }

    [Then]
    public void CleanupRunsOnce() => specification.DisposeCount.ShouldBe(1);

    [Then]
    public async Task TheOriginalExceptionIsReported() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).ShouldBeSameAs(specification.Error);

    private sealed class FailingSpecification : Specification, IDisposable
    {
        public InvalidOperationException Error { get; } = new("When failed");
        public int DisposeCount { get; private set; }

        [When]
        public void AnAction() => throw Error;

        public void Dispose()
        {
            DisposeCount++;
            GC.SuppressFinalize(this);
        }
    }
}
