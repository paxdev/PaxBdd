using Shouldly;

namespace PaxBdd.Tests.RejectingUnsupportedSteps;

public class RunningAnAsyncVoidWhen : Specification
{
    private InvalidWhen specification = null!;
    private Task run = null!;

    [Given]
    public void AnAsyncVoidStep() => specification = new InvalidWhen();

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
    public async Task TheErrorShouldSayAsyncVoidIsNotAllowed() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).Message.ShouldContain("async void is not allowed");

    [Then]
    public void NoStepsShouldRun() => specification.Steps.ShouldBeEmpty();

    private sealed class InvalidWhen : Specification
    {
        public string Steps { get; private set; } = "";

        [Given]
        public void AContext() => Steps += "given,";

        [When]
        // Deliberately invalid to verify async void steps are rejected.
        // ReSharper disable once AsyncVoidMethod
        public async void AnAction()
        {
            Steps += "when,";
            await Task.CompletedTask;
        }
    }
}
