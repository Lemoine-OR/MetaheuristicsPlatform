using MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaII; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class NsgaIIOptimizerTests
{ // Keep scenario setup and checks for NsgaIIOptimizerTests together.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ParetoDominance_RespectsMixedObjectiveSenses()
    { // Set up the input and exercise the contract under test.
        OptimizationSense[] senses =
            new[] { OptimizationSense.Minimize, OptimizationSense.Maximize };

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            -1, // Supply the expected value from the fixture's contract.
            ParetoDominance.Compare( // Read the observed result to compare against the expectation.
                new double[] { 1.0, 5.0 },
                new double[] { 2.0, 4.0 },
                senses));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            ParetoDominance.Compare( // Read the observed result to compare against the expectation.
                new double[] { 1.0, 4.0 },
                new double[] { 2.0, 5.0 },
                senses));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Optimize_ReturnsNondominatedFront_AndFactoryCreatesCanonicalType()
    { // Set up the input and exercise the contract under test.
        ContinuousMultiobjectiveOptimizationProblem problem = CreateProblem();
        NsgaIIParameters parameters = new() { MaximumGenerations = 5 };

        MultiobjectiveOptimizationResult result =
            new NsgaIIOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                problem, // Supply the objective, search space, and optimization sense for this run.
                parameters, // Apply the method-specific configuration selected by the caller.
                new OptimizationOptions { Seed = 987654321UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.NotEmpty(result.ParetoFront); // Require the run to retain at least one reported trade-off.
        Assert.True(result.Evaluations > 0); // Check that the run performed objective evaluations.

        Assert.IsType<NsgaIIOptimizer>( // Verify that the returned instance has the expected concrete implementation type.
            MetaheuristicFactory.Create<NsgaIIOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.NsgaII));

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
            new[] { OptimizationSense.Minimize, OptimizationSense.Minimize },
            static (ReadOnlySpan<double> x, Span<double> f) =>
            {
                f[0] = x[0];
                double g = 1.0 + 9.0 * (x[1] + x[2] + x[3]) / 3.0;
                f[1] = g * (1.0 - Math.Sqrt(x[0] / g));
            });
    } // Keep fixture construction outside the assertions so the test can focus on the outcome.
} // End the fixture scope for NsgaIIOptimizerTests.
