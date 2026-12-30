using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class ReportingOutputWhenAWhenFails : Specification
{
    private FailingWhen specification = null!;
    private Task run = null!;

    [When]
    public void TheFailingWhenIsRun()
    {
        specification = new FailingWhen();
        run = specification.InitializeAsync().AsTask();
    }

    [Then]
    public async Task TheSetupFailureIsReported()
    {
        (await Should.ThrowAsync<InvalidOperationException>(run)).ShouldBeSameAs(specification.Error);
        specification.GivenRan.ShouldBeTrue();
        TestContext.Current.TestOutputHelper!.Output.ShouldContain(
            $"Given a context{Environment.NewLine}" +
            $"When an action{Environment.NewLine}" +
            $"Then the setup failure is reported{Environment.NewLine}");
    }

    private sealed class FailingWhen : Specification
    {
        public InvalidOperationException Error { get; } = new("When failed");
        public bool GivenRan { get; private set; }

        [Given]
        public void AContext() => GivenRan = true;

        [When]
        public void AnAction() => throw Error;
    }
}
