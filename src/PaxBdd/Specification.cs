using Xunit;

namespace PaxBdd;

public abstract class Specification : IAsyncLifetime
{
    public async ValueTask InitializeAsync()
    {
        await RunStepAsync(typeof(GivenAttribute));
        await RunStepAsync(typeof(WhenAttribute));
    }

    private async ValueTask RunStepAsync(Type attributeType)
    {
        var method = GetType().GetMethods().First(method => Attribute.IsDefined(method, attributeType));
        var result = method.Invoke(this, null);
        if (result is Task task)
        {
            await task;
        }
        else if (result is ValueTask valueTask)
        {
            await valueTask;
        }
    }

    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }
}
