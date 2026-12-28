using Shouldly;
using Xunit;

namespace PaxBdd.Tests;

public class AssertionDependencyTests
{
    [Fact]
    public void XunitAssertionsAreNotAvailable()
    {
        Type.GetType("Xunit.Assert, xunit.v3.assert").ShouldBeNull();
    }
}
