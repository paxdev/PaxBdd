using Shouldly;

namespace PaxBdd.Tests.RejectingUnsupportedSteps;

public class RunningAnUnsupportedStep : Specification
{
    private ReturnsAValue specification = null!;
    private Task run = null!;

    [Given]
    public void AStepThatReturnsAValue() => specification = new ReturnsAValue();

    [When]
    public void TheSpecificationRuns() => run = specification.InitializeAsync().AsTask();

    [Then]
    public async Task TheErrorShouldBeAnInvalidSpecificationException() =>
        (await Should.ThrowAsync<InvalidSpecificationException>(run)).ShouldBeAssignableTo<InvalidOperationException>();

    [Then]
    public async Task TheErrorShouldNameTheSpecification() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).Message.ShouldContain(nameof(ReturnsAValue));

    [Then]
    public async Task TheErrorShouldNameTheStep() =>
        (await Should.ThrowAsync<InvalidOperationException>(run))
            .Message.ShouldContain("AContext");

    [Then]
    public async Task TheErrorShouldListTheSupportedReturnTypes() =>
        (await Should.ThrowAsync<InvalidOperationException>(run))
            .Message.ShouldContain("void, Task or ValueTask");

    private sealed class ReturnsAValue : Specification
    {
        private int value;

        [Given]
        public ValueTask<int> AContext() => ValueTask.FromResult(++value);

        [When]
        public void AnAction() => value++;
    }
}
