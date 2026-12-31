using System.Diagnostics;
using System.Text.Json;
using Shouldly;

namespace PaxBdd.Tests.SkippingThens;

public class RunningASkippedThen : Specification
{
    private JsonElement[] messages = [];
    private int exitCode;

    [When]
    public async Task TheSkippedThenIsRun()
    {
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        start.ArgumentList.Add(typeof(RunningASkippedThen).Assembly.Location);
        start.ArgumentList.Add("-class");
        start.ArgumentList.Add(typeof(SkippedSpecification).FullName!);
        start.ArgumentList.Add("-reporter");
        start.ArgumentList.Add("json");
        start.ArgumentList.Add("-noAutoReporters");
        start.ArgumentList.Add("-noColor");

        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        exitCode = process.ExitCode;
        (await error).ShouldBeEmpty();
        messages = (await output).Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => JsonDocument.Parse(line).RootElement.Clone())
            .ToArray();
    }

    [Then]
    public void TheThenIsReportedAsSkippedWithItsSentenceAndReason()
    {
        exitCode.ShouldBe(0);
        var testCase = messages.Single(message => message.GetProperty("$type").GetString() == "test-case-starting");
        testCase.GetProperty("TestCaseDisplayName").GetString().ShouldBe("The order is accepted");
        var skipped = messages.Single(message => message.GetProperty("$type").GetString() == "test-skipped");
        skipped.GetProperty("Reason").GetString().ShouldBe("Not ready");
    }

    public class SkippedSpecification : Specification
    {
        [Then(Skip = "Not ready")]
        public void TheOrderIsAccepted() { }
    }
}
