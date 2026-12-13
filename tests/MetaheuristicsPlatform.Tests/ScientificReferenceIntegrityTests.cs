using MetaheuristicsPlatform.ReferenceGrade; // Bring the MetaheuristicsPlatform.ReferenceGrade contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ScientificReferenceIntegrityTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ScientificReferenceIntegrityTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void NormalizeDoi_ProducesCanonicalIdentity_AndFingerprintIsStable() // Verify the scenario for normalize doi produces canonical identity and fingerprint is stable.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1007/s10107-003-0395-5", // Supply the expected value from the fixture's contract.
            ScientificReferenceIntegrity.NormalizeDoi("https://doi.org/10.1007/s10107-003-0395-5")); // Read the observed result to compare against the expectation.

        var refs = new[] // Keep the refs local to the operation that uses it below.
        { // List the values in the order expected by the receiving operation.
            new LockedScientificReference("lb", "10.1007/s10107-003-0395-5", "Fischetti and Lodi (2003).") // Set entry 0 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        string first = ScientificReferenceIntegrity.ComputeReferenceSetFingerprint(refs); // Keep the first local to the operation that uses it below.
        string second = ScientificReferenceIntegrity.ComputeReferenceSetFingerprint(refs); // Keep the second local to the operation that uses it below.
        Assert.Equal(first, second); // Compare the observed result with the fixture's expectation.
        Assert.Equal(64, first.Length); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ScientificReferenceIntegrityTests.
