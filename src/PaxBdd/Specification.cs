using System.Reflection;
using System.Runtime.CompilerServices;
using Xunit;

namespace PaxBdd;

public abstract class Specification : IAsyncLifetime
{
    private const string supportedStepSignature = "public and return void, Task or ValueTask";

    public async ValueTask InitializeAsync()
    {
        try
        {
            var givenStep = FindStep(typeof(GivenAttribute));
            var whenStep = FindStep(typeof(WhenAttribute));
            var steps = new[] { givenStep, whenStep }.OfType<MethodInfo>().ToArray();

            SpecificationOutput.Write(GetType(), givenStep, whenStep);
            await RunStepsAsync(steps);
        }
        catch
        {
            try
            {
                await DisposeAsync();
            }
            catch (Exception cleanupException)
            {
                TestContext.Current.AddWarning(cleanupException.ToString());
            }

            throw;
        }
    }

    private async ValueTask RunStepsAsync(MethodInfo[] steps)
    {
        foreach (var step in steps)
            ValidateStep(step);

        foreach (var step in steps)
            await RunStepAsync(step);
    }

    private MethodInfo? FindStep(Type attributeType)
    {
        var methods = GetType().GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(method => Attribute.IsDefined(method, attributeType))
            .ToArray();

        if (methods.Length > 1)
            throw new InvalidSpecificationException(GetType(),
                $"Multiple [{attributeType.Name.Replace("Attribute", "")}] steps: {string.Join(", ", methods.Select(method => method.Name))}.");

        return methods.SingleOrDefault();
    }

    private void ValidateStep(MethodInfo method)
    {
        if (!method.IsPublic)
            throw new InvalidSpecificationException(GetType(),
                $"Step {method.Name} must be {supportedStepSignature}.");

        if (method.ReturnType == typeof(void) &&
            method.IsDefined(typeof(AsyncStateMachineAttribute), inherit: false))
            throw new InvalidSpecificationException(GetType(),
                $"Step {method.Name} is async void; async void is not allowed. Steps must be {supportedStepSignature}.");

        if (method.ReturnType != typeof(void) &&
            method.ReturnType != typeof(Task) &&
            method.ReturnType != typeof(ValueTask))
            throw new InvalidSpecificationException(GetType(),
                $"Step {method.Name} has return type {method.ReturnType}; steps must be {supportedStepSignature}.");
    }

    private ValueTask RunStepAsync(MethodInfo method)
    {
        return method.Invoke(this, BindingFlags.DoNotWrapExceptions, null, null, null) switch
        {
            Task task => new ValueTask(task),
            ValueTask valueTask => valueTask,
            _ => ValueTask.CompletedTask
        };
    }

    public virtual ValueTask DisposeAsync()
    {
        if (this is IDisposable disposable)
            disposable.Dispose();

        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }
}
