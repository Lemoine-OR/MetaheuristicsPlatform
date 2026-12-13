using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class OptimizationContextTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for OptimizationContextTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Context_TracksEvaluationsIterationsAndBest() // Verify the scenario for context tracks evaluations iterations and best.
    { // Set up the input and exercise the contract under test.
        var descriptor = new MetaheuristicDescriptor // Keep the descriptor local to the operation that uses it below.
        { // Supply the configuration values before the constructed object is used.
            Id = "test", // Set the id for later work on this path.
            Name = "Test Algorithm", // Set the constructed object's name before using it.
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = MetaheuristicFamily.Other, // Set the constructed object's families before using it.
            Mechanisms = MetaheuristicMechanism.None, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous // Set the constructed object's search spaces before using it.
        }; // Keep the completed fixture settings together as one input.

        var problem = new ScalarProblem(); // Keep the problem local to the operation that uses it below.
        var context = new OptimizationContext<double>( // Keep the context local to the operation that uses it below.
            descriptor, // Pass the implementation descriptor to OptimizationContext<double>.
            problem, // Pass the problem definition to OptimizationContext<double>.
            new ImmutableSolutionCloner<double>(), // Construct the value consumed as input 3 to OptimizationContext<double>.
            new MaxIterationsStoppingCriterion(2)); // Construct the value consumed as input 4 to OptimizationContext<double>.

        Assert.Equal(TimeSpan.Zero, context.State.Elapsed); // Compare the observed result with the fixture's expectation.
        context.Start(); // Publish the start of the run before its search steps proceed.
        TimeSpan runningElapsed = context.State.Elapsed; // Keep the running elapsed local to the operation that uses it below.
        context.Evaluate(5.0); // Evaluate this input using the supplied objective contract.
        context.CompleteIteration(); // Perform the complete iteration operation before continuing with this path.
        context.Evaluate(3.0); // Evaluate this input using the supplied objective contract.
        context.CompleteIteration(); // Perform the complete iteration operation before continuing with this path.

        StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
        OptimizationResult<double> result = context.Complete(stop); // Keep the result local to the operation that uses it below.

        Assert.True(stop.ShouldStop); // Require the predicate for this scenario to hold.
        Assert.Equal(3.0, result.BestFitness); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal(2, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(2, result.Statistics.Improvements); // Compare the observed result with the fixture's expectation.
        Assert.True(result.Statistics.Elapsed >= runningElapsed); // Require the predicate for this scenario to hold.
        Assert.Equal(result.Statistics.Elapsed, context.State.Elapsed); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationLimit_UsesCountBeforeReadingProblemSense() // Verify the scenario for evaluation limit uses count before reading problem sense.
    { // Set up the input and exercise the contract under test.
        var descriptor = new MetaheuristicDescriptor // Keep the descriptor local to the operation that uses it below.
        { // Supply the configuration values before the constructed object is used.
            Id = "evaluation-limit-test", // Set the id for later work on this path.
            Name = "Evaluation limit test", // Set the constructed object's name before using it.
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = MetaheuristicFamily.Other, // Set the constructed object's families before using it.
            Mechanisms = MetaheuristicMechanism.None, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous // Set the constructed object's search spaces before using it.
        }; // Keep the completed fixture settings together as one input.

        OptimizationContext<double>? context = null; // Start without the context carrying run state and services; populate it only when the operation finds a suitable value.
        var problem = new ScalarProblem // Keep the problem local to the operation that uses it below.
        { // Supply the configuration values before the constructed object is used.
            OnSenseRead = () => context?.RegisterExternalProbeEvaluation(1.0) // Set the constructed object's on sense read before using it.
        }; // Keep the completed fixture settings together as one input.
        context = new OptimizationContext<double>( // Update the context carrying run state and services for the current search step.
            descriptor, // Pass the implementation descriptor to OptimizationContext<double>.
            problem, // Pass the problem definition to OptimizationContext<double>.
            new ImmutableSolutionCloner<double>(), // Construct the value consumed as input 3 to OptimizationContext<double>.
            new MaxEvaluationsStoppingCriterion(1)); // Construct the value consumed as input 4 to OptimizationContext<double>.
        context.Start(); // Publish the start of the run before its search steps proceed.

        Assert.False(context.EvaluateStopping().ShouldStop); // Require the predicate for this rejection case to be false.
        Assert.Equal(1, context.State.Evaluations); // Compare the observed result with the fixture's expectation.
        Assert.True(context.EvaluateStopping().ShouldStop); // Require the predicate for this scenario to hold.
        Assert.Equal(2, context.State.Evaluations); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    private sealed class ScalarProblem : IOptimizationProblem<double> // Provide the IOptimizationProblem<double> contract through ScalarProblem.
    { // Keep scenario setup and checks for ScalarProblem together.
        public Action? OnSenseRead { get; init; } // Expose the on sense read through this member.

        public OptimizationSense Sense // Expose the sense through this member.
        { // Keep the property's read and write policies with its declaration.
            get // Read the value exposed by this property.
            { // Resolve the value exposed by this property.
                OnSenseRead?.Invoke(); // Notify the test observer when optimization sense is read.
                return OptimizationSense.Minimize; // Expose the resulting minimize to the caller.
            } // Finish reading the property value.
        } // Close the access contract before the next type member.

        public double Evaluate(double solution) => solution; // Compute the objective or decision for the state supplied by the caller.
    } // End the fixture scope for ScalarProblem.
} // End the fixture scope for OptimizationContextTests.