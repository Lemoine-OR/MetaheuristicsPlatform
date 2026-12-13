using MetaheuristicsPlatform.Algorithms.Multiobjective.ThetaDea; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ThetaDeaOptimizerTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ThetaDeaOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Optimize_ReturnsNondominatedFront_AndFactoryCreatesCanonicalType() // Check both that the reported front is nondominated and that the factory resolves the variant.
    { // Set up the input and exercise the contract under test.
        ContinuousMultiobjectiveOptimizationProblem problem = // Compute the problem definition once for the operations that follow.
            CreateProblem(); // Compute the problem definition using the operation and inputs below.

        MultiobjectiveOptimizationResult result = // Retain the front and objective-call accounting returned by the run.
            new ThetaDeaOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                problem, // Supply the objective, search space, and optimization sense for this run.
                new ThetaDeaParameters { MaximumGenerations = 3 }, // Bound the search effort so the fixture exercises a small, known run.
                new OptimizationOptions { Seed = 88776655UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.NotEmpty(result.ParetoFront); // Require the run to retain at least one reported trade-off.
        Assert.True(result.Evaluations > 0); // Check that the run performed objective evaluations.

        Assert.IsType<ThetaDeaOptimizer>( // Verify that the returned instance has the expected concrete implementation type.
            MetaheuristicFactory.Create<ThetaDeaOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.ThetaDea)); // Use the stable identifier associated with the concrete type expected by this test.

        foreach (MultiobjectivePoint first in result.ParetoFront) // Select the front member whose nondominance is checked.
        foreach (MultiobjectivePoint second in result.ParetoFront) // Compare it with every other reported front member.
        { // Handle the current second from the input sequence.
            if (ReferenceEquals(first, second)) // Recognize comparisons of a front member with itself.
                continue; // Skip self-comparison because it adds no information about the candidate pair.

            Assert.NotEqual( // Require that the candidate being checked is not dominated by the other reported point.
                -1, // Treat the left-dominates result as evidence that the asserted front contains a dominated point.
                ParetoDominance.Compare( // Use the library's dominance relation instead of duplicating it in the test.
                    second.Objectives, // Put the potential dominator on the left side of the comparison.
                    first.Objectives, // Put the point whose nondominance is checked on the right.
                    problem.ObjectiveSenses)); // Compare each objective using the same direction as the optimization problem.
        } // Finish the current second before advancing the sequence.
    } // End the scenario after all assertions have been evaluated.

    private static ContinuousMultiobjectiveOptimizationProblem CreateProblem() // Construct the problem consumed by the caller.
    { // Assemble the fixture supplied by CreateProblem.
        return new ContinuousMultiobjectiveOptimizationProblem( // Combine the bounded representation, objective directions, and evaluator in one fixture.
            BoundedContinuousSearchSpace.Uniform(4, 0.0, 1.0), // Use four decision coordinates in the unit interval.
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                OptimizationSense.Minimize // Treat lower objective values as preferable.
            }, // Complete the ordered fixture data before the next operation.
            static (ReadOnlySpan<double> x, Span<double> f) => // Read the decision vector and write objective values directly into the caller's buffer.
            { // Evaluate both objective slots directly from the decision vector.
                f[0] = x[0]; // Use the first coordinate as the first objective in this trade-off fixture.
                double g = // Compute the scale for the second objective from the trailing coordinates.
                    1.0 + // Set a positive baseline so the normalized coordinate has a nonzero denominator.
                    9.0 * // Scale the contribution of the trailing-coordinate average.
                    (x[1] + x[2] + x[3]) / // Sum the three coordinates not directly used as the first objective.
                    3.0; // Divide by the three coordinates included in the scale.

                f[1] = // Write the objective that creates a trade-off with the first coordinate.
                    g * // Scale the curved trade-off using the trailing-coordinate term.
                    (1.0 - Math.Sqrt(x[0] / g)); // Apply the square-root curve to the normalized first coordinate.
            }); // Finish the evaluator after filling both objective slots.
    } // Keep fixture construction outside the assertions so the test can focus on the outcome.
} // End the fixture scope for ThetaDeaOptimizerTests.
