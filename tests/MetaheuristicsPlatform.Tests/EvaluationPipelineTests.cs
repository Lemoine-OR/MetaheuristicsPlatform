using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Delegates;
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class EvaluationPipelineTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for EvaluationPipelineTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DecodeRepairEvaluate_ComposesInOrder()
    { // Set up the input and exercise the contract under test.
        var pipeline =
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for pipeline before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>(
                    static (candidate, _) =>
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>(
                    static (solution, _) =>
                        solution.Value),
                new EvaluationCharacteristics(
                    false,
                    EvaluationCostHint.Light,
                    EvaluationVariabilityHint.Uniform),
                repair: // Set the repair input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionRepair<MutableSolution>(
                        static (solution, _) =>
                        { // Keep the callback's work scoped to the current invocation.
                            if (solution.Value >= 0)
                            {
                                return false;
                            }

                            solution.Value = 0;
                            return true;
                        }));

        int candidate = -5;

        EvaluationPipelineResult<MutableSolution> result =
            pipeline.Evaluate( // Compute result from the inputs supplied in the following call.
                ref candidate, // Supply the candidate solution to the evaluation operation.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(0.0, result.Fitness);
        Assert.True(result.WasRepaired);
        Assert.False(result.WasImproved);
        Assert.False(result.FeedbackApplied);
        Assert.Equal(-5, candidate);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BaldwinianImprovement_ChangesFitnessButNotCandidate()
    { // Set up the input and exercise the contract under test.
        var pipeline =
            CreateImprovingPipeline( // Compute pipeline from the inputs supplied in the following call.
                ImprovementFeedbackMode.Baldwinian);

        int candidate = 10;

        EvaluationPipelineResult<MutableSolution> result =
            pipeline.Evaluate( // Compute result from the inputs supplied in the following call.
                ref candidate, // Supply the candidate solution to the evaluation operation.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(5.0, result.Fitness);
        Assert.True(result.WasImproved);
        Assert.False(result.FeedbackApplied);
        Assert.Equal(10, candidate);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LamarckianImprovement_ProjectsSolutionBackToValueCandidate()
    { // Set up the input and exercise the contract under test.
        var pipeline =
            CreateImprovingPipeline( // Compute pipeline from the inputs supplied in the following call.
                ImprovementFeedbackMode.Lamarckian);

        int candidate = 10;

        EvaluationPipelineResult<MutableSolution> result =
            pipeline.Evaluate( // Compute result from the inputs supplied in the following call.
                ref candidate, // Supply the candidate solution to the evaluation operation.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(5.0, result.Fitness);
        Assert.True(result.WasImproved);
        Assert.True(result.FeedbackApplied);
        Assert.Equal(5, candidate);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LamarckianMode_RequiresFeedback()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentException>(
            () => // Defer the invalid call until the assertion can observe its exception.
                new EvaluationPipeline<int, MutableSolution>(
                    new DelegateSolutionDecoder<int, MutableSolution>(
                        static (candidate, _) =>
                            new MutableSolution(candidate)),
                    new DelegateSolutionEvaluator<MutableSolution>(
                        static (solution, _) =>
                            solution.Value),
                    new EvaluationCharacteristics(false),
                    improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                        new DelegateSolutionImprover<MutableSolution>(
                            static (_, _) => false),
                    feedbackMode: // Set the feedback mode input explicitly for EvaluationPipeline<int, MutableSolution>.
                        ImprovementFeedbackMode.Lamarckian));
    } // End the scenario after all assertions have been evaluated.

    private static EvaluationPipeline<int, MutableSolution>
        CreateImprovingPipeline(
            ImprovementFeedbackMode mode) =>
        new( // Assemble the target-typed result using the ordered inputs below.
            new DelegateSolutionDecoder<int, MutableSolution>(
                static (candidate, _) =>
                    new MutableSolution(candidate)),
            new DelegateSolutionEvaluator<MutableSolution>(
                static (solution, _) =>
                    solution.Value),
            new EvaluationCharacteristics(
                true,
                EvaluationCostHint.Medium,
                EvaluationVariabilityHint.Uniform),
            improver: // Set the improver input explicitly for the target-typed constructor.
                new DelegateSolutionImprover<MutableSolution>(
                    static (solution, _) =>
                    { // Keep the callback's work scoped to the current invocation.
                        solution.Value /= 2;
                        return true;
                    }),
            feedbackMode: // Set the feedback mode input explicitly for the target-typed constructor.
                mode,
            feedback: // Set the feedback input explicitly for the target-typed constructor.
                mode ==
                    ImprovementFeedbackMode.Lamarckian
                    ? new DelegateLamarckianFeedback<int, MutableSolution>(
                        static (
                            MutableSolution solution, // Use the solution representation supplied by the caller.
                            ref int candidate, // Allow this operation to update the candidate solution in the caller.
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        { // Keep the callback's work scoped to the current invocation.
                            candidate = // Update the candidate solution for the current search step.
                                solution.Value;
                        })
                    : null);

    private sealed class MutableSolution
    { // Keep scenario setup and checks for MutableSolution together.
        internal MutableSolution(int value)
        { // Establish the initial state of MutableSolution.
            Value = value;
        } // Complete MutableSolution construction after its initialization steps.

        internal int Value { get; set; }
    } // End the fixture scope for MutableSolution.
} // End the fixture scope for EvaluationPipelineTests.