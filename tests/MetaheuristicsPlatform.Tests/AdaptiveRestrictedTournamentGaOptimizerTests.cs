using MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveRestrictedTournamentGa; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal;
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdaptiveRestrictedTournamentGaOptimizerTests
{ // Keep scenario setup and checks for AdaptiveRestrictedTournamentGaOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Optimize_ReturnsDistinctOptima_AndFactoryCreatesCanonicalType()
    { // Set up the input and exercise the contract under test.
        ContinuousMultimodalOptimizationProblem problem =
            new(
                BoundedContinuousSearchSpace.Uniform(
                    2,
                    -1.0,
                    1.0),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                static x =>
                    Math.Sin(3.0 * Math.PI * x[0]) *
                    Math.Sin(3.0 * Math.PI * x[0]) +
                    Math.Sin(3.0 * Math.PI * x[1]) *
                    Math.Sin(3.0 * Math.PI * x[1]));

        MultimodalOptimizationResult result =
            new AdaptiveRestrictedTournamentGaOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                problem, // Supply the objective, search space, and optimization sense for this run.
                new AdaptiveRestrictedTournamentGaParameters { MaximumGenerations = 4, PopulationSize = 24 }, // Bound the search effort so the fixture exercises a small, known run.
                new OptimizationOptions
                {
                    Seed = 55667788UL // Fix the random stream for repeatable execution of this fixture.
                },
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.NotEmpty(result.Optima);
        Assert.True(result.Evaluations > 0); // Check that the run performed objective evaluations.
        Assert.All(
            result.Optima,
            point => Assert.True(double.IsFinite(point.Objective)));

        Assert.IsType<AdaptiveRestrictedTournamentGaOptimizer>(
            MetaheuristicFactory.Create<AdaptiveRestrictedTournamentGaOptimizer>(
                MetaheuristicAlgorithmIds.AdaptiveRestrictedTournamentGa));

        for (int i = 0; i < result.Optima.Count; i++)
        for (int j = i + 1; j < result.Optima.Count; j++)
            Assert.True( // Require the predicate below to hold for the resulting state.
                MultimodalDistance(
                    result.Optima[i].Solution,
                    result.Optima[j].Solution) > 0.0);
    } // End the scenario after all assertions have been evaluated.

    private static double MultimodalDistance(
        IReadOnlyList<double> first,
        IReadOnlyList<double> second)
    {
        double sum = 0.0; // Start the coordinate sum from its additive identity.

        for (int i = 0; i < first.Count; i++)
        { // Process the current item selected by the i index.
            double delta = first[i] - second[i];
            sum += delta * delta;
        } // Finish the current indexed update before advancing i.

        return Math.Sqrt(sum);
    }
} // End the fixture scope for AdaptiveRestrictedTournamentGaOptimizerTests.
