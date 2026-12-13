using MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveRestrictedTournamentGa; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal; // Use the shared result contract for searches reporting multiple optima.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdaptiveRestrictedTournamentGaOptimizerTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdaptiveRestrictedTournamentGaOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Optimize_ReturnsDistinctOptima_AndFactoryCreatesCanonicalType() // Verify the scenario for optimize returns distinct optima and factory creates canonical type.
    { // Set up the input and exercise the contract under test.
        ContinuousMultimodalOptimizationProblem problem = // Keep the problem local to the operation that uses it below.
            new( // Construct the value that holds the problem definition.
                BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                    2, // Size this bounded fixture to the required number of coordinates.
                    -1.0, // Apply the same lower endpoint to every decision coordinate.
                    1.0), // Apply the same upper endpoint to every decision coordinate.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                static x => // Supply a callback that the enclosing operation invokes with its current input.
                    Math.Sin(3.0 * Math.PI * x[0]) * // Compute the problem definition using the operation and inputs below.
                    Math.Sin(3.0 * Math.PI * x[0]) + // Compute the problem definition using the operation and inputs below.
                    Math.Sin(3.0 * Math.PI * x[1]) * // Compute the problem definition using the operation and inputs below.
                    Math.Sin(3.0 * Math.PI * x[1])); // Compute the problem definition using the operation and inputs below.

        MultimodalOptimizationResult result = // Keep the result local to the operation that uses it below.
            new AdaptiveRestrictedTournamentGaOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                problem, // Supply the objective, search space, and optimization sense for this run.
                new AdaptiveRestrictedTournamentGaParameters { MaximumGenerations = 4, PopulationSize = 24 }, // Bound the search effort so the fixture exercises a small, known run.
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = 55667788UL // Fix the random stream for repeatable execution of this fixture.
                }, // Keep the completed fixture settings together as one input.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.NotEmpty(result.Optima); // Require the run to report at least one candidate optimum.
        Assert.True(result.Evaluations > 0); // Check that the run performed objective evaluations.
        Assert.All( // Apply the property being tested to every returned element.
            result.Optima, // Check the reported optima rather than the internal candidate population.
            point => Assert.True(double.IsFinite(point.Objective))); // Require a finite objective for every reported optimum.

        Assert.IsType<AdaptiveRestrictedTournamentGaOptimizer>( // Verify that the returned instance has the expected concrete implementation type.
            MetaheuristicFactory.Create<AdaptiveRestrictedTournamentGaOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.AdaptiveRestrictedTournamentGa)); // Use the stable identifier associated with the concrete type expected by this test.

        for (int i = 0; i < result.Optima.Count; i++) // Select the first optimum of each unordered pair.
        for (int j = i + 1; j < result.Optima.Count; j++) // Visit only later optima to avoid duplicate pairs and self-comparison.
            Assert.True( // Require the predicate below to hold for the resulting state.
                MultimodalDistance( // Use this value on the left side of the range comparison.
                    result.Optima[i].Solution, // Read the solution value for MultimodalDistance.
                    result.Optima[j].Solution) > 0.0); // Check the two reported solutions are at positive distance.
    } // End the scenario after all assertions have been evaluated.

    private static double MultimodalDistance( // Compare the reported solution coordinates to detect coincident optima.
        IReadOnlyList<double> first, // Receive the first through the IReadOnlyList<double> contract.
        IReadOnlyList<double> second) // Receive the second through the IReadOnlyList<double> contract.
    { // Prepare the local state needed to produce the result of MultimodalDistance.
        double sum = 0.0; // Start the coordinate sum from its additive identity.

        for (int i = 0; i < first.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double delta = first[i] - second[i]; // Keep the delta local to the operation that uses it below.
            sum += delta * delta; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.

        return Math.Sqrt(sum); // Return the result produced by Sqrt directly to the caller.
    } // End MultimodalDistance after resolving its result or failure path.
} // End the fixture scope for AdaptiveRestrictedTournamentGaOptimizerTests.
