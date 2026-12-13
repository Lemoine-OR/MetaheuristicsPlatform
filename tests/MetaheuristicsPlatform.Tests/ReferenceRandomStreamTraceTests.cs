using MetaheuristicsPlatform.ReferenceGrade; // Bring the MetaheuristicsPlatform.ReferenceGrade contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ReferenceRandomStreamTraceTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ReferenceRandomStreamTraceTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DeriveSeed_IsDeterministicAcrossEquivalentTraces()
    { // Set up the input and exercise the contract under test.
        ReferenceRandomStreamTrace first = new(123456UL);
        ReferenceRandomStreamTrace second = new(123456UL);

        ulong firstSeed = first.DeriveSeed("mutation", 0);
        ulong secondSeed = second.DeriveSeed("mutation", 0);

        Assert.Equal(firstSeed, secondSeed); // Compare the observed result with the fixture's expectation.
        Assert.Throws<InvalidOperationException>(() => first.DeriveSeed("mutation", 0)); // Check how the operation rejects this invalid input or state.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ReferenceRandomStreamTraceTests.
