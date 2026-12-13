using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class OptimizationContextExternalEvaluationTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for OptimizationContextExternalEvaluationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void NonImprovingExternalEvaluation_DoesNotNeedCandidate() // Verify the scenario for non improving external evaluation does not need candidate.
    { // Set up the input and exercise the contract under test.
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            CreateContext(); // Compute the context carrying run state and services using the operation and inputs below.

        context.Start(); // Publish the start of the run before its search steps proceed.

        context.RegisterExternalEvaluation( // Update run accounting for an objective that was evaluated outside the context's own evaluator.
            new[] { 1.0 }, // Supply the ordered entries as one input to the enclosing operation.
            1.0); // Use this fixed numeric input at argument 2 of RegisterExternalEvaluation.

        context.RegisterExternalEvaluation( // Update run accounting for an objective that was evaluated outside the context's own evaluator.
            2.0); // Use this fixed numeric input at argument 1 of RegisterExternalEvaluation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2, // Supply the expected value from the fixture's contract.
            context.State.Evaluations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1.0, // Supply the expected value from the fixture's contract.
            context.State.BestFitness); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ImprovingExternalEvaluation_WithoutCandidateIsRejected() // Verify the scenario for improving external evaluation without candidate is rejected.
    { // Set up the input and exercise the contract under test.
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            CreateContext(); // Compute the context carrying run state and services using the operation and inputs below.

        context.Start(); // Publish the start of the run before its search steps proceed.

        Assert.Throws<InvalidOperationException>( // Check how the operation rejects this invalid input or state.
            () => // Defer the invalid call until the assertion can observe its exception.
                context.RegisterExternalEvaluation( // Update run accounting for an objective that was evaluated outside the context's own evaluator.
                    1.0)); // Use this fixed numeric input at argument 1 of RegisterExternalEvaluation.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationContext<double[]> // Construct the context consumed by the caller.
        CreateContext() // Expose the result of create context through the OptimizationContext<double[]> contract.
    { // Assemble the fixture supplied by CreateContext.
        var descriptor = // Keep the descriptor local to the operation that uses it below.
            new MetaheuristicDescriptor // Construct the value used for the implementation descriptor before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                Id = "test", // Set the id for later work on this path.
                Name = "Test", // Set the constructed object's name before using it.
                SolutionModel = // Set the constructed object's solution model before using it.
                    MetaheuristicSolutionModel.Population // Use this value for the solution model update.
            }; // Keep the completed fixture settings together as one input.

        return new OptimizationContext<double[]>( // Package this path's result using OptimizationContext<double[]>.
            descriptor, // Pass the implementation descriptor to OptimizationContext<double[]>.
            new ArrayProblem(), // Construct the value consumed as input 2 to OptimizationContext<double[]>.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(1)); // Construct the value consumed as input 4 to OptimizationContext<double[]>.
    } // Keep fixture construction outside the assertions so the test can focus on the outcome.

    private sealed class ArrayProblem : // Keep the fixture inputs and operations supplied by ArrayProblem together.
        IOptimizationProblem<double[]> // Provide the IOptimizationProblem<double[]> contract through this implementation.
    { // Keep scenario setup and checks for ArrayProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate(double[] solution) => // Compute the objective or decision for the state supplied by the caller.
            solution[0]; // Produce the result of Evaluate from this expression.
    } // End the fixture scope for ArrayProblem.
} // End the fixture scope for OptimizationContextExternalEvaluationTests.