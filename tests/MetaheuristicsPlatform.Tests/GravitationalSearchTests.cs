using MetaheuristicsPlatform.Algorithms.GravitationalSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class GSAScientificTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for GSAScientificTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorAndFactoryUseCanonicalScientificIdentity() // Check that the descriptor and factory use the same canonical algorithm identity.
    { // Set up the input and exercise the contract under test.
        var optimizer = new GravitationalSearchOptimizer(); // Keep the optimizer local to the operation that uses it below.
        Assert.Equal(MetaheuristicAlgorithmIds.GravitationalSearch, optimizer.Descriptor.Id); // Compare the observed result with the fixture's expectation.
        Assert.Contains(optimizer.Descriptor.References, reference => reference.Doi == "10.1016/j.ins.2009.03.004"); // Require the expected evidence within the returned sequence or text.
        Assert.NotNull(MetaheuristicFactory.Create<GravitationalSearchOptimizer>(MetaheuristicAlgorithmIds.GravitationalSearch)); // Require a result to be available for the test.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first = Run(12345UL); // Record the first result from the chosen seed.
        OptimizationResult<double[]> second = Run(12345UL); // Repeat the run from the same seed to check reproducibility.
        Assert.Equal(first.BestFitness, second.BestFitness); // Check that both runs reach the same best objective value.
        Assert.Equal(first.BestSolution, second.BestSolution); // Check that both runs retain the same best solution.
        Assert.Equal(first.Statistics.Evaluations, second.Statistics.Evaluations); // Check that both runs spend the same objective-call budget.
        Assert.Equal(first.Statistics.Iterations, second.Statistics.Iterations); // Check that both runs complete the same number of iterations.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneCompleteIterationHasValidatedEvaluationAccounting() // Verify the scenario for one complete iteration has validated evaluation accounting.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new GravitationalSearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(4), // Use the sphere objective over four decision coordinates.
                new GravitationalSearchParameters { PopulationSize = 6, MaximumIterations = 1 }, // Bound the search effort so the fixture exercises a small, known run.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 77UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.
        Assert.Equal(12, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaximizationUsesObjectiveSenseWithoutFailure() // Exercise the maximizing path with a problem that declares that objective direction.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new GravitationalSearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateLinearMaximizationProblem(4), // Use the value computed by CreateLinearMaximizationProblem as an input to Optimize.
                new GravitationalSearchParameters { PopulationSize = 6, MaximumIterations = 1 }, // Bound the search effort so the fixture exercises a small, known run.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 91UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.
        Assert.True(double.IsFinite(result.BestFitness)); // Require the run to produce a finite best objective.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidScientificControlsAreRejected() // Verify that invalid algorithm settings are rejected by validation.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => new GravitationalSearchParameters { InitialGravitationalConstant = 0.0 }.Validate()); // Require the API to reject the out-of-range configuration.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EqualFitnessPopulationUsesFiniteTieMasses() // Verify the scenario for equal fitness population uses finite tie masses.
    { // Set up the input and exercise the contract under test.
        var problem = new ContinuousOptimizationProblem( // Keep the problem local to the operation that uses it below.
            BoundedContinuousSearchSpace.Uniform(3, -1.0, 1.0), // Compute the problem definition using the operation and inputs below.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            static x => 1.0); // Provide the callback that supplies this argument's behavior when invoked.
        OptimizationResult<double[]> result = new GravitationalSearchOptimizer().Optimize( // Keep the result local to the operation that uses it below.
            problem, // Supply the objective, search space, and optimization sense for this run.
            new GravitationalSearchParameters { PopulationSize = 6, MaximumIterations = 1 }, // Bound the search effort so the fixture exercises a small, known run.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 99UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.
        Assert.True(double.IsFinite(result.BestFitness)); // Require the run to produce a finite best objective.
        Assert.Equal(12, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run(ulong seed) => // Run the fixture with a caller-selected seed to make controlled comparisons possible.
        new GravitationalSearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            new GravitationalSearchParameters { PopulationSize = 6, MaximumIterations = 2 }, // Bound the search effort so the fixture exercises a small, known run.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = seed }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

    private static ContinuousOptimizationProblem CreateLinearMaximizationProblem(int dimension) => // Construct the linear maximization problem consumed by the caller.
        new(BoundedContinuousSearchSpace.Uniform(dimension, -5.0, 5.0), OptimizationSense.Maximize, static x => x[0]); // Produce the result of CreateLinearMaximizationProblem from this expression.

    private static ContinuousOptimizationProblem CreateSphere(int dimension) => // Build a fixed bounded search space and a sum-of-squares objective.
        new(BoundedContinuousSearchSpace.Uniform(dimension, -5.0, 5.0), OptimizationSense.Minimize, Sphere); // Produce the result of CreateSphere from this expression.

    private static double Sphere(ReadOnlySpan<double> x) // Provide the sum-of-squares objective used by the bounded-vector fixture.
    { // Prepare the local state needed to produce the result of Sphere.
        double sum = 0.0; // Start the coordinate sum from its additive identity.
        for (int i = 0; i < x.Length; i++) sum += x[i] * x[i]; // Accumulate one squared term per coordinate of the sphere objective.
        return sum; // Return the contributions accumulated over the input coordinates.
    } // End Sphere after resolving its result or failure path.

    private sealed class NeverStoppingCriterion : IStoppingCriterion // Provide a fixture policy that leaves termination to the other configured limits.
    { // Keep scenario setup and checks for NeverStoppingCriterion together.
        public string Name => "Never"; // Identify the fixture policy that never asks the run to stop.
        public StoppingDecision Evaluate(in OptimizationState state, OptimizationSense sense) => // Expose this fixture's decision at the optimizer's stopping checkpoint.
            StoppingDecision.Continue(Name); // Leave the run's termination decision to the other applicable limits.
    } // End the fixture scope for NeverStoppingCriterion.
} // End the fixture scope for GSAScientificTests.
