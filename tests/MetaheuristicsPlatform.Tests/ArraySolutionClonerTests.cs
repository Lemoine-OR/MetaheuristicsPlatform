using MetaheuristicsPlatform.Core; // Use the platform's array cloner implementation.

namespace MetaheuristicsPlatform.Tests; // Keep the ownership test in the library test suite.

public sealed class ArraySolutionClonerTests // Exercise cloning independently from optimizer state.
{ // Use one focused case to expose shared storage.
    [Fact] // Run the ownership check as a regular unit test.
    public void Clone_CreatesIndependentArray() // Verify that mutating a clone leaves the input untouched.
    { // Arrange a source and cloner, then check mutation isolation.
        double[] original = { 1.0, 2.0, 3.0 }; // Use distinct coordinates so an unintended copy or mutation is visible.
        var cloner = new ArraySolutionCloner<double>(); // Instantiate the cloner for a numerical solution representation.

        double[] clone = cloner.Clone(original); // Clone the input before attempting to modify the result.
        clone[0] = 99.0; // Change a single element to expose accidental aliasing.

        Assert.Equal(1.0, original[0]); // The source must retain its pre-clone value.
        Assert.Equal(99.0, clone[0]); // The result must reflect the deliberate change.
        Assert.NotSame(original, clone); // Reference inequality confirms distinct array objects.
    } // All assertions refer to the same clone operation.
} // The test needs no random input or optimization run.
