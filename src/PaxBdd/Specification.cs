using Xunit;

namespace PaxBdd;

public abstract class Specification : IAsyncLifetime
{
    public async ValueTask InitializeAsync()
    {
        await RunStepAsync(typeof(GivenAttribute));
        await RunStepAsync(typeof(WhenAttribute));
    }

    private ValueTask RunStepAsync(Type attributeType)
    {
        var method = GetType().GetMethods().First(method => Attribute.IsDefined(method, attributeType));
        return method.Invoke(this, null) switch
        {
            Task task => new ValueTask(task),
            ValueTask valueTask => valueTask,
            null => ValueTask.CompletedTask,
            _ => throw new InvalidOperationException(
                $"Step {method.Name} has return type {method.ReturnType}; supported types are void, Task or ValueTask.")
        };
    }

    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }
}
