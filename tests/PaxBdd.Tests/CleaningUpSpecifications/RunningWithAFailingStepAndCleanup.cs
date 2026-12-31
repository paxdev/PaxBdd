using Shouldly;
using Xunit;

namespace PaxBdd.Tests.CleaningUpSpecifications;

public class RunningWithAFailingStepAndCleanup : Specification
{
    private FailingSpecification specification = null!;
    private Task run = null!;

    [Given]
    public void ASpecificationWithAFailingGivenAndCleanup() => specification = new FailingSpecification();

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

    [Then]
    public void TheCleanupExceptionShouldBeReportedAsAWarning()
    {
        var warnings = TestContext.Current.Warnings;
        warnings.ShouldNotBeNull();
        warnings.ShouldContain(warning => warning.Contains(specification.CleanupError.ToString(), StringComparison.Ordinal));
    }

    private sealed class FailingSpecification : Specification
    {
        public InvalidOperationException Error { get; } = new("Given failed");
        public IOException CleanupError { get; } = new("Cleanup failed");
        public int DisposeCount { get; private set; }

        [Given]
        public void AContext() => throw Error;

        public override async ValueTask DisposeAsync()
        {
            DisposeCount++;
            await base.DisposeAsync();
            throw CleanupError;
        }
    }
}
