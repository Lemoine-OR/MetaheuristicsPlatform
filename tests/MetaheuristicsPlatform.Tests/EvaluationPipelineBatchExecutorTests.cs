using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Delegates; // Bring the MetaheuristicsPlatform.Evaluation.Delegates contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class EvaluationPipelineBatchExecutorTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for EvaluationPipelineBatchExecutorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ParallelLamarckianBatch_UpdatesCandidatesAndFitness() // Verify the scenario for parallel lamarckian batch updates candidates and fitness.
    { // Set up the input and exercise the contract under test.
        int[] candidates = // Keep the candidates local to the operation that uses it below.
            Enumerable.Range(1, 64) // Use the result of ToArray as the candidates for subsequent work.
                .Select(static value => value * 2) // Project each input entry to the form consumed by the next stage.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        double[] fitness = // Allocate storage for the fitness data before filling its entries.
            new double[candidates.Length]; // Allocate the array that will hold the fitness data.

        var pipeline = // Keep the pipeline local to the operation that uses it below.
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for pipeline before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, MutableSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)), // Wrap the candidate in the mutable fixture representation before passing it on.
                new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, MutableSolution>.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value * solution.Value), // Supply the EvaluationPipeline<int, MutableSolution> instance constructed for this argument.
                new EvaluationCharacteristics( // Construct the value consumed as input 3 to EvaluationPipeline<int, MutableSolution>.
                    true, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                    EvaluationCostHint.Heavy, // Read the heavy value for EvaluationCharacteristics.
                    EvaluationVariabilityHint.High), // Read the high value for EvaluationCharacteristics.
                improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionImprover<MutableSolution>( // Construct the DelegateSolutionImprover<MutableSolution> value consumed at this point.
                        static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value /= 2; // Normalize the value by this divisor.
                            return true; // Report the affirmative outcome for this path.
                        }), // Finish the fixture input before running or checking the operation.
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

        EvaluationPipelineBatchExecutor.Evaluate( // Evaluate this input using the supplied objective contract.
            candidates, // Supply candidates as input 1 to Evaluate.
            fitness, // Supply the fitness data to the evaluation operation.
            representationDimension: 1, // Set the representation dimension input explicitly for Evaluate.
            pipeline, // Supply pipeline as input 4 to Evaluate.
            new EvaluationExecutionOptions // Configure evaluation scheduling for the scenario.
            { // Supply the configuration values before the constructed object is used.
                Mode = // Select the behavior branch that this fixture is intended to exercise.
                    EvaluationExecutionMode.Parallel, // Use this value for the mode update.
                MaxDegreeOfParallelism = 4 // Set the constructed object's max degree of parallelism before using it.
            }, // Keep the completed fixture settings together as one input.
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < candidates.Length; // Keep this pass within the range ending at candidates.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            int expected = i + 1; // Keep the expected local to the operation that uses it below.

            Assert.Equal( // Compare the observed result with the value required by this scenario.
                expected, // Supply the expected value from the fixture's contract.
                candidates[i]); // Read the observed result to compare against the expectation.

            Assert.Equal( // Compare the observed result with the value required by this scenario.
                expected * expected, // Supply the expected value from the fixture's contract.
                fitness[i]); // Read the observed result to compare against the expectation.
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    private sealed class MutableSolution // Keep the fixture inputs and operations supplied by MutableSolution together.
    { // Keep scenario setup and checks for MutableSolution together.
        internal MutableSolution(int value) // Initialize a MutableSolution with the state supplied by its caller.
        { // Establish the initial state of MutableSolution.
            Value = value; // Set the value for later work on this path.
        } // Complete MutableSolution construction after its initialization steps.

        internal int Value { get; set; } // Expose the value through this member.
    } // End the fixture scope for MutableSolution.
} // End the fixture scope for EvaluationPipelineBatchExecutorTests.