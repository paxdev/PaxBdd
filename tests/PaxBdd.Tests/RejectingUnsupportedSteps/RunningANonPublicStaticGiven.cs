using Shouldly;

namespace PaxBdd.Tests.RejectingUnsupportedSteps;

public class RunningANonPublicStaticGiven : Specification
{
    private InvalidGiven specification = null!;
    private Task run = null!;

    [Given]
    public void AStepWithANonPublicStaticGiven()
    {
        InvalidGiven.Steps = "";
        specification = new InvalidGiven();
    }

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
    public void NoStepsShouldRun() => InvalidGiven.Steps.ShouldBeEmpty();

    private sealed class InvalidGiven : Specification
    {
        public static string Steps = "";

        [Given]
        private static void AContext() => Steps += "given,";

        [When]
        public static void AnAction() => Steps += "when";
    }
}
