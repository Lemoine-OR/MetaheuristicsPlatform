using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class CallbackTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for CallbackTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ConvergenceTrace_RecordsOnlySelectedEvents() // Verify the scenario for convergence trace records only selected events.
    { // Set up the input and exercise the contract under test.
        var descriptor = new MetaheuristicDescriptor // Keep the descriptor local to the operation that uses it below.
        { // Supply the configuration values before the constructed object is used.
            Id = "test", // Set the id for later work on this path.
            Name = "Test Algorithm", // Set the constructed object's name before using it.
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = MetaheuristicFamily.Other, // Set the constructed object's families before using it.
            SearchSpaces = SearchSpaceKind.Continuous // Set the constructed object's search spaces before using it.
        }; // Keep the completed fixture settings together as one input.

        var trace = new ConvergenceTraceCallback<double>( // Keep the trace local to the operation that uses it below.
            OptimizationCallbackEvents.BestImproved | // Combine the specified bits with the mask used by this operation.
            OptimizationCallbackEvents.Completed); // Combine the enabled bits from both operands.

        var context = new OptimizationContext<double>( // Keep the context local to the operation that uses it below.
            descriptor, // Pass the implementation descriptor to OptimizationContext<double>.
            new ScalarProblem(), // Construct the value consumed as input 2 to OptimizationContext<double>.
            new ImmutableSolutionCloner<double>(), // Construct the value consumed as input 3 to OptimizationContext<double>.
            new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to OptimizationContext<double>.
            callback: trace); // Set the callback input explicitly for OptimizationContext<double>.

        context.Start(); // Publish the start of the run before its search steps proceed.
        context.Evaluate(5.0); // Evaluate this input using the supplied objective contract.
        context.Evaluate(3.0); // Evaluate this input using the supplied objective contract.
        context.CompleteIteration(); // Perform the complete iteration operation before continuing with this path.

        StoppingDecision decision = context.EvaluateStopping(); // Compute the checkpoint decision once for the operations that follow.
        context.Complete(decision); // Perform the complete operation before continuing with this path.

        IReadOnlyList<ConvergencePoint> points = trace.GetSnapshot(); // Keep the points local to the operation that uses it below.

        Assert.Equal(3, points.Count); // Compare the observed result with the fixture's expectation.
        Assert.Equal(OptimizationEventKind.BestImproved, points[0].EventKind); // Compare the observed result with the fixture's expectation.
        Assert.Equal(OptimizationEventKind.BestImproved, points[1].EventKind); // Compare the observed result with the fixture's expectation.
        Assert.Equal(OptimizationEventKind.Completed, points[2].EventKind); // Compare the observed result with the fixture's expectation.
        Assert.Equal(3.0, points[2].BestFitness); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    private sealed class ScalarProblem : IOptimizationProblem<double> // Provide the IOptimizationProblem<double> contract through ScalarProblem.
    { // Keep scenario setup and checks for ScalarProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(double solution) => solution; // Compute the objective or decision for the state supplied by the caller.
    } // End the fixture scope for ScalarProblem.
} // End the fixture scope for CallbackTests.