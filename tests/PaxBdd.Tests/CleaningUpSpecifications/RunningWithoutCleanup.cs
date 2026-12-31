using Shouldly;

namespace PaxBdd.Tests.CleaningUpSpecifications;

public class RunningWithoutCleanup : Specification
{
    private OrdinarySpecification specification = null!;

    [Given]
    public void ASpecificationWithoutCleanup() => specification = new OrdinarySpecification();

    [When]
    public async Task TheSpecificationRuns()
    {
        await specification.InitializeAsync();
        await ((IAsyncDisposable)specification).DisposeAsync();
    }

    [Then]
    public void TheSpecificationShouldRunNormally() => specification.Ran.ShouldBeTrue();

    private sealed class OrdinarySpecification : Specification
    {
        public bool Ran { get; private set; }

        [When]
        public void AnAction() => Ran = true;
    }
}
