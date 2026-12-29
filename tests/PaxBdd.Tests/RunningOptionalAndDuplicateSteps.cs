using Shouldly;

namespace PaxBdd.Tests;

public class RunningWithoutAGiven : Specification
{
    private string steps = "";

    [When]
    public void AnAction() => steps += "when";

    [Then]
    public void TheActionRuns() => steps.ShouldBe("when");
}

public class RunningWithoutAWhen : Specification
{
    private string steps = "";

    [Given]
    public void AContext() => steps += "given";

    [Then]
    public void TheContextRuns() => steps.ShouldBe("given");
}

public class RunningWithoutAGivenOrWhen : Specification
{
    [Then]
    public void TheOutcomeRuns() => true.ShouldBeTrue();
}

public class RunningWithTwoGivens : Specification
{
    private DuplicateGivens specification = null!;
    private Task run = null!;

    [Given]
    public void ASpecificationWithTwoGivens() => specification = new DuplicateGivens();

    [When]
    public void TheSpecificationRuns() => run = specification.InitializeAsync().AsTask();

    [Then]
    public async Task TheErrorNamesTheFirstGiven() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).Message.ShouldContain("FirstContext");

    [Then]
    public async Task TheErrorNamesTheSecondGiven() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).Message.ShouldContain("SecondContext");

    [Then]
    public void NoStepsRun() => specification.Steps.ShouldBeEmpty();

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

public class RunningWithTwoWhens : Specification
{
    private DuplicateWhens specification = null!;
    private Task run = null!;

    [Given]
    public void ASpecificationWithTwoWhens() => specification = new DuplicateWhens();

    [When]
    public void TheSpecificationRuns() => run = specification.InitializeAsync().AsTask();

    [Then]
    public async Task TheErrorNamesTheFirstWhen() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).Message.ShouldContain("FirstAction");

    [Then]
    public async Task TheErrorNamesTheSecondWhen() =>
        (await Should.ThrowAsync<InvalidOperationException>(run)).Message.ShouldContain("SecondAction");

    [Then]
    public void NoStepsRun() => specification.Steps.ShouldBeEmpty();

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
