using MetaheuristicsPlatform.Algorithms.Multiobjective.TwoArch2; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class TwoArch2OptimizerTests
{ // Keep scenario setup and checks for TwoArch2OptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Optimize_ReturnsNondominatedFront_AndFactoryCreatesCanonicalType()
    { // Set up the input and exercise the contract under test.
        ContinuousMultiobjectiveOptimizationProblem problem =
            CreateProblem();

        MultiobjectiveOptimizationResult result =
            new TwoArch2Optimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                problem, // Supply the objective, search space, and optimization sense for this run.
                new TwoArch2Parameters { MaximumGenerations = 3 }, // Bound the search effort so the fixture exercises a small, known run.
                new OptimizationOptions { Seed = 88776655UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.NotEmpty(result.ParetoFront); // Require the run to retain at least one reported trade-off.
        Assert.True(result.Evaluations > 0); // Check that the run performed objective evaluations.

        Assert.IsType<TwoArch2Optimizer>( // Verify that the returned instance has the expected concrete implementation type.
            MetaheuristicFactory.Create<TwoArch2Optimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.TwoArch2));

        foreach (MultiobjectivePoint first in result.ParetoFront) // Select the front member whose nondominance is checked.
        foreach (MultiobjectivePoint second in result.ParetoFront) // Compare it with every other reported front member.
        { // Handle the current second from the input sequence.
            if (ReferenceEquals(first, second)) // Recognize comparisons of a front member with itself.
                continue;

            Assert.NotEqual(
                -1,
                ParetoDominance.Compare(
                    second.Objectives,
                    first.Objectives,
                    problem.ObjectiveSenses));
        } // Finish the current second before advancing the sequence.
    } // End the scenario after all assertions have been evaluated.

    private static ContinuousMultiobjectiveOptimizationProblem CreateProblem()
    { // Assemble the fixture supplied by CreateProblem.
        return new ContinuousMultiobjectiveOptimizationProblem(
            BoundedContinuousSearchSpace.Uniform(4, 0.0, 1.0),
            new[]
            { // List the values in the order expected by the receiving operation.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                OptimizationSense.Minimize // Treat lower objective values as preferable.
            },
            static (ReadOnlySpan<double> x, Span<double> f) =>
            {
                f[0] = x[0];
                double g =
                    1.0 +
                    9.0 *
                    (x[1] + x[2] + x[3]) /
                    3.0;

                f[1] =
                    g *
                    (1.0 - Math.Sqrt(x[0] / g));
            });
    } // Keep fixture construction outside the assertions so the test can focus on the outcome.
} // End the fixture scope for TwoArch2OptimizerTests.
