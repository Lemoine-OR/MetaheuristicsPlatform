using MetaheuristicsPlatform.ReferenceGrade;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ReproducibilityManifestTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ReproducibilityManifestTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void CanonicalFingerprint_IsStable()
    { // Set up the input and exercise the contract under test.
        var manifest = new ReproducibilityManifest(
            "algorithm-id", "0.167.0", 42UL,
            "params-sha", "dataset-sha", "provenance-sha", "net10.0");

        string first = manifest.CanonicalFingerprint();
        string second = manifest.CanonicalFingerprint();

        Assert.Equal(first, second);
        Assert.Equal(64, first.Length);
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ReproducibilityManifestTests.
