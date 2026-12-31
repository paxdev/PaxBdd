using Shouldly;

namespace PaxBdd.Tests.HandlingMultipleWhens;

public class RunningWithTwoWhens : Specification
{
    private DuplicateWhens specification = null!;
    private Task run = null!;

    [Given]
    public void ASpecificationWithTwoWhens() => specification = new DuplicateWhens();

    [When]
    public void TheSpecificationRuns() => run = specification.InitializeAsync().AsTask();

    [Then]
    public async Task TheErrorShouldBeAnInvalidSpecificationException() =>
        await Should.ThrowAsync<InvalidSpecificationException>(run);

    [Then]
    public async Task TheErrorShouldNameTheSpecification() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).Message.ShouldContain(nameof(DuplicateWhens));

    [Then]
    public async Task TheErrorShouldNameTheFirstWhen() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).Message.ShouldContain("FirstAction");

    [Then]
    public async Task TheErrorShouldNameTheSecondWhen() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).Message.ShouldContain("SecondAction");

    [Then]
    public void NoStepsShouldRun() => specification.Steps.ShouldBeEmpty();

    private sealed class DuplicateWhens : Specification
    {
        public string Steps { get; private set; } = "";

        [Given]
        public void AContext() => Steps += "given,";

        [When]
        public void FirstAction() => Steps += "first when,";

        [When]
        public void SecondAction() => Steps += "second when,";
    }
}
