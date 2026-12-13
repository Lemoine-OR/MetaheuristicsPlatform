using MetaheuristicsPlatform.ReferenceGrade; // Bring the MetaheuristicsPlatform.ReferenceGrade contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class BenchmarkProtocolTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for BenchmarkProtocolTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Protocol_AndResultEnvelope_ValidateReferenceGradeFields() // Verify the scenario for protocol and result envelope validate reference grade fields.
    { // Set up the input and exercise the contract under test.
        var protocol = new BenchmarkProtocol( // Keep the protocol local to the operation that uses it below.
            "protocol-v1", "dataset-sha", new ulong[] { 1, 2, 3 }, 1, 5, TimeSpan.FromSeconds(30)); // Supply this fixed value at argument 1 of BenchmarkProtocol.
        protocol.Validate(); // Check the preconditions enforced by Validate before continuing.

        var result = new BenchmarkResultEnvelope( // Keep the result local to the operation that uses it below.
            protocol.ProtocolId, // Read the protocol id value for BenchmarkResultEnvelope.
            "algorithm-id", // Supply this fixed value at argument 2 of BenchmarkResultEnvelope.
            "0.169.0", // Supply this fixed value at argument 3 of BenchmarkResultEnvelope.
            1UL, // Supply this fixed value at argument 4 of BenchmarkResultEnvelope.
            new[] { new BenchmarkMetric("objective", 12.5, "cost") }, // Supply the ordered entries as one input to the enclosing operation.
            "manifest-sha"); // Supply this fixed value at argument 6 of BenchmarkResultEnvelope.
        result.Validate(); // Check the preconditions enforced by Validate before continuing.

        Assert.Equal(5, protocol.MeasuredRuns); // Compare the observed result with the fixture's expectation.
        Assert.Single(result.Metrics); // Check the expected observation from this scenario.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for BenchmarkProtocolTests.
