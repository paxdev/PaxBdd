using System.Reflection;
using Xunit;
using Xunit.v3;

namespace PaxBdd;

internal static class SpecificationOutput
{
    public static void Write(Type specificationType, MethodInfo? givenStep, MethodInfo? whenStep)
    {
        var context = TestContext.Current;
        var testMethod = (context.TestMethod as IXunitTestMethod)?.Method;
        if (testMethod?.ReflectedType != specificationType || context.TestOutputHelper is not { } output)
            return;

        var thenAttribute = testMethod.GetCustomAttribute<ThenAttribute>();
        if (thenAttribute is null)
            return;

        var thenName = CustomAttributeData.GetCustomAttributes(testMethod)
            .Where(attribute => attribute.AttributeType == typeof(ThenAttribute))
            .SelectMany(attribute => attribute.NamedArguments)
            .Any(argument => argument.MemberName == nameof(ThenAttribute.DisplayName))
                ? thenAttribute.DisplayName
                : MethodNameFormatter.ToSentence(testMethod.Name);

        if (givenStep is not null)
            output.WriteLine($"Given {MethodNameFormatter.ToSentence(givenStep.Name)}");
        if (whenStep is not null)
            output.WriteLine($"When {MethodNameFormatter.ToSentence(whenStep.Name)}");

        output.WriteLine($"Then {thenName}");
    }
}
