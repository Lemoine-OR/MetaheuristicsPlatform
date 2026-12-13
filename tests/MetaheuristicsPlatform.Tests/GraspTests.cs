using MetaheuristicsPlatform.Algorithms.Constructive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class GraspTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for GraspTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void AlphaZeroKeepsOnlyGreedyBestCandidateForMinimizationScore() // Verify the scenario for alpha zero keeps only greedy best candidate for minimization score.
    { // Set up the input and exercise the contract under test.
        var procedure = // Keep the procedure local to the operation that uses it below.
            new CanonicalGraspConstructionProcedure<int, int, ThreeCandidateEnumerator>( // Construct the value used for procedure before invoking its consumers.
                new OneStepConstructionModel(GraspGreedyScoreSense.Minimize)); // Construct the value consumed as input 1 to CanonicalGraspConstructionProcedure<int, int, ThreeCandidateEnumerator>.

        GraspConstructionResult<int> result = // Keep the result local to the operation that uses it below.
            procedure.Construct( // Compute result from the inputs supplied in the following call.
                new DistanceProblem(), // Construct the value consumed as input 1 to Construct.
                new AlwaysReplaceRandomSource(), // Construct the value consumed as input 2 to Construct.
                alpha: 0.0, // Set the alpha input explicitly for Construct.
                maximumConstructionSteps: 10, // Set the maximum construction steps input explicitly for Construct.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(1, result.Solution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, result.ConstructionSteps); // Compare the observed result with the fixture's expectation.
        Assert.Equal(6, result.GreedyScoreEvaluations); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AlphaOneAdmitsEntireCandidateListAndUsesUniformReservoirSelection() // Verify the scenario for alpha one admits entire candidate list and uses uniform reservoir selection.
    { // Set up the input and exercise the contract under test.
        var procedure = // Keep the procedure local to the operation that uses it below.
            new CanonicalGraspConstructionProcedure<int, int, ThreeCandidateEnumerator>( // Construct the value used for procedure before invoking its consumers.
                new OneStepConstructionModel(GraspGreedyScoreSense.Minimize)); // Construct the value consumed as input 1 to CanonicalGraspConstructionProcedure<int, int, ThreeCandidateEnumerator>.

        GraspConstructionResult<int> result = // Keep the result local to the operation that uses it below.
            procedure.Construct( // Compute result from the inputs supplied in the following call.
                new DistanceProblem(), // Construct the value consumed as input 1 to Construct.
                new AlwaysReplaceRandomSource(), // Construct the value consumed as input 2 to Construct.
                alpha: 1.0, // Set the alpha input explicitly for Construct.
                maximumConstructionSteps: 10, // Set the maximum construction steps input explicitly for Construct.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(3, result.Solution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AlphaZeroRespectsMaximizationGreedyScore() // Verify the scenario for alpha zero respects maximization greedy score.
    { // Set up the input and exercise the contract under test.
        var procedure = // Keep the procedure local to the operation that uses it below.
            new CanonicalGraspConstructionProcedure<int, int, ThreeCandidateEnumerator>( // Construct the value used for procedure before invoking its consumers.
                new OneStepConstructionModel(GraspGreedyScoreSense.Maximize)); // Construct the value consumed as input 1 to CanonicalGraspConstructionProcedure<int, int, ThreeCandidateEnumerator>.

        GraspConstructionResult<int> result = // Keep the result local to the operation that uses it below.
            procedure.Construct( // Compute result from the inputs supplied in the following call.
                new DistanceProblem(), // Construct the value consumed as input 1 to Construct.
                new AlwaysReplaceRandomSource(), // Construct the value consumed as input 2 to Construct.
                alpha: 0.0, // Set the alpha input explicitly for Construct.
                maximumConstructionSteps: 10, // Set the maximum construction steps input explicitly for Construct.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(3, result.Solution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ConstructionIsAdaptiveAndRecomputesCandidateScoresAfterEachSelection() // Verify the scenario for construction is adaptive and recomputes candidate scores after each selection.
    { // Set up the input and exercise the contract under test.
        var model = new AdaptiveTargetConstructionModel(); // Keep the model local to the operation that uses it below.

        var procedure = // Keep the procedure local to the operation that uses it below.
            new CanonicalGraspConstructionProcedure<int, int, ThreeCandidateEnumerator>( // Construct the value used for procedure before invoking its consumers.
                model); // Supply model as input 1 to CanonicalGraspConstructionProcedure<int, int, ThreeCandidateEnumerator>.

        GraspConstructionResult<int> result = // Keep the result local to the operation that uses it below.
            procedure.Construct( // Compute result from the inputs supplied in the following call.
                new DistanceProblem(), // Construct the value consumed as input 1 to Construct.
                new AlwaysReplaceRandomSource(), // Construct the value consumed as input 2 to Construct.
                alpha: 0.0, // Set the alpha input explicitly for Construct.
                maximumConstructionSteps: 10, // Set the maximum construction steps input explicitly for Construct.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(5, result.Solution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, result.ConstructionSteps); // Compare the observed result with the fixture's expectation.
        Assert.Equal(12, result.GreedyScoreEvaluations); // Compare the observed result with the fixture's expectation.
        Assert.Equal(12, model.ScoreCalls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ConstructionRejectsNonFiniteGreedyScores() // Verify the scenario for construction rejects non finite greedy scores.
    { // Set up the input and exercise the contract under test.
        var procedure = // Keep the procedure local to the operation that uses it below.
            new CanonicalGraspConstructionProcedure<int, int, ThreeCandidateEnumerator>( // Construct the value used for procedure before invoking its consumers.
                new NonFiniteConstructionModel()); // Construct the value consumed as input 1 to CanonicalGraspConstructionProcedure<int, int, ThreeCandidateEnumerator>.

        Assert.Throws<InvalidOperationException>(() => // Check how the operation rejects this invalid input or state.
            procedure.Construct( // Supply the final input to Construct before using its outcome.
                new DistanceProblem(), // Construct the value consumed as input 1 to Construct.
                new AlwaysReplaceRandomSource(), // Construct the value consumed as input 2 to Construct.
                alpha: 0.2, // Set the alpha input explicitly for Construct.
                maximumConstructionSteps: 10, // Set the maximum construction steps input explicitly for Construct.
                TestContext.Current.CancellationToken)); // Pass the caller's cancellation signal to Construct.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ConstructionRejectsIncompleteSolutionWithNoCandidates() // Verify the scenario for construction rejects incomplete solution with no candidates.
    { // Set up the input and exercise the contract under test.
        var procedure = // Keep the procedure local to the operation that uses it below.
            new CanonicalGraspConstructionProcedure<int, int, EmptyCandidateEnumerator>( // Construct the value used for procedure before invoking its consumers.
                new EmptyConstructionModel()); // Construct the value consumed as input 1 to CanonicalGraspConstructionProcedure<int, int, EmptyCandidateEnumerator>.

        Assert.Throws<InvalidOperationException>(() => // Check how the operation rejects this invalid input or state.
            procedure.Construct( // Supply the final input to Construct before using its outcome.
                new DistanceProblem(), // Construct the value consumed as input 1 to Construct.
                new AlwaysReplaceRandomSource(), // Construct the value consumed as input 2 to Construct.
                alpha: 0.2, // Set the alpha input explicitly for Construct.
                maximumConstructionSteps: 10, // Set the maximum construction steps input explicitly for Construct.
                TestContext.Current.CancellationToken)); // Pass the caller's cancellation signal to Construct.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GraspOptimizerComposesConstructionAndReusableLocalSearch() // Verify the scenario for grasp optimizer composes construction and reusable local search.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GraspOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new FixedConstructionProcedure(5), // Construct the value consumed as input 1 to GraspOptimizer<int>.
                new TargetLocalSearchProcedure()); // Construct the value consumed as input 2 to GraspOptimizer<int>.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new DistanceProblem(), // Construct the value consumed as input 1 to Optimize.
                new GraspParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 3, // Bound the number of search updates this fixture can run.
                    Alpha = 0.2 // Set the constructed object's alpha before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(10, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness); // Compare the observed result with the fixture's expectation.
        Assert.Equal("MaximumGraspIterations", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GraspParametersRejectInvalidValues() // Verify the scenario for grasp parameters reject invalid values.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspParameters { MaximumIterations = 0 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspParameters { Alpha = -0.01 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspParameters { Alpha = 1.01 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspParameters { MaximumConstructionSteps = 0 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdAndRuntimeCatalogExposeCanonicalGrasp() // Verify the scenario for stable id and runtime catalog expose canonical grasp.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "grasp-feo-resende-1995", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.Grasp); // Read the observed result to compare against the expectation.

        MetaheuristicCatalogEntry entry = // Keep the entry local to the operation that uses it below.
            MetaheuristicCatalog.GetRequired( // Compute entry from the inputs supplied in the following call.
                MetaheuristicAlgorithmIds.Grasp); // Use MetaheuristicAlgorithmIds's grasp as an input to GetRequired.

        Assert.Equal("constructive-methods", entry.Category); // Compare the observed result with the fixture's expectation.
        Assert.True(entry.RequiresComposition); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorCarriesCanonicalFeoResendeReference() // Verify the scenario for descriptor carries canonical feo resende reference.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GraspOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new FixedConstructionProcedure(5), // Construct the value consumed as input 1 to GraspOptimizer<int>.
                new TargetLocalSearchProcedure()); // Construct the value consumed as input 2 to GraspOptimizer<int>.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "grasp-feo-resende-1995", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == "10.1007/BF01096763"); // Apply Contains at this point before continuing.
    } // End the scenario after all assertions have been evaluated.

    private sealed class DistanceProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through DistanceProblem.
    { // Keep scenario setup and checks for DistanceProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            Math.Abs(10 - solution); // Use the magnitude so the sign does not affect this quantity.
    } // End the fixture scope for DistanceProblem.

    private struct ThreeCandidateEnumerator : // Keep the fixture inputs and operations supplied by ThreeCandidateEnumerator together.
        IGraspCandidateEnumerator<int> // Provide the IGraspCandidateEnumerator<int> contract through this implementation.
    { // Keep scenario setup and checks for ThreeCandidateEnumerator together.
        private int _index; // Retain the fixture's index for use across its operations.

        public ThreeCandidateEnumerator() // Initialize a ThreeCandidateEnumerator with the state supplied by its caller.
        { // Establish the initial state of ThreeCandidateEnumerator.
            _index = 0; // Set the index for later work on this path.
        } // Complete ThreeCandidateEnumerator construction after its initialization steps.

        public bool MoveNext(out int candidate) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            _index++; // Advance the index after processing the current value.

            if (_index <= 3) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                candidate = _index; // Update the candidate solution for the current search step.
                return true; // Report the affirmative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.

            candidate = default; // Set the candidate for later work on this path.
            return false; // Report the negative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for ThreeCandidateEnumerator.

    private readonly struct EmptyCandidateEnumerator : // Keep the fixture inputs and operations supplied by EmptyCandidateEnumerator together.
        IGraspCandidateEnumerator<int> // Provide the IGraspCandidateEnumerator<int> contract through this implementation.
    { // Keep scenario setup and checks for EmptyCandidateEnumerator together.
        public bool MoveNext(out int candidate) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            candidate = default; // Set the candidate for later work on this path.
            return false; // Report the negative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for EmptyCandidateEnumerator.

    private sealed class OneStepConstructionModel : // Keep the fixture inputs and operations supplied by OneStepConstructionModel together.
        IGraspConstructionModel<int, int, ThreeCandidateEnumerator> // Provide the IGraspConstructionModel<int, int, ThreeCandidateEnumerator> contract through this implementation.
    { // Keep scenario setup and checks for OneStepConstructionModel together.
        public OneStepConstructionModel(GraspGreedyScoreSense sense) // Initialize a OneStepConstructionModel with the state supplied by its caller.
        { // Establish the initial state of OneStepConstructionModel.
            GreedyScoreSense = sense; // Set the greedy score sense for later work on this path.
        } // Complete OneStepConstructionModel construction after its initialization steps.

        public GraspGreedyScoreSense GreedyScoreSense { get; } // Expose the greedy score sense through this member.

        public int CreateInitialSolution( // Construct the initial solution consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => 0; // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

        public bool IsComplete( // Expose the predicate used to decide whether the current operation has finished.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            solution != 0; // Produce the result of IsComplete from this expression.

        public ThreeCandidateEnumerator GetCandidateEnumerator( // Expose the result of get candidate enumerator through the ThreeCandidateEnumerator contract.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            new(); // Start with a freshly constructed value using its default configuration.

        public double EvaluateGreedyScore( // Expose the result of evaluate greedy score through the double contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int candidate, // Use the candidate solution supplied by the caller.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            candidate; // Produce the result of EvaluateGreedyScore from this expression.

        public void ApplyCandidate( // Perform apply candidate using the supplied inputs.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int candidate, // Use the candidate solution supplied by the caller.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            solution = candidate; // Update the solution representation for the current search step.
    } // End the fixture scope for OneStepConstructionModel.

    private sealed class AdaptiveTargetConstructionModel : // Keep the fixture inputs and operations supplied by AdaptiveTargetConstructionModel together.
        IGraspConstructionModel<int, int, ThreeCandidateEnumerator> // Provide the IGraspConstructionModel<int, int, ThreeCandidateEnumerator> contract through this implementation.
    { // Keep scenario setup and checks for AdaptiveTargetConstructionModel together.
        public int ScoreCalls { get; private set; } // Expose the score calls through this member.

        public GraspGreedyScoreSense GreedyScoreSense => // Expose the greedy score sense through this member.
            GraspGreedyScoreSense.Minimize; // Resolve the value returned as the greedy score sense.

        public int CreateInitialSolution( // Construct the initial solution consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => 0; // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

        public bool IsComplete( // Expose the predicate used to decide whether the current operation has finished.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            solution >= 5; // Produce the result of IsComplete from this expression.

        public ThreeCandidateEnumerator GetCandidateEnumerator( // Expose the result of get candidate enumerator through the ThreeCandidateEnumerator contract.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            new(); // Start with a freshly constructed value using its default configuration.

        public double EvaluateGreedyScore( // Expose the result of evaluate greedy score through the double contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int candidate, // Use the candidate solution supplied by the caller.
            IOptimizationProblem<int> problem) // Receive the objective and direction contract for the integer fixture.
        { // Prepare the local state needed to produce the result of EvaluateGreedyScore.
            ScoreCalls++; // Advance the score calls after processing the current value.
            return Math.Abs(5 - (solution + candidate)); // Return the result produced by Abs directly to the caller.
        } // End EvaluateGreedyScore after resolving its result or failure path.

        public void ApplyCandidate( // Perform apply candidate using the supplied inputs.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int candidate, // Use the candidate solution supplied by the caller.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            solution += candidate; // Accumulate this contribution in the solution representation.
    } // End the fixture scope for AdaptiveTargetConstructionModel.

    private sealed class NonFiniteConstructionModel : // Keep the fixture inputs and operations supplied by NonFiniteConstructionModel together.
        IGraspConstructionModel<int, int, ThreeCandidateEnumerator> // Provide the IGraspConstructionModel<int, int, ThreeCandidateEnumerator> contract through this implementation.
    { // Keep scenario setup and checks for NonFiniteConstructionModel together.
        public GraspGreedyScoreSense GreedyScoreSense => // Expose the greedy score sense through this member.
            GraspGreedyScoreSense.Minimize; // Resolve the value returned as the greedy score sense.

        public int CreateInitialSolution( // Construct the initial solution consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => 0; // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

        public bool IsComplete( // Expose the predicate used to decide whether the current operation has finished.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            false; // Produce the result of IsComplete from this expression.

        public ThreeCandidateEnumerator GetCandidateEnumerator( // Expose the result of get candidate enumerator through the ThreeCandidateEnumerator contract.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            new(); // Start with a freshly constructed value using its default configuration.

        public double EvaluateGreedyScore( // Expose the result of evaluate greedy score through the double contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int candidate, // Use the candidate solution supplied by the caller.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            double.NaN; // Produce the result of EvaluateGreedyScore from this expression.

        public void ApplyCandidate( // Perform apply candidate using the supplied inputs.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int candidate, // Use the candidate solution supplied by the caller.
            IOptimizationProblem<int> problem) // Receive the objective and direction contract for the integer fixture.
        { // Apply the proposed operation to the supplied candidate or state.
        } // End the update before the surrounding search consumes the resulting state.
    } // End the fixture scope for NonFiniteConstructionModel.

    private sealed class EmptyConstructionModel : // Keep the fixture inputs and operations supplied by EmptyConstructionModel together.
        IGraspConstructionModel<int, int, EmptyCandidateEnumerator> // Provide the IGraspConstructionModel<int, int, EmptyCandidateEnumerator> contract through this implementation.
    { // Keep scenario setup and checks for EmptyConstructionModel together.
        public GraspGreedyScoreSense GreedyScoreSense => // Expose the greedy score sense through this member.
            GraspGreedyScoreSense.Minimize; // Resolve the value returned as the greedy score sense.

        public int CreateInitialSolution( // Construct the initial solution consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => 0; // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

        public bool IsComplete( // Expose the predicate used to decide whether the current operation has finished.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            false; // Produce the result of IsComplete from this expression.

        public EmptyCandidateEnumerator GetCandidateEnumerator( // Expose the result of get candidate enumerator through the EmptyCandidateEnumerator contract.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            new(); // Start with a freshly constructed value using its default configuration.

        public double EvaluateGreedyScore( // Expose the result of evaluate greedy score through the double contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int candidate, // Use the candidate solution supplied by the caller.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            0.0; // Produce the result of EvaluateGreedyScore from this expression.

        public void ApplyCandidate( // Perform apply candidate using the supplied inputs.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int candidate, // Use the candidate solution supplied by the caller.
            IOptimizationProblem<int> problem) // Receive the objective and direction contract for the integer fixture.
        { // Apply the proposed operation to the supplied candidate or state.
        } // End the update before the surrounding search consumes the resulting state.
    } // End the fixture scope for EmptyConstructionModel.

    private sealed class FixedConstructionProcedure : // Keep the fixture inputs and operations supplied by FixedConstructionProcedure together.
        IGraspConstructionProcedure<int> // Provide the IGraspConstructionProcedure<int> contract through this implementation.
    { // Keep scenario setup and checks for FixedConstructionProcedure together.
        private readonly int _solution; // Retain the fixture's solution for use across its operations.

        public FixedConstructionProcedure(int solution) // Initialize a FixedConstructionProcedure with the state supplied by its caller.
        { // Establish the initial state of FixedConstructionProcedure.
            _solution = solution; // Update the solution representation for the current search step.
        } // Complete FixedConstructionProcedure construction after its initialization steps.

        public GraspConstructionResult<int> Construct( // Expose the result of construct through the GraspConstructionResult<int> contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            double alpha, // Receive the alpha through the double contract.
            int maximumConstructionSteps, // Receive the maximum construction steps through the int contract.
            CancellationToken cancellationToken) => // Receive the cancellation signal owned by the caller.
            new(_solution, 1, 1); // Produce the result of Construct from this expression.
    } // End the fixture scope for FixedConstructionProcedure.

    private sealed class TargetLocalSearchProcedure : // Keep the fixture inputs and operations supplied by TargetLocalSearchProcedure together.
        ILocalSearchProcedure<int> // Provide the ILocalSearchProcedure<int> contract through this implementation.
    { // Keep scenario setup and checks for TargetLocalSearchProcedure together.
        public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Improve.
            solution = 10; // Set the solution for later work on this path.
            double fitness = context.Evaluate(solution); // Compute the fitness data once for the operations that follow.

            return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                fitness, // Pass the fitness data to LocalSearchProcedureResult.
                acceptedMoves: 1, // Set the accepted moves input explicitly for LocalSearchProcedureResult.
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                StoppingDecision.Continue("TargetLocalSearch")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
        } // End Improve after resolving its result or failure path.
    } // End the fixture scope for TargetLocalSearchProcedure.

    private sealed class NeverStoppingCriterion : IStoppingCriterion // Provide a fixture policy that leaves termination to the other configured limits.
    { // Keep scenario setup and checks for NeverStoppingCriterion together.
        public string Name => "Never"; // Identify the fixture policy that never asks the run to stop.

        public StoppingDecision Evaluate( // Implement the checkpoint decision exposed by this fixture's stopping policy.
            in OptimizationState state, // Read the current run snapshot without modifying it.
            OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
            StoppingDecision.Continue(Name); // Leave the run's termination decision to the other applicable limits.
    } // End the fixture scope for NeverStoppingCriterion.

    private sealed class AlwaysReplaceRandomSource : IRandomSource // Provide the IRandomSource contract through AlwaysReplaceRandomSource.
    { // Keep scenario setup and checks for AlwaysReplaceRandomSource together.
        public ulong Seed => 1UL; // Expose the seed through this member.

        public ulong NextUInt64() => 0UL; // Return a fixed unsigned draw to make this fixture deterministic.

        public double NextDouble() => 0.0; // Expose the result of next double through the double contract.

        public int NextInt32(int exclusiveMax) => 0; // Return the first eligible index for this deterministic fixture.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int inclusiveMin, // Receive the inclusive min through the int contract.
            int exclusiveMax) => // Receive the exclusive max through the int contract.
            inclusiveMin; // Produce the result of NextInt32 from this expression.

        public void Fill(Span<byte> buffer) => // Perform fill using the supplied inputs.
            buffer.Clear(); // Discard the previous contents before this storage is reused.
    } // End the fixture scope for AlwaysReplaceRandomSource.
} // End the fixture scope for GraspTests.
