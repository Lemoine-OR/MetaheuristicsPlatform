using MetaheuristicsPlatform.ReferenceGrade;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class BenchmarkProtocolTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for BenchmarkProtocolTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Protocol_AndResultEnvelope_ValidateReferenceGradeFields()
    { // Set up the input and exercise the contract under test.
        var protocol = new BenchmarkProtocol(
            "protocol-v1", "dataset-sha", new ulong[] { 1, 2, 3 }, 1, 5, TimeSpan.FromSeconds(30));
        protocol.Validate();

        var result = new BenchmarkResultEnvelope(
            protocol.ProtocolId,
            "algorithm-id",
            "0.169.0",
            1UL,
            new[] { new BenchmarkMetric("objective", 12.5, "cost") },
            "manifest-sha");
        result.Validate();

        Assert.Equal(5, protocol.MeasuredRuns);
        Assert.Single(result.Metrics);
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for BenchmarkProtocolTests.
