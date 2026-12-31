using Shouldly;

namespace PaxBdd.Tests.MarkingImplicitlyUsedSteps;

public class MarkingGivenAndWhenAsImplicitlyUsed : Specification
{
    [Then]
    public void GivenShouldCarryTheImplicitUseMarker() =>
        typeof(GivenAttribute).GetCustomAttributesData()
            .Any(data => data.AttributeType.FullName == "JetBrains.Annotations.MeansImplicitUseAttribute")
            .ShouldBeTrue();

    [Then]
    public void WhenShouldCarryTheImplicitUseMarker() =>
        typeof(WhenAttribute).GetCustomAttributesData()
            .Any(data => data.AttributeType.FullName == "JetBrains.Annotations.MeansImplicitUseAttribute")
            .ShouldBeTrue();
}
