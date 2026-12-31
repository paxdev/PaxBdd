using System.Runtime.CompilerServices;
using Shouldly;
using Xunit;

namespace PaxBdd.Tests.ReportingSourceLocations;

public class ReportingAThenSourceLocation : Specification
{
    [Then] public void TheSourceLocationIsReported() => CheckSourceLocation();

    private static void CheckSourceLocation(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
    {
        var testCase = TestContext.Current.TestCase!;
        testCase.SourceFilePath.ShouldBe(filePath);
        testCase.SourceLineNumber.ShouldBe(lineNumber);
    }
}
