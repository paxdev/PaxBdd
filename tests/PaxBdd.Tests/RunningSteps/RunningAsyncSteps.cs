using Shouldly;
using Xunit;

namespace PaxBdd.Tests.RunningSteps;

public class RunningAsyncSteps : Specification
{
    private string steps = "";

    [Given]
    public async Task AnAsyncContext()
    {
        await Task.Delay(50, TestContext.Current.CancellationToken);
        steps += "given,";
    }

    [When]
    public async ValueTask AnAsyncAction()
    {
        await Task.Delay(50, TestContext.Current.CancellationToken);
        steps += "when";
    }

    [Then]
    public void EachStepShouldFinishBeforeTheNext() =>
        steps.ShouldBe("given,when");
}
