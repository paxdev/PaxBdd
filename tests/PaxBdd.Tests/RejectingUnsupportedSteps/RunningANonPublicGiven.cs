using Shouldly;

namespace PaxBdd.Tests.RejectingUnsupportedSteps;

public class RunningANonPublicGiven : Specification
{
    private InvalidGiven specification = null!;
    private Task run = null!;

    [Given]
    public void ANonPublicStep() => specification = new InvalidGiven();

    [When]
    public void TheSpecificationRuns() => run = specification.InitializeAsync().AsTask();

    [Then]
    public async Task TheErrorIsAnInvalidSpecificationException() =>
        await Should.ThrowAsync<InvalidSpecificationException>(run);

    [Then]
    public async Task TheErrorNamesTheSpecification() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).Message.ShouldContain(nameof(InvalidGiven));

    [Then]
    public async Task TheErrorNamesTheStepAndAllowedSignatures()
    {
        var message = (await Should.ThrowAsync<InvalidOperationException>(run)).Message;
        message.ShouldContain("AContext");
        message.ShouldContain("public");
        message.ShouldContain("void, Task or ValueTask");
    }

    [Then]
    public void NoStepsRun() => specification.Steps.ShouldBeEmpty();

    private sealed class InvalidGiven : Specification
    {
        public string Steps { get; private set; } = "";

        [Given]
        private void AContext() => Steps += "given,";

        [When]
        public void AnAction() => Steps += "when,";
    }
}
