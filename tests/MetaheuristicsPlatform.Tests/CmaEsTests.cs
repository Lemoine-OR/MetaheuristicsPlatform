using MetaheuristicsPlatform.Algorithms.CMAES; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class CmaEsTests
{ // Keep scenario setup and checks for CmaEsTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesCanonicalStableIdAndReference()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new CmaEsOptimizer();

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "cma-es-hansen-ostermeier-2001", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference =>
                reference.Doi ==
                "10.1162/106365601750190398");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultParametersAreValid()
    { // Set up the input and exercise the contract under test.
        new CmaEsParameters().Validate();
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidParametersAreRejected()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new CmaEsParameters
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = -1
            }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new CmaEsParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumGenerations = 0
            }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new CmaEsParameters
            { // Supply the configuration values before the constructed object is used.
                InitialStepSize = 0.0
            }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new CmaEsParameters
            { // Supply the configuration values before the constructed object is used.
                MinimumCovarianceEigenvalue = 0.0
            }.Validate());
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CompleteGenerationsUseExactlyLambdaEvaluations()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new CmaEsOptimizer();

        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            optimizer.Optimize(
                CreateSphere(4),
                new CmaEsParameters
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 8,
                    ParentCount = 4,
                    MaximumGenerations = 3,
                    InitialStepSize = 1.0
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 42UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(24, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(3, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumCmaEsGenerations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetStopsInsideGenerationWithoutOvershoot()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new CmaEsOptimizer();

        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            optimizer.Optimize(
                CreateSphere(3),
                new CmaEsParameters
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 10,
                    ParentCount = 5,
                    MaximumGenerations = 100,
                    InitialStepSize = 1.0
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxEvaluationsStoppingCriterion(5),
                new OptimizationOptions { Seed = 7UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(5, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(0, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaxEvaluations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first =
            RunDeterministic();

        OptimizationResult<double[]> second =
            RunDeterministic();

        Assert.Equal(first.BestFitness, second.BestFitness); // Check that both runs reach the same best objective value.
        Assert.Equal(first.BestSolution, second.BestSolution); // Check that both runs retain the same best solution.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.Statistics.Evaluations, // Supply the expected value from the fixture's contract.
            second.Statistics.Evaluations); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CanonicalIdIsRegisteredByFactory()
    { // Set up the input and exercise the contract under test.
        CmaEsOptimizer created =
            MetaheuristicFactory.Create<CmaEsOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.CmaEs);

        Assert.NotNull(created);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InitialMeanMustBelongToBoundedSearchSpace()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new CmaEsOptimizer();

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => optimizer.Optimize(
                CreateSphere(2),
                new CmaEsParameters
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 4,
                    ParentCount = 2,
                    MaximumGenerations = 1,
                    InitialMean = [100.0, 100.0],
                    InitialStepSize = 1.0
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 1UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken));
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() =>
        new CmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5),
            new CmaEsParameters
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 10,
                ParentCount = 5,
                MaximumGenerations = 7,
                InitialStepSize = 1.5
            },
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 123456UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

    private static ContinuousOptimizationProblem
        CreateSphere(int dimension) =>
        new(
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                dimension,
                -10.0,
                10.0),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere); // Use the sum-of-squares objective with its known minimum at the origin.

    private static double Sphere(
        ReadOnlySpan<double> x)
    {
        double sum = 0.0; // Start the coordinate sum from its additive identity.

        for (int i = 0; i < x.Length; i++) // Visit each element of x in index order.
        { // Process the current item selected by the i index.
            sum += x[i] * x[i];
        } // Finish the current indexed update before advancing i.

        return sum; // Return the contributions accumulated over the input coordinates.
    }

    private sealed class NeverStoppingCriterion :
        IStoppingCriterion
    { // Keep scenario setup and checks for NeverStoppingCriterion together.
        public string Name => "Never"; // Identify the fixture policy that never asks the run to stop.

        public StoppingDecision Evaluate(
            in OptimizationState state, // Read the current run snapshot without modifying it.
            OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
            StoppingDecision.Continue(Name); // Leave the run's termination decision to the other applicable limits.
    } // End the fixture scope for NeverStoppingCriterion.
} // End the fixture scope for CmaEsTests.
