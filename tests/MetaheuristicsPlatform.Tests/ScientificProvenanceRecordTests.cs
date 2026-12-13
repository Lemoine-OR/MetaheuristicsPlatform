using MetaheuristicsPlatform.ReferenceGrade;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ScientificProvenanceRecordTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ScientificProvenanceRecordTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Fingerprint_IsDeterministic_AndSensitiveToBoundary()
    { // Set up the input and exercise the contract under test.
        var first = new ScientificProvenanceRecord(
            "algorithm-id",
            "0.166.0",
            "10.1000/example",
            "exact-literature-reproduction",
            "The platform only adapts generic lifecycle and cancellation integration.");
        var second = first with { };
        var changed = first with { AdaptationBoundary = "A materially different platform adaptation boundary is declared here." };

        Assert.Equal(first.ComputeFingerprint(), second.ComputeFingerprint());
        Assert.NotEqual(first.ComputeFingerprint(), changed.ComputeFingerprint());
        Assert.Equal(64, first.ComputeFingerprint().Length);
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ScientificProvenanceRecordTests.
