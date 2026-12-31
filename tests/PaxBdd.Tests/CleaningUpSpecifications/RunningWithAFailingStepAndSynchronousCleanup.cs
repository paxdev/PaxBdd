using Shouldly;
using Xunit;

namespace PaxBdd.Tests.CleaningUpSpecifications;

public class RunningWithAFailingStepAndSynchronousCleanup : Specification
{
    private FailingSpecification specification = null!;
    private Task run = null!;

    [Given]
    public void ASpecificationWithAFailingWhenAndCleanup() => specification = new FailingSpecification();

    [When]
    public async Task TheSpecificationRuns()
    {
        run = specification.InitializeAsync().AsTask();
        await Task.WhenAny(run);
    }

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

    private sealed class FailingSpecification : Specification, IDisposable
    {
        public InvalidOperationException Error { get; } = new("When failed");
        public IOException CleanupError { get; } = new("Cleanup failed");

        [When]
        public void AnAction() => throw Error;

        public void Dispose() => throw CleanupError;
    }
}
