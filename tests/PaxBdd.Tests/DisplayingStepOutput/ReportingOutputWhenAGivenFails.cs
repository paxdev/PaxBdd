using Shouldly;
using Xunit;

namespace PaxBdd.Tests.DisplayingStepOutput;

public class ReportingOutputWhenAGivenFails : Specification
{
    private FailingGiven specification = null!;
    private Task run = null!;

    [When]
    public void TheFailingGivenIsRun()
    {
        specification = new FailingGiven();
        run = specification.InitializeAsync().AsTask();
    }

    [Then]
    public async Task TheSetupFailureIsReported()
    {
        (await Should.ThrowAsync<InvalidOperationException>(run)).ShouldBeSameAs(specification.Error);
        specification.WhenRan.ShouldBeFalse();
        TestContext.Current.TestOutputHelper!.Output.ShouldContain(
            $"Given a context{Environment.NewLine}" +
            $"When an action{Environment.NewLine}" +
            $"Then the setup failure is reported{Environment.NewLine}");
    }

    private sealed class FailingGiven : Specification
    {
        public InvalidOperationException Error { get; } = new("Given failed");
        public bool WhenRan { get; private set; }

        [Given]
        public void AContext() => throw Error;

        [When]
        public void AnAction() => WhenRan = true;
    }
}
