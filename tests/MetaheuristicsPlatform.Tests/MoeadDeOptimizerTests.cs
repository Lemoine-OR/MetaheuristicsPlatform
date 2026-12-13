using MetaheuristicsPlatform.Algorithms.Multiobjective.MoeadDe; // Import the implementation under test.
using MetaheuristicsPlatform.Catalog; // Bring the factory and stable algorithm keys into scope.
using MetaheuristicsPlatform.Core; // Share run settings such as the random seed.
using MetaheuristicsPlatform.Multiobjective; // Use the result and dominance contracts common to multiobjective optimizers.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Construct the fixture on the shared bounded-vector search space.

namespace MetaheuristicsPlatform.Tests; // Place the scenario in the library's test suite.

public sealed class MoeadDeOptimizerTests // Group verification of the concrete optimizer and its catalog identity.
{ // Keep the shared objective fixture scoped to these checks.
    [Fact] // Execute this fixed-input scenario once.
    public void Optimize_ReturnsNondominatedFront_AndFactoryCreatesCanonicalType() // Verify both front nondominance and registration of the canonical implementation.
    { // Set up the objective before exercising the optimizer.
        ContinuousMultiobjectiveOptimizationProblem problem = // Hold the same objective and directions for the run and its assertions.
            CreateProblem(); // Create the four-dimensional trade-off fixture.

        MultiobjectiveOptimizationResult result = // Retain the returned front and evaluation accounting.
            new MoeadDeOptimizer().Optimize( // Exercise the production optimizer directly.
                problem, // Pass the same problem that supplies the assertion directions.
                new MoeadDeParameters { MaximumGenerations = 4 }, // Limit the run to four generations for this smoke test.
                new OptimizationOptions { Seed = 88776655UL }, // Fix the seed so the tested run is reproducible.
                cancellationToken: TestContext.Current.CancellationToken); // Propagate cancellation from the test runner.

        Assert.NotEmpty(result.ParetoFront); // Require at least one reported trade-off.
        Assert.True(result.Evaluations > 0); // Confirm that producing the front involved objective evaluations.

        Assert.IsType<MoeadDeOptimizer>( // Require the instance to have the expected concrete type.
            MetaheuristicFactory.Create<MoeadDeOptimizer>( // Resolve the optimizer through the catalog as a separate registry check.
                MetaheuristicAlgorithmIds.MoeadDe)); // Use the canonical algorithm key rather than a construction delegate supplied by the test.

        foreach (MultiobjectivePoint first in result.ParetoFront) // Select the front member whose nondominance is checked.
        foreach (MultiobjectivePoint second in result.ParetoFront) // Compare it with every other reported front member.
        { // Apply the same dominance check to each ordered pair.
            if (ReferenceEquals(first, second)) // Recognize reference identity so the check can focus on distinct members.
                continue; // Skip self-comparison because it adds no evidence about the front.

            Assert.NotEqual( // Require the second point not to dominate the first.
                -1, // Use the comparison result that means the left argument dominates.
                ParetoDominance.Compare( // Reuse the library's dominance relation instead of duplicating it in the assertion.
                    second.Objectives, // Place the potential dominator on the left side of the comparison.
                    first.Objectives, // Place the point being checked on the right side.
                    problem.ObjectiveSenses)); // Use the directions declared by the same problem that produced the front.
        } // Finish checking the current ordered pair before continuing the enumeration.
    } // End the scenario after checking every ordered pair.

    private static ContinuousMultiobjectiveOptimizationProblem CreateProblem() // Build the shared bounded two-objective problem.
    { // Keep the construction details separate from the assertions.
        return new ContinuousMultiobjectiveOptimizationProblem( // Return the bounds, directions, and objective evaluator as one problem.
            BoundedContinuousSearchSpace.Uniform(4, 0.0, 1.0), // Give each of the four decision variables a unit interval.
            new[] // Provide one direction for each objective slot in evaluator order.
            { // Keep the directions paired with the corresponding output indices.
                OptimizationSense.Minimize, // Prefer a lower value for the first objective.
                OptimizationSense.Minimize // Prefer a lower value for the second objective.
            }, // Finish supplying the objective directions before passing the evaluator.
            static (ReadOnlySpan<double> x, Span<double> f) => // Read decision coordinates and write into the caller's objective buffer.
            { // Start the fixture's objective calculation without capturing external state.
                f[0] = x[0]; // Use the first coordinate as the first objective.
                double g = // Compute the scaling term using the other three coordinates.
                    1.0 + // Set a positive baseline so division by the scale is defined.
                    9.0 * // Scale the contribution from the trailing coordinates.
                    (x[1] + x[2] + x[3]) / // Sum just the coordinates that do not directly set the first objective.
                    3.0; // Average those three coordinates to normalize their contribution.

                f[1] = // Set the second objective to complete the trade-off.
                    g * // Scale the curved trade-off by the trailing-coordinate term.
                    (1.0 - Math.Sqrt(x[0] / g)); // Use the normalized first coordinate to shape the second objective.
            }); // Finish the evaluator after filling both output slots.
    } // Return the composite problem to the scenario.
} // End the fixture scope after its objective factory.
