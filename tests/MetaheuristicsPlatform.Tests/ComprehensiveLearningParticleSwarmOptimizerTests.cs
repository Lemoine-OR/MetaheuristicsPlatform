using MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ComprehensiveLearningPsoScientificTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ComprehensiveLearningPsoScientificTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorFactoryAndDoiUseCanonicalIdentity() // Verify the scenario for descriptor factory and doi use canonical identity.
    { // Set up the input and exercise the contract under test.
        var optimizer = new ComprehensiveLearningParticleSwarmOptimizer(); // Keep the optimizer local to the operation that uses it below.
        Assert.Equal(MetaheuristicAlgorithmIds.ComprehensiveLearningParticleSwarm, optimizer.Descriptor.Id); // Compare the observed result with the fixture's expectation.
        Assert.Contains(optimizer.Descriptor.References, reference => reference.Doi == "10.1109/TEVC.2005.857610"); // Require the expected evidence within the returned sequence or text.
        Assert.NotNull(MetaheuristicFactory.Create<ComprehensiveLearningParticleSwarmOptimizer>(MetaheuristicAlgorithmIds.ComprehensiveLearningParticleSwarm)); // Require a result to be available for the test.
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
    public void PublishedLearningProbabilityAndInertiaEndpointsArePreserved() // Verify the scenario for published learning probability and inertia endpoints are preserved.
    { // Set up the input and exercise the contract under test.
        Assert.Equal(0.05, ComprehensiveLearningPsoSchedule.LearningProbability(0, 40), 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.50, ComprehensiveLearningPsoSchedule.LearningProbability(39, 40), 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.90, ComprehensiveLearningPsoSchedule.InertiaWeight(0, 100, 0.9, 0.4), 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.40, ComprehensiveLearningPsoSchedule.InertiaWeight(100, 100, 0.9, 0.4), 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run(ulong seed) => // Run the fixture with a caller-selected seed to make controlled comparisons possible.
        new ComprehensiveLearningParticleSwarmOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(6), // Use the value computed by CreateSphere as an input to Optimize.
            new ComprehensiveLearningPsoParameters { SwarmSize = 6, MaximumIterations = 2 }, // Bound the search effort so the fixture exercises a small, known run.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = seed }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

    private static ContinuousOptimizationProblem CreateSphere(int dimension) => // Build a fixed bounded search space and a sum-of-squares objective.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform(dimension, -5.0, 5.0), // Use the value computed by Uniform as argument 1.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere); // Use the sum-of-squares objective with its known minimum at the origin.

    private static double Sphere(ReadOnlySpan<double> x) // Provide the sum-of-squares objective used by the bounded-vector fixture.
    { // Prepare the local state needed to produce the result of Sphere.
        double sum = 0.0; // Start the coordinate sum from its additive identity.
        for (int i = 0; i < x.Length; i++) sum += x[i] * x[i]; // Accumulate one squared term per coordinate of the sphere objective.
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
} // End the fixture scope for ComprehensiveLearningPsoScientificTests.
