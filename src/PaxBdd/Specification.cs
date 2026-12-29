using Xunit;

namespace PaxBdd;

public abstract class Specification : IAsyncLifetime
{
    public ValueTask InitializeAsync()
    {
        var methods = GetType().GetMethods();
        methods.First(method => Attribute.IsDefined(method, typeof(GivenAttribute))).Invoke(this, null);
        methods.First(method => Attribute.IsDefined(method, typeof(WhenAttribute))).Invoke(this, null);
        return ValueTask.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }
}
