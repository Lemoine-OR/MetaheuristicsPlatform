using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Delegates; // Bring the MetaheuristicsPlatform.Evaluation.Delegates contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class EvaluationPipelineValueTypeTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for EvaluationPipelineValueTypeTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void RefRepairAndImprove_PropagateForStructSolution() // Verify the scenario for ref repair and improve propagate for struct solution.
    { // Set up the input and exercise the contract under test.
        var pipeline = // Keep the pipeline local to the operation that uses it below.
            new EvaluationPipeline<int, ValueSolution>( // Construct the value used for pipeline before invoking its consumers.
                new DelegateSolutionDecoder<int, ValueSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, ValueSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new ValueSolution(candidate)), // Supply the EvaluationPipeline<int, ValueSolution> instance constructed for this argument.
                new DelegateSolutionEvaluator<ValueSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, ValueSolution>.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value), // Supply the EvaluationPipeline<int, ValueSolution> instance constructed for this argument.
                new EvaluationCharacteristics(false), // Construct the value consumed as input 3 to EvaluationPipeline<int, ValueSolution>.
                repair: // Set the repair input explicitly for EvaluationPipeline<int, ValueSolution>.
                    new DelegateSolutionRepair<ValueSolution>( // Construct the DelegateSolutionRepair<ValueSolution> value consumed at this point.
                        static ( // Provide the callback that supplies this argument's behavior when invoked.
                            ref ValueSolution solution, // Allow this operation to update the solution representation in the caller.
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        { // Keep the callback's work scoped to the current invocation.
                            solution = // Update the solution representation for the current search step.
                                new ValueSolution( // Use this value for the solution update.
                                    solution.Value + 2); // Pass the sum of these contributions to ValueSolution.

                            return true; // Report the affirmative outcome for this path.
                        }), // Finish the fixture input before running or checking the operation.
                improver: // Set the improver input explicitly for EvaluationPipeline<int, ValueSolution>.
                    new DelegateSolutionImprover<ValueSolution>( // Construct the DelegateSolutionImprover<ValueSolution> value consumed at this point.
                        static ( // Provide the callback that supplies this argument's behavior when invoked.
                            ref ValueSolution solution, // Allow this operation to update the solution representation in the caller.
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        { // Keep the callback's work scoped to the current invocation.
                            solution = // Update the solution representation for the current search step.
                                new ValueSolution( // Use this value for the solution update.
                                    solution.Value * 3); // Use the scaled result as input 1 to ValueSolution.

                            return true; // Report the affirmative outcome for this path.
                        }), // Finish the fixture input before running or checking the operation.
                feedbackMode: // Set the feedback mode input explicitly for EvaluationPipeline<int, ValueSolution>.
                    ImprovementFeedbackMode.Baldwinian); // Finish establishing the local pipeline before using it below.

        int candidate = 4; // Keep the candidate local to the operation that uses it below.

        EvaluationPipelineResult<ValueSolution> result = // Keep the result local to the operation that uses it below.
            pipeline.Evaluate( // Compute result from the inputs supplied in the following call.
                ref candidate, // Supply the candidate solution to the evaluation operation.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(result.WasRepaired); // Require the predicate for this scenario to hold.
        Assert.True(result.WasImproved); // Require the predicate for this scenario to hold.
        Assert.Equal(18.0, result.Fitness); // Compare the observed result with the fixture's expectation.
        Assert.Equal(18, result.Solution.Value); // Compare the observed result with the fixture's expectation.
        Assert.Equal(4, candidate); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ByValueDelegateAdapter_RejectsValueTypeRepair() // Verify the scenario for by value delegate adapter rejects value type repair.
    { // Set up the input and exercise the contract under test.
        SolutionMutationDelegate<ValueSolution> repair = // Keep the repair local to the operation that uses it below.
            static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                solution = // Update the solution representation for the current search step.
                    new ValueSolution( // Use this value for the solution update.
                        solution.Value + 1); // Pass the sum of these contributions to ValueSolution.

                return true; // Report the affirmative outcome for this path.
            }; // Finish preparing the repair for subsequent use.

        Assert.Throws<ArgumentException>( // Check how the operation rejects this invalid input or state.
            () => // Defer the invalid call until the assertion can observe its exception.
                new DelegateSolutionRepair<ValueSolution>( // Construct the DelegateSolutionRepair<ValueSolution> value consumed at this point.
                    repair)); // Supply repair as input 1 to DelegateSolutionRepair<ValueSolution>.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RefImprover_CanReplaceReferenceTypeSolution() // Verify the scenario for ref improver can replace reference type solution.
    { // Set up the input and exercise the contract under test.
        var pipeline = // Keep the pipeline local to the operation that uses it below.
            new EvaluationPipeline<int, ReferenceSolution>( // Construct the value used for pipeline before invoking its consumers.
                new DelegateSolutionDecoder<int, ReferenceSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, ReferenceSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new ReferenceSolution(candidate)), // Supply the EvaluationPipeline<int, ReferenceSolution> instance constructed for this argument.
                new DelegateSolutionEvaluator<ReferenceSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, ReferenceSolution>.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value), // Supply the EvaluationPipeline<int, ReferenceSolution> instance constructed for this argument.
                new EvaluationCharacteristics(false), // Construct the value consumed as input 3 to EvaluationPipeline<int, ReferenceSolution>.
                improver: // Set the improver input explicitly for EvaluationPipeline<int, ReferenceSolution>.
                    new DelegateSolutionImprover<ReferenceSolution>( // Construct the DelegateSolutionImprover<ReferenceSolution> value consumed at this point.
                        static ( // Provide the callback that supplies this argument's behavior when invoked.
                            ref ReferenceSolution solution, // Allow this operation to update the solution representation in the caller.
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        { // Keep the callback's work scoped to the current invocation.
                            solution = // Update the solution representation for the current search step.
                                new ReferenceSolution( // Use this value for the solution update.
                                    solution.Value + 10); // Pass the sum of these contributions to ReferenceSolution.

                            return true; // Report the affirmative outcome for this path.
                        }), // Finish the fixture input before running or checking the operation.
                feedbackMode: // Set the feedback mode input explicitly for EvaluationPipeline<int, ReferenceSolution>.
                    ImprovementFeedbackMode.Baldwinian); // Finish establishing the local pipeline before using it below.

        int candidate = 5; // Keep the candidate local to the operation that uses it below.

        EvaluationPipelineResult<ReferenceSolution> result = // Keep the result local to the operation that uses it below.
            pipeline.Evaluate( // Compute result from the inputs supplied in the following call.
                ref candidate, // Supply the candidate solution to the evaluation operation.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(15.0, result.Fitness); // Compare the observed result with the fixture's expectation.
        Assert.Equal(15, result.Solution.Value); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    private readonly record struct ValueSolution(int Value); // Keep the fixture inputs and operations supplied by ValueSolution together.

    private sealed record ReferenceSolution(int Value); // Keep the fixture inputs and operations supplied by ReferenceSolution together.
} // End the fixture scope for EvaluationPipelineValueTypeTests.