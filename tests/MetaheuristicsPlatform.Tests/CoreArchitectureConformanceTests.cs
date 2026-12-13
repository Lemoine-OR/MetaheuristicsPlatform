using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class CoreArchitectureConformanceTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for CoreArchitectureConformanceTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SingleSolutionSearch_UsesCommonContext() // Verify the scenario for single solution search uses common context.
    { // Set up the input and exercise the contract under test.
        MetaheuristicDescriptor descriptor = Descriptor( // Compute the implementation descriptor once for the operations that follow.
            "single-probe", // Supply the fixture text expected by Descriptor.
            MetaheuristicSolutionModel.SingleSolution, // Use MetaheuristicSolutionModel's single solution as an input to Descriptor.
            MetaheuristicFamily.TrajectoryBased, // Use MetaheuristicFamily's trajectory based as an input to Descriptor.
            MetaheuristicMechanism.Trajectory); // Use MetaheuristicMechanism's trajectory as an input to Descriptor.

        var context = NewContext(descriptor); // Compute the context carrying run state and services once for the operations that follow.
        context.Start(); // Publish the start of the run before its search steps proceed.

        double current = 8.0; // Keep the current local to the operation that uses it below.
        context.Evaluate(current); // Evaluate this input using the supplied objective contract.

        while (true) // Use the exit checks inside the loop to determine when the work is finished.
        { // Perform one pass while the loop condition still permits progress.
            StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                OptimizationResult<double> result = context.Complete(stop); // Keep the result local to the operation that uses it below.
                Assert.Equal(5.0, result.BestFitness); // Compare the observed result with the fixture's expectation.
                Assert.Equal(3, result.Statistics.Iterations); // Check how many iterations the run actually completed.
                return; // Exit this path before performing the remaining work of the operation.
            } // Keep the early return scoped to a positive stop decision.

            current -= 1.0; // Deduct this contribution from the incumbent solution.
            context.Evaluate(current); // Evaluate this input using the supplied objective contract.
            context.CompleteIteration(current); // Perform the complete iteration operation before continuing with this path.
        } // Return to the condition before attempting another pass.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PopulationBasedSearch_UsesSameCommonContext() // Verify the scenario for population based search uses same common context.
    { // Set up the input and exercise the contract under test.
        MetaheuristicDescriptor descriptor = Descriptor( // Compute the implementation descriptor once for the operations that follow.
            "population-probe", // Supply the fixture text expected by Descriptor.
            MetaheuristicSolutionModel.Population, // Use MetaheuristicSolutionModel's population as an input to Descriptor.
            MetaheuristicFamily.Evolutionary, // Use MetaheuristicFamily's evolutionary as an input to Descriptor.
            MetaheuristicMechanism.EvolutionaryOperators); // Use MetaheuristicMechanism's evolutionary operators as an input to Descriptor.

        var context = NewContext(descriptor); // Compute the context carrying run state and services once for the operations that follow.
        context.Start(); // Publish the start of the run before its search steps proceed.

        double[][] populations = // Keep the populations local to the operation that uses it below.
        { // Initialize array storage in representation order.
            new[] { 10.0, 8.0, 12.0 }, // Set entry 0 in the ordered data supplied by this initializer.
            new[] { 7.0, 6.0, 9.0 }, // Set entry 1 in the ordered data supplied by this initializer.
            new[] { 5.0, 4.0, 8.0 } // Set entry 2 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        foreach (double[] population in populations) // Process each population from the supplied sequence.
        { // Handle the current population from the input sequence.
            foreach (double candidate in population) // Process each candidate from the supplied sequence.
            { // Handle the current candidate from the input sequence.
                context.Evaluate(candidate); // Evaluate this input using the supplied objective contract.
            } // Finish the current candidate before advancing the sequence.

            context.CompleteIteration(); // Perform the complete iteration operation before continuing with this path.
        } // Finish the current population before advancing the sequence.

        StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
        OptimizationResult<double> result = context.Complete(stop); // Keep the result local to the operation that uses it below.

        Assert.True(stop.ShouldStop); // Require the predicate for this scenario to hold.
        Assert.Equal(4.0, result.BestFitness); // Compare the observed result with the fixture's expectation.
        Assert.Equal(9, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(3, result.Statistics.Iterations); // Check how many iterations the run actually completed.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NeighborhoodBasedSearch_UsesSameCommonContext() // Verify the scenario for neighborhood based search uses same common context.
    { // Set up the input and exercise the contract under test.
        MetaheuristicDescriptor descriptor = Descriptor( // Compute the implementation descriptor once for the operations that follow.
            "neighborhood-probe", // Supply the fixture text expected by Descriptor.
            MetaheuristicSolutionModel.SingleSolution, // Use MetaheuristicSolutionModel's single solution as an input to Descriptor.
            MetaheuristicFamily.LocalSearch | MetaheuristicFamily.TrajectoryBased, // Supply the final input to Descriptor before using its outcome.
            MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory); // Finish establishing the local descriptor before using it below.

        var context = NewContext(descriptor); // Compute the context carrying run state and services once for the operations that follow.
        context.Start(); // Publish the start of the run before its search steps proceed.

        double current = 10.0; // Keep the current local to the operation that uses it below.
        context.Evaluate(current); // Evaluate this input using the supplied objective contract.

        for (int iteration = 0; iteration < 3; iteration++) // Process the indexed range using iteration to select the current entry.
        { // Process the current item selected by the iteration index.
            double left = current - 1.0; // Keep the left local to the operation that uses it below.
            double right = current + 1.0; // Keep the right local to the operation that uses it below.

            double leftFitness = context.Evaluate(left); // Keep the left fitness local to the operation that uses it below.
            double rightFitness = context.Evaluate(right); // Keep the right fitness local to the operation that uses it below.

            current = leftFitness <= rightFitness ? left : right; // Update the incumbent solution for the current search step.
            context.CompleteIteration(current); // Perform the complete iteration operation before continuing with this path.
        } // Finish the current indexed update before advancing iteration.

        StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
        OptimizationResult<double> result = context.Complete(stop); // Keep the result local to the operation that uses it below.

        Assert.True(stop.ShouldStop); // Require the predicate for this scenario to hold.
        Assert.Equal(7.0, result.BestFitness); // Compare the observed result with the fixture's expectation.
        Assert.Equal(7, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationContext<double> NewContext(MetaheuristicDescriptor descriptor) => // Expose the result of new context through the OptimizationContext<double> contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            descriptor, // Initialize the constructed value using the implementation descriptor.
            new ScalarProblem(), // Construct the value consumed as input 2 to the enclosing constructor.
            new ImmutableSolutionCloner<double>(), // Construct the value consumed as input 3 to the enclosing constructor.
            new MaxIterationsStoppingCriterion(3), // Construct the value consumed as input 4 to the enclosing constructor.
            new OptimizationOptions { Seed = 1UL }); // Construct the value consumed as input 5 to the enclosing constructor.

    private static MetaheuristicDescriptor Descriptor( // Expose the result of descriptor through the MetaheuristicDescriptor contract.
        string id, // Expose the result of descriptor through the MetaheuristicDescriptor contract.
        MetaheuristicSolutionModel solutionModel, // Receive the solution model through the MetaheuristicSolutionModel contract.
        MetaheuristicFamily family, // Receive the family through the MetaheuristicFamily contract.
        MetaheuristicMechanism mechanism) => // Receive the mechanism through the MetaheuristicMechanism contract.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = id, // Set the id for later work on this path.
            Name = id, // Set the constructed object's name before using it.
            SolutionModel = solutionModel, // Set the constructed object's solution model before using it.
            Families = family, // Set the constructed object's families before using it.
            Mechanisms = mechanism, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = false // Set the constructed object's is stochastic before using it.
        }; // Keep the completed fixture settings together as one input.

    private sealed class ScalarProblem : IOptimizationProblem<double> // Provide the IOptimizationProblem<double> contract through ScalarProblem.
    { // Keep scenario setup and checks for ScalarProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(double solution) => solution; // Compute the objective or decision for the state supplied by the caller.
    } // End the fixture scope for ScalarProblem.
} // End the fixture scope for CoreArchitectureConformanceTests.