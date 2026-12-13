using MetaheuristicsPlatform.ReferenceGrade; // Bring the MetaheuristicsPlatform.ReferenceGrade contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ScientificProvenanceRecordTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ScientificProvenanceRecordTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Fingerprint_IsDeterministic_AndSensitiveToBoundary() // Verify the scenario for fingerprint is deterministic and sensitive to boundary.
    { // Set up the input and exercise the contract under test.
        var first = new ScientificProvenanceRecord( // Keep the first local to the operation that uses it below.
            "algorithm-id", // Supply this fixed value at argument 1 of ScientificProvenanceRecord.
            "0.166.0", // Supply this fixed value at argument 2 of ScientificProvenanceRecord.
            "10.1000/example", // Supply this fixed value at argument 3 of ScientificProvenanceRecord.
            "exact-literature-reproduction", // Supply this fixed value at argument 4 of ScientificProvenanceRecord.
            "The platform only adapts generic lifecycle and cancellation integration."); // Supply this fixed value at argument 5 of ScientificProvenanceRecord.
        var second = first with { }; // Keep the second local to the operation that uses it below.
        var changed = first with { AdaptationBoundary = "A materially different platform adaptation boundary is declared here." }; // Keep the changed local to the operation that uses it below.

        Assert.Equal(first.ComputeFingerprint(), second.ComputeFingerprint()); // Compare the observed result with the fixture's expectation.
        Assert.NotEqual(first.ComputeFingerprint(), changed.ComputeFingerprint()); // Check that the result differs from the excluded value.
        Assert.Equal(64, first.ComputeFingerprint().Length); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ScientificProvenanceRecordTests.
