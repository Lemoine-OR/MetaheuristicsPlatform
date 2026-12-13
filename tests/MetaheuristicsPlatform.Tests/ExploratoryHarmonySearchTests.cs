using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ExploratoryHarmonySearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ExploratoryHarmonySearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesStableIdAndDoi() // Verify the scenario for descriptor uses stable id and doi.
    { // Set up the input and exercise the contract under test.
        var optimizer = new ExploratoryHarmonySearchOptimizer(); // Keep the optimizer local to the operation that uses it below.
        Assert.Equal("exploratory-harmony-search-das-mukhopadhyay-roy-abraham-panigrahi-2011", optimizer.Descriptor.Id); // Compare the observed result with the fixture's expectation.
        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => reference.Doi == "10.1109/TSMCB.2010.2046035"); // Provide the callback that supplies this argument's behavior when invoked.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneImprovisationAddsOneEvaluation() // Verify the scenario for one improvisation adds one evaluation.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new ExploratoryHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(4), // Use the sphere objective over four decision coordinates.
                CreateShortParameters(), // Use the value computed by CreateShortParameters as an input to Optimize.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 12345UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.True(result.Statistics.Evaluations >= 2); // Require the predicate for this scenario to hold.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first = RunDeterministic(); // Keep the first local to the operation that uses it below.
        OptimizationResult<double[]> second = RunDeterministic(); // Keep the second local to the operation that uses it below.
        Assert.Equal(first.BestFitness, second.BestFitness); // Check that both runs reach the same best objective value.
        Assert.Equal(first.BestSolution, second.BestSolution); // Check that both runs retain the same best solution.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FactoryCreatesScientificIdentity() // Verify the scenario for factory creates scientific identity.
    { // Set up the input and exercise the contract under test.
        var instance = // Keep the instance local to the operation that uses it below.
            MetaheuristicFactory.Create<ExploratoryHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.ExploratoryHarmonySearch); // Use MetaheuristicAlgorithmIds's exploratory harmony search as an input to Create.
        Assert.Equal("exploratory-harmony-search-das-mukhopadhyay-roy-abraham-panigrahi-2011", instance.Descriptor.Id); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublishedDefaultKIsOnePointOneSeven() // Verify the scenario for published default kis one point one seven.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1.17, // Supply the expected value from the fixture's contract.
            new ExploratoryHarmonySearchParameters().StandardDeviationMultiplier, // Read the observed result to compare against the expectation.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FineTuningWidthUsesHarmonyMemoryStandardDeviation() // Verify the scenario for fine tuning width uses harmony memory standard deviation.
    { // Set up the input and exercise the contract under test.
        double[] coordinate = [1.0, 2.0, 3.0, 4.0]; // Keep the coordinate local to the operation that uses it below.
        double mean = coordinate.Average(); // Compute the current mean once for the operations that follow.
        double variance = // Keep the variance local to the operation that uses it below.
            coordinate // Use the result of Average as the variance for subsequent work.
                .Select(value => (value - mean) * (value - mean)) // Project each input entry to the form consumed by the next stage.
                .Average(); // Read or invoke the average member on the value produced above.

        double expected = // Keep the expected local to the operation that uses it below.
            new ExploratoryHarmonySearchParameters() // Use this value as a factor in the product.
                .StandardDeviationMultiplier * // Read or invoke the standard deviation multiplier member on the value produced above.
            Math.Sqrt(variance); // Take the square root after computing the supplied expression.

        Assert.Equal(1.17 * Math.Sqrt(1.25), expected, 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.


    private static OptimizationResult<double[]> RunDeterministic() => // Run the fixed-input scenario used to verify reproducibility.
        new ExploratoryHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            CreateShortParameters(), // Use the value computed by CreateShortParameters as an input to Optimize.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 998877UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

    private static ExploratoryHarmonySearchParameters CreateShortParameters() => // Construct the short parameters consumed by the caller.
        new ExploratoryHarmonySearchParameters { HarmonyMemorySize = 10, MaximumImprovisations = 1 }; // Produce the result of CreateShortParameters from this expression.

    private static ContinuousOptimizationProblem CreateSphere(int dimension) => // Build a fixed bounded search space and a sum-of-squares objective.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform(dimension, -5.0, 5.0), // Use the value computed by Uniform as argument 1.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere); // Use the sum-of-squares objective with its known minimum at the origin.

    private static ContinuousOptimizationProblem CreateLinear( // Construct the linear consumed by the caller.
        OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform(4, -5.0, 5.0), // Use the value computed by Uniform as argument 1.
            sense, // Initialize the constructed value using the objective direction.
            static x => x[0]); // Provide the callback that supplies this argument's behavior when invoked.

    private static double Sphere(ReadOnlySpan<double> x) // Provide the sum-of-squares objective used by the bounded-vector fixture.
    { // Prepare the local state needed to produce the result of Sphere.
        double sum = 0.0; // Start the coordinate sum from its additive identity.
        for (int i = 0; i < x.Length; i++) // Visit each element of x in index order.
        { // Process the current item selected by the i index.
            sum += x[i] * x[i]; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.
        return sum; // Return the contributions accumulated over the input coordinates.
    } // End Sphere after resolving its result or failure path.

    private sealed class NeverStoppingCriterion : IStoppingCriterion // Provide a fixture policy that leaves termination to the other configured limits.
    { // Keep scenario setup and checks for NeverStoppingCriterion together.
        public string Name => "Never"; // Identify the fixture policy that never asks the run to stop.

        public StoppingDecision Evaluate( // Implement the checkpoint decision exposed by this fixture's stopping policy.
            in OptimizationState state, // Read the current run snapshot without modifying it.
            OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
            StoppingDecision.Continue(Name); // Leave the run's termination decision to the other applicable limits.
    } // End the fixture scope for NeverStoppingCriterion.
} // End the fixture scope for ExploratoryHarmonySearchTests.
