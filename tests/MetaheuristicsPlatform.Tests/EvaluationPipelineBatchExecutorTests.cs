using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Delegates;
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class EvaluationPipelineBatchExecutorTests
{ // Keep scenario setup and checks for EvaluationPipelineBatchExecutorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ParallelLamarckianBatch_UpdatesCandidatesAndFitness()
    { // Set up the input and exercise the contract under test.
        int[] candidates =
            Enumerable.Range(1, 64)
                .Select(static value => value * 2)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        double[] fitness =
            new double[candidates.Length];

        var pipeline =
            new EvaluationPipeline<int, MutableSolution>(
                new DelegateSolutionDecoder<int, MutableSolution>(
                    static (candidate, _) =>
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>(
                    static (solution, _) =>
                        solution.Value * solution.Value),
                new EvaluationCharacteristics(
                    true,
                    EvaluationCostHint.Heavy,
                    EvaluationVariabilityHint.High),
                improver:
                    new DelegateSolutionImprover<MutableSolution>(
                        static (solution, _) =>
                        {
                            solution.Value /= 2;
                            return true;
                        }),
                feedbackMode:
                    ImprovementFeedbackMode.Lamarckian,
                feedback:
                    new DelegateLamarckianFeedback<int, MutableSolution>(
                        static (
                            MutableSolution solution,
                            ref int candidate,
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        {
                            candidate =
                                solution.Value;
                        }));

        EvaluationPipelineBatchExecutor.Evaluate(
            candidates,
            fitness,
            representationDimension: 1,
            pipeline,
            new EvaluationExecutionOptions
            { // Supply the configuration values before the constructed object is used.
                Mode =
                    EvaluationExecutionMode.Parallel,
                MaxDegreeOfParallelism = 4
            },
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        for (int i = 0;
             i < candidates.Length;
             i++)
        { // Process the current item selected by the i index.
            int expected = i + 1;

            Assert.Equal( // Compare the observed result with the value required by this scenario.
                expected, // Supply the expected value from the fixture's contract.
                candidates[i]); // Read the observed result to compare against the expectation.

            Assert.Equal( // Compare the observed result with the value required by this scenario.
                expected * expected, // Supply the expected value from the fixture's contract.
                fitness[i]); // Read the observed result to compare against the expectation.
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    private sealed class MutableSolution
    { // Keep scenario setup and checks for MutableSolution together.
        internal MutableSolution(int value)
        { // Establish the initial state of MutableSolution.
            Value = value;
        } // Complete MutableSolution construction after its initialization steps.

        internal int Value { get; set; }
    } // End the fixture scope for MutableSolution.
} // End the fixture scope for EvaluationPipelineBatchExecutorTests.