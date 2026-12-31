using System.Diagnostics;
using System.Linq;
using Shouldly;
using Xunit;

namespace PaxBdd.Tests.MarkingImplicitlyUsedSteps;

public class MarkingGivenAndWhenAsImplicitlyUsed
{
    [Fact]
    public void GivenAndWhenAreMarkedAsImplicitlyUsed()
    {
        var attributes = new[] { typeof(GivenAttribute), typeof(WhenAttribute) };

        foreach (var attribute in attributes)
        {
            attribute.GetCustomAttributesData()
                .Any(data => data.AttributeType.FullName == "JetBrains.Annotations.MeansImplicitUseAttribute")
                .ShouldBeTrue();
        }

        var meansImplicitUse = typeof(GivenAttribute).Assembly.GetType("JetBrains.Annotations.MeansImplicitUseAttribute");
        meansImplicitUse.ShouldNotBeNull();
        meansImplicitUse!.IsNotPublic.ShouldBeTrue();
        meansImplicitUse.GetCustomAttributesData()
            .Any(data => data.AttributeType == typeof(ConditionalAttribute))
            .ShouldBeFalse();
    }
}
