using MetaheuristicsPlatform.Algorithms.CMAES; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class RestartCmaEsTests
{ // Keep scenario setup and checks for RestartCmaEsTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void IpopDescriptorUsesCanonicalRestartReference()
    { // Set up the input and exercise the contract under test.
        var optimizer = new IpopCmaEsOptimizer();

        Assert.Equal(
            "ipop-cma-es-auger-hansen-2005",
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains(
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference =>
                reference.Doi ==
                "10.1109/CEC.2005.1554902");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BipopDescriptorUsesCanonicalBiPopulationReference()
    { // Set up the input and exercise the contract under test.
        var optimizer = new BipopCmaEsOptimizer();

        Assert.Equal(
            "bipop-cma-es-hansen-2009",
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains(
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference =>
                reference.Doi ==
                "10.1145/1570256.1570333");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void IpopDoublesPopulationAcrossRestarts()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result =
            new IpopCmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3),
                new RestartCmaEsParameters
                {
                    InitialPopulationSize = 4,
                    MaximumRestarts = 2,
                    MaximumGenerationsPerRestart = 1,
                    PopulationMultiplier = 2.0,
                    InitialStepSize = 1.0
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 17UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        // 4 + 8 + 16 offspring evaluations.
        Assert.Equal(28, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(3, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal(
            "MaximumIpopCmaEsRestarts",
            result.StopDecision.Criterion);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BipopBalancesSmallAndLargeBudgets()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result =
            new BipopCmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3),
                new RestartCmaEsParameters
                {
                    InitialPopulationSize = 4,
                    MaximumRestarts = 3,
                    MaximumGenerationsPerRestart = 1,
                    PopulationMultiplier = 2.0,
                    InitialStepSize = 1.0
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 99UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        // initial/small budget: 4; first large: 8;
        // next small is in [4,4] because lambda_large=8;
        // budgets tie at 8, therefore the next run is large with lambda=16.
        Assert.Equal(32, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(4, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal(
            "MaximumBipopCmaEsRestarts",
            result.StopDecision.Criterion);
    } // End the scenario after all assertions have been evaluated.

    [Theory] // Run the scenario for each supplied input case.
    [InlineData(true)]
    [InlineData(false)]
    public void GlobalEvaluationBudgetNeverOvershootsAcrossRestarts(
        bool bipop)
    { // Set up the input and exercise the contract under test.
        RestartCmaEsParameters parameters =
            new()
            {
                InitialPopulationSize = 4,
                MaximumRestarts = 5,
                MaximumGenerationsPerRestart = 2,
                InitialStepSize = 1.0
            };

        OptimizationResult<double[]> result =
            bipop
                ? new BipopCmaEsOptimizer().Optimize(
                    CreateSphere(3),
                    parameters,
                    new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                    new MaxEvaluationsStoppingCriterion(7),
                    new OptimizationOptions { Seed = 3UL }, // Control the input random stream so repeated runs can be compared.
                    cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                        TestContext.Current.CancellationToken)
                : new IpopCmaEsOptimizer().Optimize(
                    CreateSphere(3),
                    parameters,
                    new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                    new MaxEvaluationsStoppingCriterion(7),
                    new OptimizationOptions { Seed = 3UL }, // Control the input random stream so repeated runs can be compared.
                    cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                        TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(7, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(
            "MaxEvaluations",
            result.StopDecision.Criterion);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BipopIsDeterministicForSameSeed()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first =
            RunBipop();

        OptimizationResult<double[]> second =
            RunBipop();

        Assert.Equal(first.BestFitness, second.BestFitness); // Check that both runs reach the same best objective value.
        Assert.Equal(first.BestSolution, second.BestSolution); // Check that both runs retain the same best solution.
        Assert.Equal(first.Statistics.Evaluations, second.Statistics.Evaluations); // Check that both runs spend the same objective-call budget.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RestartIdsAreRegisteredByFactory()
    { // Set up the input and exercise the contract under test.
        IpopCmaEsOptimizer ipop =
            MetaheuristicFactory.Create<IpopCmaEsOptimizer>(
                MetaheuristicAlgorithmIds.IpopCmaEs);

        BipopCmaEsOptimizer bipop =
            MetaheuristicFactory.Create<BipopCmaEsOptimizer>(
                MetaheuristicAlgorithmIds.BipopCmaEs);

        Assert.NotNull(ipop);
        Assert.NotNull(bipop);
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunBipop() =>
        new BipopCmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5),
            new RestartCmaEsParameters
            {
                InitialPopulationSize = 6,
                MaximumRestarts = 3,
                MaximumGenerationsPerRestart = 2,
                InitialStepSize = 1.0
            },
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 12345UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

    private static ContinuousOptimizationProblem
        CreateSphere(int dimension) =>
        new(
            BoundedContinuousSearchSpace.Uniform(
                dimension,
                -10.0,
                10.0),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere);

    private static double Sphere(
        ReadOnlySpan<double> x)
    {
        double sum = 0.0;

        for (int i = 0; i < x.Length; i++) // Visit each element of x in index order.
        {
            sum += x[i] * x[i];
        }

        return sum;
    }

    private sealed class NeverStoppingCriterion :
        IStoppingCriterion
    { // Keep scenario setup and checks for NeverStoppingCriterion together.
        public string Name => "Never"; // Identify the fixture policy that never asks the run to stop.

        public StoppingDecision Evaluate(
            in OptimizationState state, // Read the current run snapshot without modifying it.
            OptimizationSense sense) =>
            StoppingDecision.Continue(Name); // Leave the run's termination decision to the other applicable limits.
    } // End the fixture scope for NeverStoppingCriterion.
} // End the fixture scope for RestartCmaEsTests.
