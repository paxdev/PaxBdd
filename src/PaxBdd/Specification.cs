using System.Reflection;
using System.Runtime.CompilerServices;
using Xunit;

namespace PaxBdd;

public abstract class Specification : IAsyncLifetime
{
    public async ValueTask InitializeAsync()
    {
        var given = FindStep(typeof(GivenAttribute));
        var when = FindStep(typeof(WhenAttribute));

        if (given is not null)
            ValidateStep(given);
        if (when is not null)
            ValidateStep(when);

        if (given is not null)
            await RunStepAsync(given);
        if (when is not null)
            await RunStepAsync(when);
    }

    private MethodInfo? FindStep(Type attributeType)
    {
        var methods = GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(method => Attribute.IsDefined(method, attributeType))
            .ToArray();

        if (methods.Length > 1)
            throw new InvalidOperationException(
                $"Multiple [{attributeType.Name.Replace("Attribute", "")}] steps: {string.Join(", ", methods.Select(method => method.Name))}.");

        return methods.SingleOrDefault();
    }

    private static void ValidateStep(MethodInfo method)
    {
        if (!method.IsPublic)
            throw new InvalidOperationException(
                $"Step {method.Name} must be public and return void, Task or ValueTask.");

        if (method.ReturnType == typeof(void) &&
            method.IsDefined(typeof(AsyncStateMachineAttribute), inherit: false))
            throw new InvalidOperationException(
                $"Step {method.Name} is async void; async void is not allowed. Steps must be public and return void, Task or ValueTask.");

        if (method.ReturnType != typeof(void) &&
            method.ReturnType != typeof(Task) &&
            method.ReturnType != typeof(ValueTask))
            throw new InvalidOperationException(
                $"Step {method.Name} has return type {method.ReturnType}; it must be public and return void, Task or ValueTask.");
    }

    private ValueTask RunStepAsync(MethodInfo method)
    {
        return method.Invoke(this, BindingFlags.DoNotWrapExceptions, null, null, null) switch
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
