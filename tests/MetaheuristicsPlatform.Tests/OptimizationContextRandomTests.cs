using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class OptimizationContextRandomTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for OptimizationContextRandomTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ContextsWithSameSeed_ExposeSameRandomSequence() // Verify the scenario for contexts with same seed expose same random sequence.
    { // Set up the input and exercise the contract under test.
        OptimizationContext<double> first = CreateContext(20260814UL); // Keep the first local to the operation that uses it below.
        OptimizationContext<double> second = CreateContext(20260814UL); // Keep the second local to the operation that uses it below.

        for (int i = 0; i < 100; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            Assert.Equal(first.Random.NextUInt64(), second.Random.NextUInt64()); // Compare the observed result with the fixture's expectation.
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationContext<double> CreateContext(ulong seed) // Construct the context consumed by the caller.
    { // Assemble the fixture supplied by CreateContext.
        var descriptor = new MetaheuristicDescriptor // Keep the descriptor local to the operation that uses it below.
        { // Supply the configuration values before the constructed object is used.
            Id = "test", // Set the id for later work on this path.
            Name = "Test Algorithm", // Set the constructed object's name before using it.
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = MetaheuristicFamily.Other, // Set the constructed object's families before using it.
            SearchSpaces = SearchSpaceKind.Continuous // Set the constructed object's search spaces before using it.
        }; // Keep the completed fixture settings together as one input.

        return new OptimizationContext<double>( // Package this path's result using OptimizationContext<double>.
            descriptor, // Pass the implementation descriptor to OptimizationContext<double>.
            new ScalarProblem(), // Construct the value consumed as input 2 to OptimizationContext<double>.
            new ImmutableSolutionCloner<double>(), // Construct the value consumed as input 3 to OptimizationContext<double>.
            new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to OptimizationContext<double>.
            new OptimizationOptions { Seed = seed }); // Construct the value consumed as input 5 to OptimizationContext<double>.
    } // Keep fixture construction outside the assertions so the test can focus on the outcome.

    private sealed class ScalarProblem : IOptimizationProblem<double> // Provide the IOptimizationProblem<double> contract through ScalarProblem.
    { // Keep scenario setup and checks for ScalarProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(double solution) => solution; // Compute the objective or decision for the state supplied by the caller.
    } // End the fixture scope for ScalarProblem.
} // End the fixture scope for OptimizationContextRandomTests.