using MetaheuristicsPlatform.ReferenceGrade; // Bring the MetaheuristicsPlatform.ReferenceGrade contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ReproducibilityManifestTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ReproducibilityManifestTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void CanonicalFingerprint_IsStable()
    { // Set up the input and exercise the contract under test.
        var manifest = new ReproducibilityManifest(
            "algorithm-id", "0.167.0", 42UL, // Supply this fixed value at argument 1 of ReproducibilityManifest.
            "params-sha", "dataset-sha", "provenance-sha", "net10.0"); // Supply this fixed value at argument 4 of ReproducibilityManifest.

        string first = manifest.CanonicalFingerprint();
        string second = manifest.CanonicalFingerprint();

        Assert.Equal(first, second); // Compare the observed result with the fixture's expectation.
        Assert.Equal(64, first.Length); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ReproducibilityManifestTests.
