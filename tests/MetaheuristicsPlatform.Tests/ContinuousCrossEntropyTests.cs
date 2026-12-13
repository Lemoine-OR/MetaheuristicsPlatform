using MetaheuristicsPlatform.Algorithms.CrossEntropy; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ContinuousCrossEntropyTests
{ // Keep scenario setup and checks for ContinuousCrossEntropyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesContinuousCeStableIdAndScientificDoi()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new ContinuousCrossEntropyOptimizer();

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "cross-entropy-continuous-kroese-porotsky-rubinstein-2006", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference =>
                reference.Doi ==
                "10.1007/s11009-006-9753-0");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TwoCompleteIterationsUseExactlyTwoSamplePopulations()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new ContinuousCrossEntropyOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(4),
                new ContinuousCrossEntropyParameters
                { // Supply the configuration values before the constructed object is used.
                    SampleCount = 10,
                    EliteFraction = 0.2,
                    MaximumIterations = 2,
                    MinimumStandardDeviation = 1e-14
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 17UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(20, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(2, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumCrossEntropyIterations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetStopsInsideIterationWithoutDistributionUpdate()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new ContinuousCrossEntropyOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(4),
                new ContinuousCrossEntropyParameters
                { // Supply the configuration values before the constructed object is used.
                    SampleCount = 10,
                    EliteFraction = 0.2,
                    MaximumIterations = 20,
                    MinimumStandardDeviation = 1e-14
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxEvaluationsStoppingCriterion(13),
                new OptimizationOptions { Seed = 23UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(13, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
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
        Assert.Equal(first.Statistics.Evaluations, second.Statistics.Evaluations); // Check that both runs spend the same objective-call budget.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidParametersAreRejected()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () =>
                new ContinuousCrossEntropyParameters
                { // Supply the configuration values before the constructed object is used.
                    SampleCount = 1
                }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () =>
                new ContinuousCrossEntropyParameters
                { // Supply the configuration values before the constructed object is used.
                    EliteFraction = 1.0
                }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () =>
                new ContinuousCrossEntropyParameters
                { // Supply the configuration values before the constructed object is used.
                    StandardDeviationSmoothingBase = 1.0
                }.Validate());
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InitialMeanMustBelongToBoundedDomain()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () =>
                new ContinuousCrossEntropyOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                    CreateSphere(2),
                    new ContinuousCrossEntropyParameters
                    { // Supply the configuration values before the constructed object is used.
                        SampleCount = 8,
                        MaximumIterations = 1,
                        InitialMean = [50.0, 0.0]
                    },
                    new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                    new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                    new OptimizationOptions { Seed = 3UL }, // Control the input random stream so repeated runs can be compared.
                    cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                        TestContext.Current.CancellationToken));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FactoryCreatesContinuousCrossEntropy()
    { // Set up the input and exercise the contract under test.
        ContinuousCrossEntropyOptimizer optimizer =
            MetaheuristicFactory.Create<ContinuousCrossEntropyOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.ContinuousCrossEntropy);

        Assert.NotNull(optimizer);
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() =>
        new ContinuousCrossEntropyOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(6),
            new ContinuousCrossEntropyParameters
            { // Supply the configuration values before the constructed object is used.
                SampleCount = 30,
                EliteFraction = 0.2,
                MaximumIterations = 8,
                MinimumStandardDeviation = 1e-14
            },
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 12345UL }, // Control the input random stream so repeated runs can be compared.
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
            sum +=
                x[i] *
                x[i];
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
} // End the fixture scope for ContinuousCrossEntropyTests.
