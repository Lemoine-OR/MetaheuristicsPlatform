using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Delegates; // Bring the MetaheuristicsPlatform.Evaluation.Delegates contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class EvaluationPipelineTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for EvaluationPipelineTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DecodeRepairEvaluate_ComposesInOrder() // Verify the scenario for decode repair evaluate composes in order.
    { // Set up the input and exercise the contract under test.
        var pipeline = // Keep the pipeline local to the operation that uses it below.
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for pipeline before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, MutableSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)), // Wrap the candidate in the mutable fixture representation before passing it on.
                new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, MutableSolution>.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value), // Supply the EvaluationPipeline<int, MutableSolution> instance constructed for this argument.
                new EvaluationCharacteristics( // Construct the value consumed as input 3 to EvaluationPipeline<int, MutableSolution>.
                    false, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                    EvaluationCostHint.Light, // Read the light value for EvaluationCharacteristics.
                    EvaluationVariabilityHint.Uniform), // Read the uniform value for EvaluationCharacteristics.
                repair: // Set the repair input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionRepair<MutableSolution>( // Construct the DelegateSolutionRepair<MutableSolution> value consumed at this point.
                        static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        { // Keep the callback's work scoped to the current invocation.
                            if (solution.Value >= 0) // Enter this case when the value reaches the upper side of the comparison boundary.
                            { // Resolve this case immediately instead of running the rest of the operation.
                                return false; // Report the negative outcome for this path.
                            } // Continue into the remaining work only when this early-return condition does not hold.

                            solution.Value = 0; // Update the value on the existing instance.
                            return true; // Report the affirmative outcome for this path.
                        })); // Finish establishing the local pipeline before using it below.

        int candidate = -5; // Keep the candidate local to the operation that uses it below.

        EvaluationPipelineResult<MutableSolution> result = // Keep the result local to the operation that uses it below.
            pipeline.Evaluate( // Compute result from the inputs supplied in the following call.
                ref candidate, // Supply the candidate solution to the evaluation operation.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(0.0, result.Fitness); // Compare the observed result with the fixture's expectation.
        Assert.True(result.WasRepaired); // Require the predicate for this scenario to hold.
        Assert.False(result.WasImproved); // Require the predicate for this rejection case to be false.
        Assert.False(result.FeedbackApplied); // Require the predicate for this rejection case to be false.
        Assert.Equal(-5, candidate); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BaldwinianImprovement_ChangesFitnessButNotCandidate() // Verify the scenario for baldwinian improvement changes fitness but not candidate.
    { // Set up the input and exercise the contract under test.
        var pipeline = // Keep the pipeline local to the operation that uses it below.
            CreateImprovingPipeline( // Compute pipeline from the inputs supplied in the following call.
                ImprovementFeedbackMode.Baldwinian); // Use ImprovementFeedbackMode's baldwinian as an input to CreateImprovingPipeline.

        int candidate = 10; // Keep the candidate local to the operation that uses it below.

        EvaluationPipelineResult<MutableSolution> result = // Keep the result local to the operation that uses it below.
            pipeline.Evaluate( // Compute result from the inputs supplied in the following call.
                ref candidate, // Supply the candidate solution to the evaluation operation.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(5.0, result.Fitness); // Compare the observed result with the fixture's expectation.
        Assert.True(result.WasImproved); // Require the predicate for this scenario to hold.
        Assert.False(result.FeedbackApplied); // Require the predicate for this rejection case to be false.
        Assert.Equal(10, candidate); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LamarckianImprovement_ProjectsSolutionBackToValueCandidate() // Verify the scenario for lamarckian improvement projects solution back to value candidate.
    { // Set up the input and exercise the contract under test.
        var pipeline = // Keep the pipeline local to the operation that uses it below.
            CreateImprovingPipeline( // Compute pipeline from the inputs supplied in the following call.
                ImprovementFeedbackMode.Lamarckian); // Use ImprovementFeedbackMode's lamarckian as an input to CreateImprovingPipeline.

        int candidate = 10; // Keep the candidate local to the operation that uses it below.

        EvaluationPipelineResult<MutableSolution> result = // Keep the result local to the operation that uses it below.
            pipeline.Evaluate( // Compute result from the inputs supplied in the following call.
                ref candidate, // Supply the candidate solution to the evaluation operation.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(5.0, result.Fitness); // Compare the observed result with the fixture's expectation.
        Assert.True(result.WasImproved); // Require the predicate for this scenario to hold.
        Assert.True(result.FeedbackApplied); // Require the predicate for this scenario to hold.
        Assert.Equal(5, candidate); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LamarckianMode_RequiresFeedback() // Verify the scenario for lamarckian mode requires feedback.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentException>( // Check how the operation rejects this invalid input or state.
            () => // Defer the invalid call until the assertion can observe its exception.
                new EvaluationPipeline<int, MutableSolution>( // Construct the EvaluationPipeline<int, MutableSolution> value consumed at this point.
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
                        ImprovementFeedbackMode.Lamarckian)); // Apply Throws at this point before continuing.
    } // End the scenario after all assertions have been evaluated.

    private static EvaluationPipeline<int, MutableSolution> // Construct the improving pipeline consumed by the caller.
        CreateImprovingPipeline( // Expose the result of create improving pipeline through the EvaluationPipeline<int, MutableSolution> contract.
            ImprovementFeedbackMode mode) => // Receive the mode through the ImprovementFeedbackMode contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to the enclosing constructor.
                static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                    new MutableSolution(candidate)), // Wrap the candidate in the mutable fixture representation before passing it on.
            new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to the enclosing constructor.
                static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                    solution.Value), // Complete the nested call or constructor before passing its value to the enclosing operation.
            new EvaluationCharacteristics( // Construct the value consumed as input 3 to the enclosing constructor.
                true, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                EvaluationCostHint.Medium, // Read the medium value for EvaluationCharacteristics.
                EvaluationVariabilityHint.Uniform), // Read the uniform value for EvaluationCharacteristics.
            improver: // Set the improver input explicitly for the target-typed constructor.
                new DelegateSolutionImprover<MutableSolution>( // Construct the DelegateSolutionImprover<MutableSolution> value consumed at this point.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                    { // Keep the callback's work scoped to the current invocation.
                        solution.Value /= 2; // Normalize the value by this divisor.
                        return true; // Report the affirmative outcome for this path.
                    }), // Finish the fixture input before running or checking the operation.
            feedbackMode: // Set the feedback mode input explicitly for the target-typed constructor.
                mode, // Complete the nested call or constructor before passing its value to the enclosing operation.
            feedback: // Set the feedback input explicitly for the target-typed constructor.
                mode == // Evaluate the comparison used by this decision.
                    ImprovementFeedbackMode.Lamarckian // Compare the preceding value against this reference.
                    ? new DelegateLamarckianFeedback<int, MutableSolution>( // Use this value when the preceding condition holds.
                        static ( // Provide the callback that supplies this argument's behavior when invoked.
                            MutableSolution solution, // Use the solution representation supplied by the caller.
                            ref int candidate, // Allow this operation to update the candidate solution in the caller.
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        { // Keep the callback's work scoped to the current invocation.
                            candidate = // Update the candidate solution for the current search step.
                                solution.Value; // Use this value for the candidate update.
                        }) // Finish the fixture input before running or checking the operation.
                    : null); // Use this alternative when the preceding condition fails.

    private sealed class MutableSolution // Keep the fixture inputs and operations supplied by MutableSolution together.
    { // Keep scenario setup and checks for MutableSolution together.
        internal MutableSolution(int value) // Initialize a MutableSolution with the state supplied by its caller.
        { // Establish the initial state of MutableSolution.
            Value = value; // Set the value for later work on this path.
        } // Complete MutableSolution construction after its initialization steps.

        internal int Value { get; set; } // Expose the value through this member.
    } // End the fixture scope for MutableSolution.
} // End the fixture scope for EvaluationPipelineTests.