using MetaheuristicsPlatform.Core; // Use the core optimization direction type.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Use the bounded continuous problem and search-space contracts.

namespace MetaheuristicsPlatform.Tests; // Keep the test beside the other library tests.

public sealed class ContinuousOptimizationProblemTests // Exercise the array entry point of a span-backed objective.
{ // Use a small deterministic candidate with a known objective.
    [Fact] // Run the example as a regular unit test.
    public void Evaluate_UsesSpanObjective() // Verify that evaluating an array reaches the configured span callback.
    { // Arrange a bounded problem, then assert the callback result.
        var problem = new ContinuousOptimizationProblem( // Create the wrapper with a known dimension and objective.
            BoundedContinuousSearchSpace.Uniform(3, -10.0, 10.0), // Use three bounded coordinates that admit the test candidate.
            OptimizationSense.Minimize, // Declare minimization to match the squared-norm objective.
            static position => // Use a noncapturing callback so the test depends only on the supplied coordinates.
            { // Compute the objective directly over the received span.
                double sum = 0.0; // Start the sum of squares at its additive identity.
                for (int i = 0; i < position.Length; i++) // Visit all coordinates supplied by the wrapper.
                { // Accumulate each contribution once.
                    sum += position[i] * position[i]; // Square coordinates so their magnitudes determine the result.
                } // The accumulated value now represents the full candidate.

                return sum; // Return the objective expected by the outer array evaluation.
            }); // Store the callback in the problem wrapper.

        double value = problem.Evaluate(new[] { 1.0, 2.0, 3.0 }); // Send three distinct coordinates through the array overload.

        Assert.Equal(14.0, value); // The squared terms should sum to fourteen.
    } // The test verifies objective forwarding independently of search behavior.
} // No optimizer or random stream is needed for this contract.
