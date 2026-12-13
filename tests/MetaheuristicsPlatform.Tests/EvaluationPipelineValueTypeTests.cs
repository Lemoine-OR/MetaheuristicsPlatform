using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Delegates;
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class EvaluationPipelineValueTypeTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for EvaluationPipelineValueTypeTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void RefRepairAndImprove_PropagateForStructSolution()
    { // Set up the input and exercise the contract under test.
        var pipeline =
            new EvaluationPipeline<int, ValueSolution>(
                new DelegateSolutionDecoder<int, ValueSolution>(
                    static (candidate, _) =>
                        new ValueSolution(candidate)),
                new DelegateSolutionEvaluator<ValueSolution>(
                    static (solution, _) =>
                        solution.Value),
                new EvaluationCharacteristics(false),
                repair:
                    new DelegateSolutionRepair<ValueSolution>(
                        static (
                            ref ValueSolution solution,
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        { // Keep the callback's work scoped to the current invocation.
                            solution = // Update the solution representation for the current search step.
                                new ValueSolution(
                                    solution.Value + 2);

                            return true;
                        }),
                improver:
                    new DelegateSolutionImprover<ValueSolution>(
                        static (
                            ref ValueSolution solution,
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        { // Keep the callback's work scoped to the current invocation.
                            solution = // Update the solution representation for the current search step.
                                new ValueSolution(
                                    solution.Value * 3);

                            return true;
                        }),
                feedbackMode:
                    ImprovementFeedbackMode.Baldwinian);

        int candidate = 4;

        EvaluationPipelineResult<ValueSolution> result =
            pipeline.Evaluate(
                ref candidate, // Supply the candidate solution to the evaluation operation.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(result.WasRepaired);
        Assert.True(result.WasImproved);
        Assert.Equal(18.0, result.Fitness);
        Assert.Equal(18, result.Solution.Value);
        Assert.Equal(4, candidate);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ByValueDelegateAdapter_RejectsValueTypeRepair()
    { // Set up the input and exercise the contract under test.
        SolutionMutationDelegate<ValueSolution> repair =
            static (solution, _) =>
            { // Keep the callback's work scoped to the current invocation.
                solution = // Update the solution representation for the current search step.
                    new ValueSolution(
                        solution.Value + 1);

                return true;
            };

        Assert.Throws<ArgumentException>(
            () => // Defer the invalid call until the assertion can observe its exception.
                new DelegateSolutionRepair<ValueSolution>(
                    repair));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RefImprover_CanReplaceReferenceTypeSolution()
    { // Set up the input and exercise the contract under test.
        var pipeline =
            new EvaluationPipeline<int, ReferenceSolution>(
                new DelegateSolutionDecoder<int, ReferenceSolution>(
                    static (candidate, _) =>
                        new ReferenceSolution(candidate)),
                new DelegateSolutionEvaluator<ReferenceSolution>(
                    static (solution, _) =>
                        solution.Value),
                new EvaluationCharacteristics(false),
                improver:
                    new DelegateSolutionImprover<ReferenceSolution>(
                        static (
                            ref ReferenceSolution solution,
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        { // Keep the callback's work scoped to the current invocation.
                            solution = // Update the solution representation for the current search step.
                                new ReferenceSolution(
                                    solution.Value + 10);

                            return true;
                        }),
                feedbackMode:
                    ImprovementFeedbackMode.Baldwinian);

        int candidate = 5;

        EvaluationPipelineResult<ReferenceSolution> result =
            pipeline.Evaluate(
                ref candidate, // Supply the candidate solution to the evaluation operation.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(15.0, result.Fitness);
        Assert.Equal(15, result.Solution.Value);
    } // End the scenario after all assertions have been evaluated.

    private readonly record struct ValueSolution(int Value);

    private sealed record ReferenceSolution(int Value);
} // End the fixture scope for EvaluationPipelineValueTypeTests.