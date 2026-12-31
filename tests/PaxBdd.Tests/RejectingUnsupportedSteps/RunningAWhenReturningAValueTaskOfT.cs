using Shouldly;

namespace PaxBdd.Tests.RejectingUnsupportedSteps;

public class RunningAWhenReturningAValueTaskOfT : Specification
{
    private InvalidWhen specification = null!;
    private Task run = null!;

    [Given]
    public void AStepReturningAResult() => specification = new InvalidWhen();

    [When]
    public void TheSpecificationRuns() => run = specification.InitializeAsync().AsTask();

    [Then]
    public async Task TheErrorShouldNameTheStepAndAllowedSignatures()
    {
        var message = (await Should.ThrowAsync<InvalidOperationException>(run)).Message;
        message.ShouldContain("AnAction");
        message.ShouldContain("public");
        message.ShouldContain("void, Task or ValueTask");
    }

    [Then]
    public void NoStepsShouldRun() => specification.Steps.ShouldBeEmpty();

    private sealed class InvalidWhen : Specification
    {
        public string Steps { get; private set; } = "";

        [Given]
        public void AContext() => Steps += "given,";

        [When]
        public ValueTask<int> AnAction()
        {
            Steps += "when,";
            return ValueTask.FromResult(1);
        }
    }
}
