using Shouldly;
using Xunit;

namespace PaxBdd.Tests;

public class AnUnsupportedStep
{
    [Fact]
    public async Task ReportsItsNameAndTheSupportedReturnTypes()
    {
        var thrown = await Should.ThrowAsync<InvalidOperationException>(
            () => new ReturnsAValue().InitializeAsync().AsTask());

        thrown.Message.ShouldContain("AContext");
        thrown.Message.ShouldContain("void, Task or ValueTask");
    }

    private sealed class ReturnsAValue : Specification
    {
        private int value;

        [Given]
        public ValueTask<int> AContext() => ValueTask.FromResult(++value);

        [When]
        public void AnAction() => value++;
    }
}
