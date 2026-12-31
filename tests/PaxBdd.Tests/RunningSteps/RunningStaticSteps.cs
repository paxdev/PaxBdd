using Shouldly;

namespace PaxBdd.Tests.RunningSteps;

public class RunningStaticSteps : Specification
{
    private StaticSteps specification = null!;

    [Given]
    public void ASpecificationWithStaticSteps()
    {
        StaticSteps.Steps = "";
        specification = new StaticSteps();
    }

    [When]
    public async Task TheSpecificationRuns() => await specification.InitializeAsync();

    [Then]
    public void StaticGivenAndWhenShouldRunInOrder() => StaticSteps.Steps.ShouldBe("given,when");

    private sealed class StaticSteps : Specification
    {
        public static string Steps = "";

        [Given]
        public static void AContext() => Steps += "given,";

        [When]
        public static void AnAction() => Steps += "when";
    }
}
