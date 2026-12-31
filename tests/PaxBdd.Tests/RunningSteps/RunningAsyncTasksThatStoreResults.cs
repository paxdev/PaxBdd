using Shouldly;

namespace PaxBdd.Tests.RunningSteps;

public class RunningAsyncTasksThatStoreResults : Specification
{
    private int context;
    private int result;

    [Given]
    public async Task AContext() => context = await Task.FromResult(1);

    [When]
    public async Task AnAction() => result = await Task.FromResult(context + 1);

    [Then]
    public void TheResultShouldBeStored() => result.ShouldBe(2);
}
