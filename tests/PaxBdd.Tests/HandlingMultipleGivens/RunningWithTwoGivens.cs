using Shouldly;

namespace PaxBdd.Tests.HandlingMultipleGivens;

public class RunningWithTwoGivens : Specification
{
    private DuplicateGivens specification = null!;
    private Task run = null!;

    [Given]
    public void ASpecificationWithTwoGivens() => specification = new DuplicateGivens();

    [When]
    public void TheSpecificationRuns() => run = specification.InitializeAsync().AsTask();

    [Then]
    public async Task TheErrorShouldBeAnInvalidSpecificationException() =>
        await Should.ThrowAsync<InvalidSpecificationException>(run);

    [Then]
    public async Task TheErrorShouldNameTheSpecification() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).Message.ShouldContain(nameof(DuplicateGivens));

    [Then]
    public async Task TheErrorShouldNameTheFirstGiven() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).Message.ShouldContain("FirstContext");

    [Then]
    public async Task TheErrorShouldNameTheSecondGiven() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).Message.ShouldContain("SecondContext");

    [Then]
    public void NoStepsShouldRun() => specification.Steps.ShouldBeEmpty();

    private sealed class DuplicateGivens : Specification
    {
        public string Steps { get; private set; } = "";

        [Given]
        public void FirstContext() => Steps += "first given,";

        [Given]
        public void SecondContext() => Steps += "second given,";

        [When]
        public void AnAction() => Steps += "when";
    }
}
