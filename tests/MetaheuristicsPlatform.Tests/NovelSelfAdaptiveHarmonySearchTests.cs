using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class NovelSelfAdaptiveHarmonySearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for NovelSelfAdaptiveHarmonySearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesStableIdAndDoi() // Verify the scenario for descriptor uses stable id and doi.
    { // Set up the input and exercise the contract under test.
        var optimizer = new NovelSelfAdaptiveHarmonySearchOptimizer(); // Keep the optimizer local to the operation that uses it below.
        Assert.Equal("novel-self-adaptive-harmony-search-luo-2013", optimizer.Descriptor.Id); // Compare the observed result with the fixture's expectation.
        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => reference.Doi == "10.1155/2013/653749"); // Provide the callback that supplies this argument's behavior when invoked.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneImprovisationAddsOneEvaluation() // Verify the scenario for one improvisation adds one evaluation.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new NovelSelfAdaptiveHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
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
            MetaheuristicFactory.Create<NovelSelfAdaptiveHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.NovelSelfAdaptiveHarmonySearch); // Use MetaheuristicAlgorithmIds's novel self adaptive harmony search as an input to Create.
        Assert.Equal("novel-self-adaptive-harmony-search-luo-2013", instance.Descriptor.Id); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HmcrIsDimensionDerived() // Verify the scenario for hmcr is dimension derived.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.8, // Supply the expected value from the fixture's contract.
            NovelSelfAdaptiveHarmonySearchParameters // Read the observed result to compare against the expectation.
                .GetHarmonyMemoryConsiderationRate(4), // Read or invoke the get harmony memory consideration rate member on the value produced above.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ParIsRemoved() // Verify the scenario for par is removed.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            new NovelSelfAdaptiveHarmonySearchParameters() // Read the observed result to compare against the expectation.
                .ReportedPitchAdjustmentRate); // Read or invoke the reported pitch adjustment rate member on the value produced above.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaximizationIsRejected() // Verify the scenario for maximization is rejected.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<NotSupportedException>(() => // Check how the operation rejects this invalid input or state.
            new NovelSelfAdaptiveHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateLinear(OptimizationSense.Maximize), // Use the value computed by CreateLinear as an input to Optimize.
                CreateShortParameters(), // Use the value computed by CreateShortParameters as an input to Optimize.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 3UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken)); // Pass the caller's cancellation signal to Optimize.
    } // End the scenario after all assertions have been evaluated.


    private static OptimizationResult<double[]> RunDeterministic() => // Run the fixed-input scenario used to verify reproducibility.
        new NovelSelfAdaptiveHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            CreateShortParameters(), // Use the value computed by CreateShortParameters as an input to Optimize.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 998877UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

    private static NovelSelfAdaptiveHarmonySearchParameters CreateShortParameters() => // Construct the short parameters consumed by the caller.
        new NovelSelfAdaptiveHarmonySearchParameters { HarmonyMemorySize = 10, MaximumImprovisations = 1 }; // Produce the result of CreateShortParameters from this expression.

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
} // End the fixture scope for NovelSelfAdaptiveHarmonySearchTests.
