using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Delegates; // Bring the MetaheuristicsPlatform.Evaluation.Delegates contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class EvaluationPipelineProblemAdapterTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for EvaluationPipelineProblemAdapterTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void BaldwinianPipeline_CanBeUsedAsStandardOptimizationProblem() // Verify the scenario for baldwinian pipeline can be used as standard optimization problem.
    { // Set up the input and exercise the contract under test.
        var pipeline = // Keep the pipeline local to the operation that uses it below.
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for pipeline before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, MutableSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)), // Wrap the candidate in the mutable fixture representation before passing it on.
                new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, MutableSolution>.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value), // Supply the EvaluationPipeline<int, MutableSolution> instance constructed for this argument.
                new EvaluationCharacteristics(false), // Construct the value consumed as input 3 to EvaluationPipeline<int, MutableSolution>.
                improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionImprover<MutableSolution>( // Construct the DelegateSolutionImprover<MutableSolution> value consumed at this point.
                        static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value = 1; // Update the value on the existing instance.
                            return true; // Report the affirmative outcome for this path.
                        }), // Finish the fixture input before running or checking the operation.
                feedbackMode: // Set the feedback mode input explicitly for EvaluationPipeline<int, MutableSolution>.
                    ImprovementFeedbackMode.Baldwinian); // Finish establishing the local pipeline before using it below.

        var problem = // Keep the problem local to the operation that uses it below.
            new EvaluationPipelineProblemAdapter<int, MutableSolution>( // Construct the value used for the problem definition before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                pipeline); // Supply pipeline as input 2 to EvaluationPipelineProblemAdapter<int, MutableSolution>.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1.0, // Supply the expected value from the fixture's contract.
            problem.Evaluate(100)); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LamarckianPipeline_IsRejectedByValueOnlyProblemAdapter() // Verify the scenario for lamarckian pipeline is rejected by value only problem adapter.
    { // Set up the input and exercise the contract under test.
        var pipeline = // Keep the pipeline local to the operation that uses it below.
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for pipeline before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, MutableSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)), // Wrap the candidate in the mutable fixture representation before passing it on.
                new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, MutableSolution>.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value), // Supply the EvaluationPipeline<int, MutableSolution> instance constructed for this argument.
                new EvaluationCharacteristics(false), // Construct the value consumed as input 3 to EvaluationPipeline<int, MutableSolution>.
                improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionImprover<MutableSolution>( // Construct the DelegateSolutionImprover<MutableSolution> value consumed at this point.
                        static (_, _) => false), // Provide the callback that supplies this argument's behavior when invoked.
                feedbackMode: // Set the feedback mode input explicitly for EvaluationPipeline<int, MutableSolution>.
                    ImprovementFeedbackMode.Lamarckian, // Supply the EvaluationPipeline<int, MutableSolution> instance constructed for this argument.
                feedback: // Set the feedback input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateLamarckianFeedback<int, MutableSolution>( // Construct the DelegateLamarckianFeedback<int, MutableSolution> value consumed at this point.
                        static ( // Provide the callback that supplies this argument's behavior when invoked.
                            MutableSolution solution, // Use the solution representation supplied by the caller.
                            ref int candidate, // Allow this operation to update the candidate solution in the caller.
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        { // Keep the callback's work scoped to the current invocation.
                            candidate = // Update the candidate solution for the current search step.
                                solution.Value; // Use this value for the candidate update.
                        })); // Finish establishing the local pipeline before using it below.

        Assert.Throws<ArgumentException>( // Check how the operation rejects this invalid input or state.
            () => // Defer the invalid call until the assertion can observe its exception.
                new EvaluationPipelineProblemAdapter<int, MutableSolution>( // Construct the EvaluationPipelineProblemAdapter<int, MutableSolution> value consumed at this point.
                    OptimizationSense.Minimize, // Treat lower objective values as preferable.
                    pipeline)); // Supply pipeline as input 2 to EvaluationPipelineProblemAdapter<int, MutableSolution>.
    } // End the scenario after all assertions have been evaluated.

    private sealed class MutableSolution // Keep the fixture inputs and operations supplied by MutableSolution together.
    { // Keep scenario setup and checks for MutableSolution together.
        internal MutableSolution(int value) // Initialize a MutableSolution with the state supplied by its caller.
        { // Establish the initial state of MutableSolution.
            Value = value; // Set the value for later work on this path.
        } // Complete MutableSolution construction after its initialization steps.

        internal int Value { get; set; } // Expose the value through this member.
    } // End the fixture scope for MutableSolution.
} // End the fixture scope for EvaluationPipelineProblemAdapterTests.