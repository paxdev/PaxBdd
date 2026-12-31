using Shouldly;

namespace PaxBdd.Tests.RejectingUnsupportedSteps;

public class RunningAGivenReturningAValueTaskOfT : Specification
{
    private InvalidGiven specification = null!;
    private Task run = null!;

    [Given]
    public void AStepReturningAResult() => specification = new InvalidGiven();

    [When]
    public void TheSpecificationRuns() => run = specification.InitializeAsync().AsTask();

    [Then]
    public async Task TheErrorShouldNameTheStepAndAllowedSignatures()
    {
        var message = (await Should.ThrowAsync<InvalidOperationException>(run)).Message;
        message.ShouldContain("AContext");
        message.ShouldContain("public");
        message.ShouldContain("void, Task or ValueTask");
    }

    [Then]
    public void NoStepsShouldRun() => specification.Steps.ShouldBeEmpty();

    private sealed class InvalidGiven : Specification
    {
        public string Steps { get; private set; } = "";

        [Given]
        public ValueTask<int> AContext()
        {
            Steps += "given,";
            return ValueTask.FromResult(1);
        }

        [When]
        public void AnAction() => Steps += "when,";
    }
}
